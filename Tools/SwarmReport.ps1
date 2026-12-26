<#
.SYNOPSIS
Merges one swarm batch into Report.md. RunSwarm.ps1 calls this; run it again after changing the report.
#>
param([Parameter(Mandatory)][string]$OutDir)

$ErrorActionPreference = 'Stop'
$invariant = [Globalization.CultureInfo]::InvariantCulture

# What counts as an anomaly
$MAX_LOSS_RATE = 0.4
# Stages that lose more than this get a damage breakdown. Lower than an anomaly, to show trouble coming.
$DAMAGE_LOSS_RATE = 0.25
$MIN_BOSS_SECONDS = 15
$MAX_BOSS_SECONDS = 70
$MIN_UPGRADE_SHARE = 0.05
$SMALL_SAMPLE = 30

$PROFILES = 'Careful', 'Balanced', 'Greedy', 'Sloppy'
$UPGRADES = [ordered]@{ ammo = 'Fortify Ammo'; training = 'Combat Training'; firstAid = 'First Aid Kit'; scavenging = 'Scrap Scavenging'; slots = 'Squad Slots' }

# Helpers
#region
# Reads every worker's file. A worker that was killed can leave a cut-off last row, which is dropped.
function Read-Rows($pattern) {
    foreach ($file in Get-ChildItem $OutDir -Filter $pattern) {
        $rows = @(Import-Csv $file.FullName)
        if ($rows.Count -eq 0) { continue }
        $last = @($rows[0].PSObject.Properties.Name)[-1]
        foreach ($row in $rows) { if ($null -ne $row.$last -and $row.$last -ne '') { $row } }
    }
}

# Group-Object is slow on large batches.
function Group-Rows($rows, [scriptblock]$key) {
    $groups = @{}
    foreach ($row in $rows) {
        $name = [string](& $key $row)
        if (-not $groups.ContainsKey($name)) { $groups[$name] = New-Object Collections.Generic.List[object] }
        $groups[$name].Add($row)
    }
    $groups
}

function Get-Values($rows, $column) { @(foreach ($row in $rows) { [double]::Parse($row.$column, $invariant) }) }
function Get-Sum($rows, $column) { $sum = 0.0; foreach ($value in (Get-Values $rows $column)) { $sum += $value }; $sum }
function Get-Mean($rows, $column) { if (@($rows).Count -eq 0) { return $null }; (Get-Sum $rows $column) / @($rows).Count }
function Get-Percentile($values, $fraction) {
    $sorted = @($values | Sort-Object)
    if ($sorted.Count -eq 0) { return $null }
    $sorted[[Math]::Min($sorted.Count - 1, [Math]::Floor($fraction * $sorted.Count))]
}

function Format-Number($value, $format = '0.0') { if ($null -eq $value) { '-' } else { ([double]$value).ToString($format, $invariant) } }
function Format-Share($part, $whole) { if ($whole -eq 0) { '-' } else { (100 * $part / $whole).ToString('0', $invariant) + '%' } }

# The range that holds the true rate 19 times out of 20 (Wilson).
function Format-Range($wins, $count) {
    if ($count -eq 0) { return '-' }
    $z = 1.96; $rate = $wins / $count; $scale = 1 + $z * $z / $count
    $middle = ($rate + $z * $z / (2 * $count)) / $scale
    $half = $z * [Math]::Sqrt($rate * (1 - $rate) / $count + $z * $z / (4 * $count * $count)) / $scale
    "$((100 * ($middle - $half)).ToString('0', $invariant))-$((100 * ($middle + $half)).ToString('0', $invariant))%"
}

function Select-Rows($rows, [scriptblock]$filter) { , @(foreach ($row in $rows) { if (& $filter $row) { $row } }) }
function Test-Win($row) { $row.outcome -eq 'Victory' -or $row.outcome -eq 'Extracted' }
function Get-Wins($rows) { $wins = 0; foreach ($row in $rows) { if (Test-Win $row) { $wins++ } }; $wins }

# Each campaign's earliest attempt, from attempts at one stage.
function Get-FirstTries($rows) {
    $first = @{}
    foreach ($row in $rows) {
        $key = "$($row.worker)/$($row.campaign)"
        if (-not $first.ContainsKey($key) -or [int]$row.run -lt [int]$first[$key].run) { $first[$key] = $row }
    }
    , @($first.Values)
}

