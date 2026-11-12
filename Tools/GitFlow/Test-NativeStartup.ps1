[CmdletBinding()]
param([switch]$RequireUnityClosed)
$ErrorActionPreference = 'Stop'
$unityProcesses = @(Get-Process -Name Unity -ErrorAction SilentlyContinue)
if ($RequireUnityClosed -and $unityProcesses.Count -ne 0) {
    throw 'Unity is running. Preserve existing sessions and run this qualification on an isolated Windows host.'
}
$executable = Join-Path $PSScriptRoot 'artifacts/win-x64/GeurtsGameForge.GitFlow.exe'
if (-not (Test-Path -LiteralPath $executable)) { throw 'Publish the self-contained Windows application first.' }
$dataDirectory = Join-Path ([IO.Path]::GetTempPath()) ('gitflow-native-' + [Guid]::NewGuid().ToString('N').Substring(0, 10))
$reportPath = Join-Path $PSScriptRoot 'artifacts/native-startup.json'
if (Test-Path -LiteralPath $reportPath) { throw 'Preserve the existing native-startup.json before collecting new evidence.' }
$process = Start-Process -FilePath $executable -ArgumentList @('--data-directory', ('"' + $dataDirectory + '"'), '--startup-check', ('"' + $reportPath + '"')) -WindowStyle Hidden -PassThru
if (-not $process.WaitForExit(30000)) { $process.Kill($true); throw 'Native startup exceeded its 30-second deadline.' }
if ($process.ExitCode -ne 0) { throw "Native startup failed with exit $($process.ExitCode)." }
$report = Get-Content -LiteralPath $reportPath -Raw | ConvertFrom-Json
if (-not $report.nativeWindowCreated -or $report.unityAssemblyLoaded -or $report.startupError -or -not $report.git.StartsWith('git version ')) {
    throw 'Native startup evidence does not establish a successful independent launch.'
}
if ($RequireUnityClosed -and @(Get-Process -Name Unity -ErrorAction SilentlyContinue).Count -ne 0) { throw 'Unity started during the qualification interval.' }
$report | Add-Member -NotePropertyName unityProcessesBefore -NotePropertyValue $unityProcesses.Count
$report | Add-Member -NotePropertyName unityClosedRequired -NotePropertyValue ([bool]$RequireUnityClosed)
$report | ConvertTo-Json | Set-Content -LiteralPath $reportPath -Encoding utf8
Get-Content -LiteralPath $reportPath -Raw
