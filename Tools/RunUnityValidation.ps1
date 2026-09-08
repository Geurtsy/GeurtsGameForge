[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$ProjectPath,
    [Parameter(Mandatory=$true)][string]$UnityPath,
    [Parameter(Mandatory=$true)][string]$EvidencePath,
    [ValidateSet('EditMode','PlayMode','Integration','Build')][string]$Mode = 'EditMode'
)
$ErrorActionPreference = 'Stop'
$validationProject = (Resolve-Path -LiteralPath $ProjectPath).Path
$editorExecutable = (Resolve-Path -LiteralPath $UnityPath).Path
New-Item -ItemType Directory -Path $EvidencePath -Force | Out-Null
$evidenceDirectory = (Resolve-Path -LiteralPath $EvidencePath).Path
$arguments = @('-batchmode','-projectPath',('"' + $validationProject + '"'),'-logFile',('"' + (Join-Path $evidenceDirectory ($Mode + '.log')) + '"'))
if ($Mode -eq 'EditMode' -or $Mode -eq 'PlayMode') {
    $arguments += @('-runTests','-testPlatform',$Mode,'-testResults',('"' + (Join-Path $evidenceDirectory ($Mode + '.xml')) + '"'))
} else {
    $arguments += @('-executeMethod',('GeurtsGodValidation.' + $Mode))
}
$process = Start-Process -FilePath $editorExecutable -ArgumentList $arguments -WindowStyle Hidden -PassThru
Write-Output ("Started {0}: process {1}. Evidence: {2}" -f $Mode, $process.Id, $evidenceDirectory)