$report = New-Object Collections.Generic.List[string]
function Add-Line($text = '') { $report.Add($text) }
function Add-Table([string[]]$header, $rows) {
    Add-Line ('| ' + ($header -join ' | ') + ' |')
    Add-Line ('|' + (' :--- |' * $header.Count))
    foreach ($row in $rows) { Add-Line ('| ' + ($row -join ' | ') + ' |') }
    Add-Line
}
#endregion

$workers = @(Import-Csv (Join-Path $OutDir 'workers.csv'))
$runs = @(Read-Rows 'runs_*.csv')
$campaigns = @(Read-Rows 'campaigns_*.csv')
$adSettings = @('0', '1' | Where-Object { $ad = $_; @($runs | Where-Object ads -eq $ad).Count -gt 0 })
$adNames = @{ '0' = 'Ads off'; '1' = 'Ads on' }

$campaignRuns = Select-Rows $runs { param($r) $r.mode -eq 'Campaign' }
# Attempts at the stage the player is stuck on. Farming replays would make stages look easier than they are.
$attempts = Select-Rows $campaignRuns { param($r) $r.farming -eq '0' }
$endlessBenchmarks = Select-Rows $runs { param($r) $r.mode -eq 'Endless' }
$stageBenchmarks = Select-Rows $runs { param($r) $r.mode -eq 'Stage' }
$anomalies = New-Object Collections.Generic.List[string]

# Sections
#region
function Add-Stages($ad) {
    $rows = Select-Rows $attempts { param($r) $r.ads -eq $ad }
    if ($rows.Count -eq 0) { return }
    Add-Line "### $($adNames[$ad])"
    Add-Line
    $byStage = Group-Rows $rows { param($r) $r.stage }
    $table = foreach ($stage in ($byStage.Keys | Sort-Object { [int]$_ })) {
        $group = $byStage[$stage]
        $wins = Get-Wins $group
        $won = Select-Rows $group { param($r) Test-Win $r }
        $firstTries = Get-FirstTries $group
        $reached = $firstTries.Count
        $boss = Select-Rows $group { param($r) [double]::Parse($r.bossSeconds, $invariant) -gt 0 }
        $wonBoss = Select-Rows $won { param($r) [double]::Parse($r.bossSeconds, $invariant) -gt 0 }
        $byProfile = Group-Rows $group { param($r) $r.profile }

        $mark = if ($group.Count -lt $SMALL_SAMPLE) { '*' } else { '' }
        if (1 - $wins / $group.Count -gt $MAX_LOSS_RATE) {
            $anomalies.Add("**Stage $stage, $($adNames[$ad].ToLower()):** $(Format-Share ($group.Count - $wins) $group.Count) of $($group.Count) attempts lost$mark")
        }
        $bossTime = Get-Mean $wonBoss 'bossSeconds'
        if ($null -ne $bossTime -and ($bossTime -gt $MAX_BOSS_SECONDS -or $bossTime -lt $MIN_BOSS_SECONDS)) {
            $anomalies.Add("**Stage $stage boss, $($adNames[$ad].ToLower()):** dies after $(Format-Number $bossTime '0') s on average$mark")
        }

        $firstMark = if ($reached -lt $SMALL_SAMPLE) { '*' } else { '' }
        $cells = @("$stage$mark", $group.Count, "$(Format-Share (Get-Wins $firstTries) $reached)$firstMark", (Format-Share $wins $group.Count), (Format-Range $wins $group.Count))
        foreach ($name in $PROFILES) {
            if ($byProfile.ContainsKey($name)) { $cells += Format-Share (Get-Wins $byProfile[$name]) $byProfile[$name].Count } else { $cells += '-' }
        }
        $health = Get-Percentile (@(foreach ($r in $won) { 100 * [double]$r.hp / [double]$r.maxHp })) 0.5
        $cells += (Format-Number ($group.Count / $reached - 1) '0.00'), $(if ($null -eq $health) { '-' } else { "$(Format-Number $health '0')%" }),
            (Format-Number (Get-Mean $won 'seconds') '0'), $(if ($boss.Count) { Format-Number $bossTime '0' } else { '' })
        , $cells
    }
    Add-Table @(@('Stage', 'Attempts', 'First try', 'Win', 'Likely range') + $PROFILES + @('Retries', 'HP left', 'Seconds', 'Boss seconds')) $table
}

$SOURCES = [ordered]@{ lostShambler = 'Shambler'; lostRunner = 'Runner'; lostHeavy = 'Heavy'; lostSpitter = 'Spitter'; lostSlam = 'Slam'; lostHazard = 'Hazard' }

