<#
.SYNOPSIS
Checks that simulated speed does not change the game. Plays the same benchmarks in real time, in lockstep and at
10x and 15x timeScale, and compares them run by run. Run it again after changing movement, firing or physics.

.DESCRIPTION
The real-time reference takes about 30 minutes, because it cannot be sped up. Results go to Fidelity.md.
#>
param(
    # Seeds for Stages 3, 5, 10, 15, 20, 22, 25 and 30.
    [int]$StageRuns = 32,
    # Seeds for Endless, at each of the three gear snapshots.
    [int]$EndlessRuns = 16,
    # Real-time workers are nearly idle, so more fit than usual. Each still needs about 180 MB of memory.
    [int]$ReferenceWorkers = 24,
    # Kept low, because a crowded CPU would slow the timeScale modes down and distort them.
    [int]$Workers = 8,
    [string]$OutDir
)

$ErrorActionPreference = 'Stop'
$invariant = [Globalization.CultureInfo]::InvariantCulture
if (-not $OutDir) { $OutDir = Join-Path (Split-Path $PSScriptRoot) ('SwarmOutput\Fidelity_' + (Get-Date -Format 'yyyy-MM-dd_HHmmss')) }

$modes = @(
    @{ name = 'Lockstep'; step = 1 / 60; timeScale = 1; workers = $Workers },
    @{ name = '10x'; step = 0; timeScale = 10; workers = $Workers },
    @{ name = '15x'; step = 0; timeScale = 15; workers = $Workers },
    @{ name = 'Real time'; step = 0; timeScale = 1; workers = $ReferenceWorkers }
)

function Read-Runs($folder) {
    $runs = @{}
    foreach ($file in Get-ChildItem $folder -Filter 'runs_*.csv') {
        foreach ($row in Import-Csv $file.FullName) { $runs["$($row.seed)/$($row.stage)/$($row.gear)/$($row.campaign)"] = $row }
    }
    $runs
}

function Get-Number($row, $column) { [double]::Parse($row.$column, $invariant) }

$results = @{}
foreach ($mode in $modes) {
    $folder = Join-Path $OutDir $mode.name.Replace(' ', '')
    if (-not (Test-Path (Join-Path $folder 'workers.csv'))) {
        & (Join-Path $PSScriptRoot 'RunSwarm.ps1') -Profiles Balanced -Ads off -StageRuns $StageRuns -EndlessRuns $EndlessRuns -RunsPerWorker 1 `
            -Step $mode.step -TimeScale $mode.timeScale -Workers $mode.workers -TimeoutMinutes 40 -OutDir $folder
    }
    $results[$mode.name] = Read-Runs $folder
}

# "timing" must be within 2% or one 60 fps frame. "outcome" must not differ by more than chance allows.
$metrics = @(
    @{ name = 'Shots per second'; kind = 'timing'; get = { param($r) (Get-Number $r 'shots') / (Get-Number $r 'seconds') } },
    @{ name = 'Lane change, seconds'; kind = 'timing'; skipZero = $true; get = { param($r) Get-Number $r 'laneChange' } },
    @{ name = 'Lunge to contact, seconds'; kind = 'timing'; skipZero = $true; get = { param($r) Get-Number $r 'lunge' } },
    @{ name = 'Boss telegraph, seconds'; kind = 'timing'; skipZero = $true; get = { param($r) Get-Number $r 'telegraph' } },
    @{ name = 'Stages: win rate'; kind = 'outcome'; mode = 'Stage'; get = { param($r) [double]($r.outcome -eq 'Victory') } },
    @{ name = 'Stages: HP left'; kind = 'outcome'; mode = 'Stage'; get = { param($r) Get-Number $r 'hp' } },
    @{ name = 'Stages: kills'; kind = 'outcome'; mode = 'Stage'; get = { param($r) Get-Number $r 'kills' } },
    @{ name = 'Boss fight, seconds'; kind = 'outcome'; mode = 'Stage'; skipZero = $true; get = { param($r) Get-Number $r 'bossSeconds' } },
    @{ name = 'Endless: meters'; kind = 'outcome'; mode = 'Endless'; get = { param($r) Get-Number $r 'meters' } },
    @{ name = 'Endless: kills'; kind = 'outcome'; mode = 'Endless'; get = { param($r) Get-Number $r 'kills' } }
)

$lines = New-Object Collections.Generic.List[string]
$lines.Add('# Swarm Fidelity Test'); $lines.Add('')
$lines.Add("Same seeds in every mode, compared run by run with real time at 60 fps. Balanced profile, $StageRuns seeds on eight stages and $EndlessRuns on three Endless gear snapshots.")
$lines.Add(''); $lines.Add('| Mode | Measure | Pairs | Real time | This mode | Difference | 95% range | Result |'); $lines.Add('| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |')
foreach ($mode in 'Lockstep', '10x', '15x') {
    foreach ($metric in $metrics) {
        $differences = @(); $referenceSum = 0.0; $modeSum = 0.0
        foreach ($key in $results['Real time'].Keys) {
            $reference = $results['Real time'][$key]; $row = $results[$mode][$key]
            if ($null -eq $row -or ($metric.mode -and $reference.mode -ne $metric.mode)) { continue }
            $a = & $metric.get $reference; $b = & $metric.get $row
            if ($metric.skipZero -and ($a -eq 0 -or $b -eq 0)) { continue }
            $differences += $b - $a; $referenceSum += $a; $modeSum += $b
        }
        $count = $differences.Count
        if ($count -lt 2) { $lines.Add("| $mode | $($metric.name) | $count | - | - | - | - | too few |"); continue }
        $mean = ($modeSum - $referenceSum) / $count
        $variance = 0.0; foreach ($d in $differences) { $variance += ($d - $mean) * ($d - $mean) }
        $margin = 1.96 * [Math]::Sqrt($variance / ($count - 1) / $count)
        $ok = if ($metric.kind -eq 'timing') {
            $allowed = 0.02 * $referenceSum / $count
            if ($metric.name -notlike '*per second') { $allowed = [Math]::Max($allowed, 1 / 60 + 0.0005) } # The CSV rounds to a millisecond.
            [Math]::Abs($mean) -le $allowed
        } else { [Math]::Abs($mean) -le $margin -or $mean -eq 0 }
        $f = { param($v) $v.ToString('0.###', $invariant) }
        $lines.Add("| $mode | $($metric.name) | $count | $(& $f ($referenceSum / $count)) | $(& $f ($modeSum / $count)) | $(& $f $mean) | $(& $f ($mean - $margin)) to $(& $f ($mean + $margin)) | $(if ($ok) { 'match' } else { '**differs**' }) |")
    }
}
$path = Join-Path $OutDir 'Fidelity.md'
[IO.File]::WriteAllLines($path, $lines)
Write-Host "Fidelity: $path"
