<#
.SYNOPSIS
Plays many headless campaigns and benchmarks in parallel, then writes one balance report.

.DESCRIPTION
Build the player first: The Last Mile > Swarm > Build Player.
Everything lands in SwarmOutput/<time>/, which git ignores. Read Report.md.

.EXAMPLE
Tools\RunSwarm.ps1 -Campaigns 25 -EndlessRuns 10
Every profile, ads off and on: 200 campaigns and 240 Endless runs.

.EXAMPLE
Tools\RunSwarm.ps1 -Profiles Balanced -Ads off -Campaigns 100 -Workers 16
#>
param(
    [ValidateSet('Careful', 'Balanced', 'Greedy', 'Sloppy')]
    [string[]]$Profiles = @('Careful', 'Balanced', 'Greedy', 'Sloppy'),
    [ValidateSet('off', 'on')]
    [string[]]$Ads = @('off', 'on'),
    # Full campaigns for every mix of profile and ads.
    [ValidateRange(0, 100000)][int]$Campaigns = 0,
    # The stage a campaign has to clear. 0 is the last one there is. Changing it changes the columns of campaigns_*.csv.
    [ValidateRange(0, 1000)][int]$LastStage = 0,
    # Endless runs for every mix of profile and ads, and each of the three gear snapshots. Ads change nothing here, so only the first ads setting plays them.
    [ValidateRange(0, 100000)][int]$EndlessRuns = 0,
    # Runs of each benchmark stage (3, 5, 10, 15, 20, 22, 25 and 30) at fixed gear. Also only for the first ads setting.
    [ValidateRange(0, 100000)][int]$StageRuns = 0,
    # Replaces the Specialists in -StageRuns and -EndlessRuns, such as Sniper or Engineer+Grenadier. Empty keeps the usual ones.
    [ValidatePattern('^((Sniper|Engineer|Grenadier)(\+(Sniper|Engineer|Grenadier))*)?$')][string]$Squad = '',
    # Processes at once. Each needs one CPU thread and about 180 MB of memory.
    [ValidateRange(1, 128)][int]$Workers = [Math]::Max(1, [Math]::Min(12, [Environment]::ProcessorCount - 4)),
    # Splits the work into more, shorter processes. 0 makes each as long as it safely can be. Changing it changes which games a seed plays.
    [ValidateRange(0, 1000)][int]$RunsPerWorker = 0,
    # The same seed plays the same games.
    [ValidateRange(0, 1000000)][int]$Seed = 1,
    # Game seconds per frame. 0 follows the wall clock at TimeScale instead.
    [double]$Step = 1 / 60,
    [double]$TimeScale = 1,
    # A worker that takes longer than this is stopped and reported as failed.
    [int]$TimeoutMinutes = 20,
    [string]$OutDir
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$player = Join-Path $root 'Builds\Swarm\Swarm.exe'
$save = Join-Path $env:USERPROFILE 'AppData\LocalLow\DefaultCompany\Project Crimson\gameData.json'
$invariant = [Globalization.CultureInfo]::InvariantCulture

# Every stage of the campaign is one line in this file.
$stageCount = @(Select-String -Path (Join-Path $root 'Assets\GameData\Campaign.asset') -Pattern '^  - \{fileID').Count
if ($LastStage -eq 0) { $LastStage = $stageCount }
if ($LastStage -gt $stageCount) { throw "The campaign has $stageCount stages, so -LastStage cannot be $LastStage." }

# A worker stays below 32,000 simulated seconds, where Unity's float clock starts to lose precision.
# A campaign gives up after 4 runs per stage, so 75 stages of campaign stay safely under that: 5 campaigns to Stage 15, 2 to Stage 30.
$maxPerWorker = @{ campaigns = [Math]::Max(1, [Math]::Floor(75 / $LastStage)); endlessRuns = 8; stageRuns = 25 }

if ($Campaigns + $EndlessRuns + $StageRuns -eq 0) { throw 'Nothing to run. Set -Campaigns, -EndlessRuns or -StageRuns.' }
if (-not (Test-Path $player)) { throw 'No swarm player. Build it in Unity: The Last Mile > Swarm > Build Player.' }

$builtAt = (Get-Item $player).LastWriteTime # SwarmBuild sets it.
$newer = @(Get-ChildItem (Join-Path $root 'Assets') -Recurse -File -Include *.cs, *.asset, *.prefab, *.unity |
    Where-Object { $_.LastWriteTime -gt $builtAt -and $_.FullName -notmatch '\\(Editor|Settings)\\' })
if ($newer.Count -gt 0) { Write-Warning "The swarm player is older than $($newer.Count) project file(s), such as $($newer[0].Name). Rebuild it to test those changes." }

if (-not $OutDir) { $OutDir = Join-Path $root ('SwarmOutput\' + (Get-Date -Format 'yyyy-MM-dd_HHmmss')) }
if (Test-Path (Join-Path $OutDir 'workers.csv')) { throw "$OutDir already holds a batch." }
$OutDir = (New-Item -ItemType Directory -Force $OutDir).FullName

function Get-SaveHash { if (Test-Path $save) { (Get-FileHash $save).Hash } else { 'none' } }

# Every profile and ads setting gets the same seeds, so they face the same luck.
function Add-Jobs($queue, $profileName, $ad, $option, $total) {
    $chunk = 0
    $limit = $maxPerWorker[$option]
    if ($RunsPerWorker -gt 0) { $limit = [Math]::Min($limit, $RunsPerWorker) }
    while ($total -gt 0) {
        $count = [Math]::Min($total, $limit)
        $queue.Add([pscustomobject]@{
            worker = $queue.Count + 1; profile = $profileName; ads = $ad; mode = $option; count = $count; seed = $Seed * 1000 + $chunk
            status = 'waiting'; exitCode = ''; seconds = 0; process = $null; started = $null
        })
        $total -= $count
        $chunk++
    }
}

$jobs = New-Object Collections.Generic.List[object]
foreach ($profileName in $Profiles) {
    foreach ($ad in $Ads) {
        Add-Jobs $jobs $profileName $ad 'campaigns' $Campaigns
        if ($ad -ne $Ads[0]) { continue }
        Add-Jobs $jobs $profileName $ad 'endlessRuns' $EndlessRuns
        Add-Jobs $jobs $profileName $ad 'stageRuns' $StageRuns
    }
}

function Start-Worker($job) {
    $arguments = @(
        '-batchmode', '-nographics', '-logFile', "`"$OutDir\worker_$($job.worker).log`"",
        '--workerId', $job.worker, '--seed', $job.seed, '--profile', $job.profile, '--ads', $job.ads, "--$($job.mode)", $job.count, '--lastStage', $LastStage,
        '--step', $Step.ToString('R', $invariant), '--timeScale', $TimeScale.ToString('R', $invariant), '--outDir', "`"$OutDir`"")
    if ($Squad -and $job.mode -ne 'campaigns') { $arguments += '--squad', $Squad }
    $job.process = Start-Process $player -ArgumentList $arguments -PassThru
    $null = $job.process.Handle # Without this, PowerShell loses the exit code.
    $job.started = Get-Date
    $job.status = 'running'
}

function Complete-Worker($job, $status) {
    $job.status = $status
    $job.seconds = [int]((Get-Date) - $job.started).TotalSeconds
    if ($status -eq 'ok') { return }
    Write-Warning "Worker $($job.worker) ($($job.profile), ads $($job.ads), $($job.mode)): $status. See worker_$($job.worker).log."
}

$saveBefore = Get-SaveHash
$clock = [Diagnostics.Stopwatch]::StartNew()
Write-Host "$($jobs.Count) jobs on up to $Workers workers. Output: $OutDir"
try {
    while ($true) {
        foreach ($job in $jobs) {
            if ($job.status -ne 'running') { continue }
            if ($job.process.HasExited) {
                $job.exitCode = $job.process.ExitCode
                Complete-Worker $job $(if ($job.exitCode -eq 0) { 'ok' } else { 'failed' })
            }
            elseif (((Get-Date) - $job.started).TotalMinutes -gt $TimeoutMinutes) {
                $job.process.Kill()
                Complete-Worker $job 'timed out'
            }
        }

        $running = @($jobs | Where-Object status -eq 'running').Count
        $waiting = @($jobs | Where-Object status -eq 'waiting')
        if ($running + $waiting.Count -eq 0) { break }
        $waiting | Select-Object -First ($Workers - $running) | ForEach-Object { Start-Worker $_ }

        Write-Progress -Activity 'Playtest swarm' -Status "$($jobs.Count - $running - $waiting.Count) of $($jobs.Count) jobs done" `
            -PercentComplete (100 * ($jobs.Count - $running - $waiting.Count) / $jobs.Count)
        Start-Sleep -Milliseconds 250
    }
}
finally {
    # Also runs on Ctrl+C, so no worker is left behind.
    foreach ($job in $jobs) {
        if ($job.status -eq 'running' -and -not $job.process.HasExited) { $job.process.Kill() }
        if ($job.status -in 'running', 'waiting') { $job.status = 'cancelled' }
    }
    $jobs | Select-Object worker, profile, ads, mode, count, seed, status, exitCode, seconds |
        Export-Csv (Join-Path $OutDir 'workers.csv') -NoTypeInformation -Encoding UTF8
}
Write-Progress -Activity 'Playtest swarm' -Completed

if ((Get-SaveHash) -eq $saveBefore) { Write-Host 'gameData.json is unchanged.' }
else { Write-Warning 'gameData.json changed while the swarm ran. That is expected only if you played the game meanwhile.' }

Write-Host "Played in $([int]$clock.Elapsed.TotalSeconds) seconds. Writing the report."
& (Join-Path $PSScriptRoot 'SwarmReport.ps1') -OutDir $OutDir

$failed = @($jobs | Where-Object status -ne 'ok').Count
if ($failed -gt 0) { Write-Warning "$failed of $($jobs.Count) jobs did not finish. The report lists them."; exit 1 }
exit 0