function Add-Damage($ad) {
    $byStage = Group-Rows (Select-Rows $attempts { param($r) $r.ads -eq $ad }) { param($r) $r.stage }
    $stages = @($byStage.Keys | Sort-Object { [int]$_ })

    $table = @(foreach ($stage in $stages) {
        $group = $byStage[$stage]
        $lost = Select-Rows $group { param($r) $r.outcome -eq 'Defeat' }
        $isBossStage = (Select-Rows $group { param($r) [int]$r.bossStartHp -gt 0 }).Count -gt 0
        if (-not $isBossStage -and $lost.Count / $group.Count -le $DAMAGE_LOSS_RATE) { continue }

        $total = 0.0
        foreach ($column in $SOURCES.Keys) { $total += Get-Sum $group $column }
        $mark = if ($group.Count -lt $SMALL_SAMPLE) { '*' } else { '' }
        $cells = @("$stage$mark", $group.Count, (Format-Share $lost.Count $group.Count), (Format-Number ($total / $group.Count) '0'))
        foreach ($column in $SOURCES.Keys) { $cells += Format-Share (Get-Sum $group $column) $total }
        $killers = (Group-Rows $lost { param($r) $r.killedBy }).GetEnumerator() | Sort-Object { $_.Value.Count } -Descending |
            ForEach-Object { "$($_.Key) $(Format-Share $_.Value.Count $lost.Count)" }
        $cells += (Format-Number ((Get-Sum $group 'shieldBlocks') / $group.Count)), $(if ($lost.Count) { $killers -join ', ' } else { '-' })
        , $cells
    })
    if ($table.Count -eq 0) { return }
    Add-Line "### $($adNames[$ad])"
    Add-Line
    Add-Table @(@('Stage', 'Attempts', 'Lost', 'HP lost per run') + @($SOURCES.Values) + @('Shield blocks', 'Last blow in defeats')) $table

    $table = @(foreach ($stage in $stages) {
        $fights = Select-Rows $byStage[$stage] { param($r) [int]$r.bossStartHp -gt 0 }
        if ($fights.Count -eq 0) { continue }
        $won = Select-Rows $fights { param($r) Test-Win $r }
        $lost = Select-Rows $fights { param($r) $r.outcome -eq 'Defeat' }
        $zombies = Get-Sum $fights 'bossLostZombies'; $slam = Get-Sum $fights 'lostSlam'; $hazard = Get-Sum $fights 'lostHazard'
        $total = $zombies + $slam + $hazard
        $mark = if ($fights.Count -lt $SMALL_SAMPLE) { '*' } else { '' }
        $startHealth = foreach ($rows in $won, $lost) {
            $health = Get-Percentile (@(foreach ($r in $rows) { 100 * [double]$r.bossStartHp / [double]$r.maxHp })) 0.5
            if ($null -eq $health) { '-' } else { "$(Format-Number $health '0')%" }
        }
        , (@("$stage$mark", $fights.Count, (Format-Share $won.Count $fights.Count)) + $startHealth +
            @((Format-Number ($total / $fights.Count) '0'), (Format-Share $zombies $total), (Format-Share $slam $total), (Format-Share $hazard $total)))
    })
    if ($table.Count -eq 0) { return }
    Add-Line 'Boss fights only:'
    Add-Line
    Add-Table 'Stage', 'Fights', 'Won', 'HP at start, wins', 'HP at start, defeats', 'HP lost per fight', 'Its zombies', 'Slam', 'Hazard' $table
}

