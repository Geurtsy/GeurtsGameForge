[CmdletBinding()]
param([switch]$Publish)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    & dotnet restore GitFlow.slnx --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Locked dependency restore failed.' }
    & dotnet build GitFlow.slnx -c Release --no-restore -warnaserror
    if ($LASTEXITCODE -ne 0) { throw 'Zero-warning compilation failed.' }
    & dotnet run --project tests/GitFlow.Acceptance.csproj -c Release --no-build
    if ($LASTEXITCODE -ne 0) { throw 'Focused acceptance scenarios failed.' }
    if ($Publish) {
        & dotnet publish src/Desktop/GitFlow.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/win-x64 -warnaserror
        if ($LASTEXITCODE -ne 0) { throw 'Standalone Windows publication failed.' }
        $archive = Join-Path $PSScriptRoot 'artifacts/GeurtsGameForge-GitFlow-0.1.0-win-x64.zip'
        if (Test-Path -LiteralPath $archive) { throw "Archive already exists; preserve it or select a fresh build directory: $archive" }
        Compress-Archive -Path (Join-Path $PSScriptRoot 'artifacts/win-x64/*') -DestinationPath $archive
        Write-Output $archive
    }
}
finally { Pop-Location }
