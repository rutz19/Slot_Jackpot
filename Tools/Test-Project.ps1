param([string]$UnityPath = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$projectPath = Split-Path $PSScriptRoot -Parent
$resultsPath = Join-Path $projectPath 'TestResults'
New-Item -ItemType Directory -Force -Path $resultsPath | Out-Null
foreach ($testMode in @('EditMode','PlayMode')) {
    $testLog = Join-Path $resultsPath ($testMode+'.log')
    $testXml = Join-Path $resultsPath ($testMode+'.xml')
    $testProcess = Start-Process -FilePath $UnityPath -ArgumentList @('-batchmode','-nographics','-projectPath',('"'+$projectPath+'"'),'-runTests','-testPlatform',$testMode,'-testResults',('"'+$testXml+'"'),'-logFile',('"'+$testLog+'"')) -WindowStyle Hidden -PassThru -Wait
    if ($testProcess.ExitCode -ne 0) { throw "$testMode tests failed. Read $testLog" }
    [xml]$result = Get-Content -LiteralPath $testXml
    if ($result.'test-run'.result -ne 'Passed') { throw "$testMode did not pass." }
    Write-Output ($testMode+': '+$result.'test-run'.passed+' passed')
}