function Add-Pacing {
    # As many as the campaign has boss stages.
    $milestones = @($campaigns[0].PSObject.Properties.Name | Where-Object { $_ -match '^runsTo\d+$' })
    $table = foreach ($ad in $adSettings) {
        foreach ($name in $PROFILES) {
            $rows = Select-Rows $campaigns { param($c) $c.ads -eq $ad -and $c.profile -eq $name }
            if ($rows.Count -eq 0) { continue }
            $cells = @($adNames[$ad], $name, $rows.Count)
            foreach ($column in $milestones) {
                $reached = @(Get-Values $rows $column | Where-Object { $_ -gt 0 })
                $cells += if ($reached.Count) { "$(Get-Percentile $reached 0.5) ($(Get-Percentile $reached 0.1)-$(Get-Percentile $reached 0.9))" } else { '-' }
            }
            $stalled = Select-Rows $rows { param($c) $c.cleared -eq '0' }
            if ($stalled.Count -gt 0) {
                $walls = (Group-Rows $stalled { param($c) $c.stoppedAt }).GetEnumerator() | Sort-Object { $_.Value.Count } -Descending | ForEach-Object { "Stage $($_.Key) x$($_.Value.Count)" }
                $anomalies.Add("**$name, $($adNames[$ad].ToLower()):** $($stalled.Count) of $($rows.Count) campaigns stalled after $((Get-Values $stalled 'runs' | Measure-Object -Maximum).Maximum) runs ($($walls -join ', '))")
            }
            $minutes = Get-Percentile (Get-Values (Select-Rows $rows { param($c) $c.cleared -eq '1' }) 'seconds') 0.5
            $cells += (Format-Share $stalled.Count $rows.Count), (Format-Number (Get-Mean $rows 'farmRuns')), $(if ($null -eq $minutes) { '-' } else { Format-Number ($minutes / 60) '0' })
            , $cells
        }
    }
    $headings = @($milestones | ForEach-Object { $_ -replace 'runsTo', 'Runs to Stage ' })
    Add-Table (@('Ads', 'Profile', 'Campaigns') + $headings + @('Stalled', 'Farming runs', 'Minutes to clear')) $table
    Add-Line 'Runs are the middle campaign, with the 10th to 90th percentile in brackets, over campaigns that got there. Clearing Stage 5 unlocks Tier 2, Stage 15 unlocks Tier 3 and Stage 30 unlocks Tier 4. Minutes count time on the highway only.'
    Add-Line
}

function Get-ScrapPerMinute($rows) {
    $seconds = Get-Sum $rows 'seconds'
    if ($seconds -eq 0) { return '-' }
    $scrap = 0.0
    foreach ($column in 'scrapVault', 'scrapPickup', 'scrapKills', 'scrapReward') { $scrap += Get-Sum $rows $column }
    Format-Number (60 * $scrap / $seconds) '0'
}

function Add-Economy {
    Add-Line 'Scrap per minute on the highway, before any 2x ad:'
    Add-Line
    $sources = [ordered]@{
        'Campaign, new stages' = $attempts
        'Campaign, farming a boss' = (Select-Rows $campaignRuns { param($r) $r.farming -eq '1' -and $r.stage -ne '0' })
        'Campaign, farming Endless' = (Select-Rows $campaignRuns { param($r) $r.farming -eq '1' -and $r.stage -eq '0' })
        'Endless, Fresh gear' = (Select-Rows $endlessBenchmarks { param($r) $r.gear -eq 'Fresh' })
        'Endless, Stage 8 gear' = (Select-Rows $endlessBenchmarks { param($r) $r.gear -eq 'Stage8' })
        'Endless, Stage 15 gear' = (Select-Rows $endlessBenchmarks { param($r) $r.gear -eq 'Stage15' })
    }
    $table = foreach ($name in $sources.Keys) {
        $rows = $sources[$name]
        if ($rows.Count -eq 0) { continue }
        $vault = Get-Sum $rows 'scrapVault'; $pickup = Get-Sum $rows 'scrapPickup'; $kills = Get-Sum $rows 'scrapKills'; $reward = Get-Sum $rows 'scrapReward'
        $total = $vault + $pickup + $kills + $reward
        , @($name, $rows.Count, (Get-ScrapPerMinute $rows), (Format-Share $vault $total), (Format-Share $pickup $total), (Format-Share $kills $total), (Format-Share $reward $total))
    }
    Add-Table 'Source', 'Runs', 'Scrap/min', 'Vaults', 'Pickups', 'Kills', 'Stage reward' $table
    if ($campaigns.Count -eq 0) { return }

    Add-Line 'Roster, per campaign:'
    Add-Line
    $table = foreach ($ad in $adSettings) {
        foreach ($name in $PROFILES) {
            $rows = Select-Rows $campaigns { param($c) $c.ads -eq $ad -and $c.profile -eq $name }
            if ($rows.Count -eq 0) { continue }
            $cells = @($adNames[$ad], $name)
            foreach ($column in 'medevacsScrap', 'medevacsAd', 'scarredLost', 'untreatedLost', 'overCap', 'dismissed') { $cells += Format-Number (Get-Mean $rows $column) }
            , $cells
        }
    }
    Add-Table 'Ads', 'Profile', 'Paid Medevacs', 'Ad Medevacs', 'Lost while Scarred', 'Lost untreated', '7/6 events', 'Dismissed' $table

    Add-Line 'Levels bought per campaign, and the share of campaigns that bought any:'
    Add-Line
    $table = foreach ($ad in $adSettings) {
        foreach ($name in $PROFILES) {
            $rows = Select-Rows $campaigns { param($c) $c.ads -eq $ad -and $c.profile -eq $name }
            if ($rows.Count -eq 0) { continue }
            $cells = @($adNames[$ad], $name)
            foreach ($key in $UPGRADES.Keys) {
                $column = 'bought' + $key.Substring(0, 1).ToUpper() + $key.Substring(1)
                $buyers = @(Get-Values $rows $column | Where-Object { $_ -gt 0 }).Count
                $cells += "$(Format-Number (Get-Mean $rows $column)) ($(Format-Share $buyers $rows.Count))"
                if ($buyers / $rows.Count -lt $MIN_UPGRADE_SHARE) {
                    $anomalies.Add("**$($UPGRADES[$key]):** bought in $buyers of $($rows.Count) campaigns by $name, $($adNames[$ad].ToLower())")
                }
            }
            , $cells
        }
    }
    Add-Table @(@('Ads', 'Profile') + @($UPGRADES.Values)) $table
}

