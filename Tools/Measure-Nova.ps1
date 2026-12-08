# Windows PowerShell 5.1+, no admin or network required. Measures this process only.
param(
    [ValidateRange(5,3600)][int]$Seconds = 60,
    [ValidateRange(1,60)][int]$IntervalSeconds = 1,
    [int]$ProcessId = 0,
    [string]$Scenario = 'Idle',
    [string]$Output = (Join-Path (Get-Location) ('NOVA-perf-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.csv'))
)
$ErrorActionPreference = 'Stop'
if ($ProcessId -eq 0) {
    $candidates = @(Get-Process -Name NOVA -ErrorAction SilentlyContinue)
    if ($candidates.Count -ne 1) { throw 'Start exactly one NOVA instance or specify -ProcessId.' }
    $ProcessId = $candidates[0].Id
}
$p = Get-Process -Id $ProcessId
if ($p.ProcessName -ne 'NOVA') { throw 'Selected process is not NOVA.' }
$start = $p.StartTime
$logical = [Environment]::ProcessorCount
$sw = [Diagnostics.Stopwatch]::StartNew()
$previousTime = $sw.Elapsed.TotalSeconds
$previousCpu = $p.TotalProcessorTime.TotalSeconds
$rows = New-Object 'System.Collections.Generic.List[object]'
while ($sw.Elapsed.TotalSeconds -lt $Seconds) {
    $remaining = $Seconds - $sw.Elapsed.TotalSeconds
    Start-Sleep -Milliseconds ([int][Math]::Max(1, [Math]::Min($IntervalSeconds * 1000, $remaining * 1000)))
    try { $p = Get-Process -Id $ProcessId; if ($p.StartTime -ne $start) { break } } catch { break }
    $now = $sw.Elapsed.TotalSeconds
    $cpu = $p.TotalProcessorTime.TotalSeconds
    $dt = $now - $previousTime
    if ($dt -gt 0) {
        $rows.Add([pscustomobject]@{
            Scenario = $Scenario
            Timestamp = (Get-Date).ToString('o')
            ElapsedSeconds = [Math]::Round($now, 3)
            SampleSeconds = [Math]::Round($dt, 3)
            CPUPercentOfMachine = [Math]::Round(100 * [Math]::Max(0, $cpu - $previousCpu) / ($dt * $logical), 3)
            WorkingSetMiB = [Math]::Round($p.WorkingSet64 / 1MB, 2)
            PrivateMiB = [Math]::Round($p.PrivateMemorySize64 / 1MB, 2)
            Handles = $p.HandleCount
            Threads = $p.Threads.Count
        })
    }
    $previousTime = $now; $previousCpu = $cpu
}
if ($rows.Count -eq 0) { throw 'No samples collected.' }
$rows | Export-Csv -LiteralPath $Output -NoTypeInformation -Encoding UTF8
$rows | Measure-Object -Property CPUPercentOfMachine,WorkingSetMiB,PrivateMiB,Handles,Threads -Average -Maximum | Format-Table Property,Average,Maximum
Write-Host "Collected $($rows.Count) samples: $Output. GPU is not measured."
if ($sw.Elapsed.TotalSeconds -lt $Seconds) { Write-Warning 'NOVA exited before the requested duration; results are partial.' }