function Add-Endless {
    $byGear = Group-Rows $endlessBenchmarks { param($r) $r.gear }
    $table = foreach ($gear in 'Fresh', 'Stage8', 'Stage15') {
        if (-not $byGear.ContainsKey($gear)) { continue }
        foreach ($name in @('All') + $PROFILES) {
            $rows = @(foreach ($row in $byGear[$gear]) { if ($name -in 'All', $row.profile) { $row } })
            if ($rows.Count -eq 0) { continue }
            $meters = Get-Values $rows 'meters'
            $seconds = Get-Values $rows 'seconds'
            $mark = if ($rows.Count -lt $SMALL_SAMPLE) { '*' } else { '' }
            , @($gear, "$name$mark", $rows.Count, (Get-Percentile $meters 0.1), (Get-Percentile $meters 0.5), (Get-Percentile $meters 0.9), (Get-Percentile $meters 1),
                (Format-Number (Get-Percentile $seconds 0.5) '0'), (Format-Number (Get-Percentile $seconds 1) '0'), (Format-Share (Get-Wins $rows) $rows.Count))
        }
    }
    Add-Table 'Gear', 'Profile', 'Runs', 'Meters, 10th pct', 'Median', '90th pct', 'Best', 'Median seconds', 'Best seconds', 'Extracted' $table
}

# How long nothing was coming at the squad. The 90th percentile shows what an unlucky run feels like.
function Add-Quiet {
    $groups = [ordered]@{}
    foreach ($stage in ((Group-Rows $attempts { param($r) $r.stage }).Keys | Sort-Object { [int]$_ })) { $groups["Stage $stage"] = Select-Rows $attempts { param($r) $r.stage -eq $stage } }
    $groups['Endless'] = Select-Rows $runs { param($r) $r.stage -eq '0' }
    $table = foreach ($name in $groups.Keys) {
        $rows = $groups[$name]
        if ($rows.Count -eq 0) { continue }
        $longest = Get-Values $rows 'quietLongest'
        , @($name, $rows.Count, (Format-Number (Get-Percentile $longest 0.5)), (Format-Number (Get-Percentile $longest 0.9)), "$(Format-Number (100 * (Get-Mean $rows 'quietShare')) '0')%")
    }
    Add-Table 'Where', 'Runs', 'Longest, middle run', 'Longest, 90th pct', 'Share of the run' $table
}

function Add-StageBenchmarks {
    $byStage = Group-Rows $stageBenchmarks { param($r) $r.stage }
    $table = foreach ($stage in ($byStage.Keys | Sort-Object { [int]$_ })) {
        $rows = $byStage[$stage]
        $won = Select-Rows $rows { param($r) Test-Win $r }
        , @($stage, $rows[0].gear, $rows.Count, (Format-Share $won.Count $rows.Count), (Format-Range $won.Count $rows.Count), (Format-Number (Get-Mean $won 'bossSeconds') '0'))
    }
    Add-Table 'Stage', 'Gear', 'Runs', 'Win', 'Likely range', 'Boss seconds' $table
}

function Add-AdsComparison {
    $table = foreach ($name in $PROFILES) {
        $cells = @($name)
        foreach ($ad in '0', '1') {
            $rows = Select-Rows $campaigns { param($c) $c.ads -eq $ad -and $c.profile -eq $name }
            $tries = Select-Rows $attempts { param($r) $r.ads -eq $ad -and $r.profile -eq $name }
            $cells += (Format-Share (Select-Rows $rows { param($c) $c.cleared -eq '1' }).Count $rows.Count), (Format-Number (Get-Mean $rows 'runs')), (Format-Share (Get-Wins $tries) $tries.Count)
        }
        , $cells
    }
    Add-Table 'Profile', 'Cleared, off', 'Runs, off', 'Win rate, off', 'Cleared, on', 'Runs, on', 'Win rate, on' $table
    Add-Line 'Ads on means 2x Scrap after every victory or extraction, never after a defeat, and a free Medevac for everyone Downed. It is the most any player could get from ads.'
    Add-Line
}
#endregion

# The sections run first, because they find the anomalies that go on top.
if ($attempts.Count -gt 0) {
    Add-Line '## Stages'
    Add-Line
    Add-Line 'First clears only, without farming replays. HP left and seconds are for wins. Retries are per campaign that reached the stage. First try is the share of campaigns that won their first attempt; Win counts every attempt, so a few struggling campaigns can pull it down.'
    Add-Line
    foreach ($ad in $adSettings) { Add-Stages $ad }
}
# Batches from before damage was recorded still get the rest of the report.
if ($attempts.Count -gt 0 -and $attempts[0].PSObject.Properties['killedBy']) {
    Add-Line '## What Hurts the Squad'
    Add-Line
    Add-Line "Boss stages, and stages that lose over $(Format-Share $DAMAGE_LOSS_RATE 1) of attempts. Shares are of the health lost, in wins and defeats. A hit that a shield blocks costs no health."
    Add-Line
    foreach ($ad in $adSettings) { Add-Damage $ad }
}
if ($campaigns.Count -gt 0) { Add-Line '## Campaign Pacing'; Add-Line; Add-Pacing }
if ($runs.Count -gt 0) { Add-Line '## Economy and Attrition'; Add-Line; Add-Economy }
if ($endlessBenchmarks.Count -gt 0) { Add-Line '## Endless at Fixed Gear'; Add-Line; Add-Endless }
if ($runs.Count -gt 0 -and $runs[0].PSObject.Properties['quietLongest']) { Add-Line '## Quiet Stretches'; Add-Line; Add-Line 'Seconds in which no zombie was on its way and no boss was there.'; Add-Line; Add-Quiet }
if ($stageBenchmarks.Count -gt 0) { Add-Line '## Stages at Fixed Gear'; Add-Line; Add-StageBenchmarks }
if ($campaigns.Count -gt 0 -and $adSettings.Count -eq 2) { Add-Line '## Ads Off and On'; Add-Line; Add-AdsComparison }

$timeouts = Select-Rows $runs { param($r) $r.outcome -eq 'Timeout' }
$endlessTimeouts = @($timeouts | Where-Object stage -eq '0').Count
if ($endlessTimeouts -gt 0) { $anomalies.Add("**Endless:** $endlessTimeouts runs were still going after 20 minutes") }
if ($timeouts.Count -gt $endlessTimeouts) { $anomalies.Add("**Stages:** $($timeouts.Count - $endlessTimeouts) runs were still going after 10 minutes") }

$body = $report.ToArray()
$report.Clear()
Add-Line '# Swarm Balance Report'
Add-Line
Add-Line "$($campaigns.Count) campaigns and $($runs.Count) runs, $(Format-Number ((Get-Sum $runs 'seconds') / 3600)) hours of play. Folder: ``$(Split-Path $OutDir -Leaf)``"
Add-Line
Add-Line 'Bots show which stages, bosses and prices stand out. Their win rates are not real players'' win rates.'
Add-Line "A star marks fewer than $SMALL_SAMPLE runs, too few to trust. The likely range holds the bots' true win rate 19 times out of 20."
Add-Line
Add-Line '## Anomalies'
Add-Line
$broken = @($workers | Where-Object status -ne 'ok')
foreach ($worker in $broken) { Add-Line "* **Worker $($worker.worker) $($worker.status)** ($($worker.profile), ads $($worker.ads), $($worker.mode)): its finished runs are counted, the rest are missing" }
foreach ($anomaly in $anomalies) { Add-Line "* $anomaly" }
if ($broken.Count + $anomalies.Count -eq 0) { Add-Line 'None.' }
Add-Line
$report.AddRange([string[]]$body)

$path = Join-Path $OutDir 'Report.md'
[IO.File]::WriteAllLines($path, $report)
Write-Host "Report: $path"
