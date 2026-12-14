param([string]$UnityPath = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$projectPath = Split-Path $PSScriptRoot -Parent
if (!(Test-Path -LiteralPath $UnityPath)) { throw "Unity not found. Pass -UnityPath with your Unity.exe path." }
$logsPath = Join-Path $projectPath 'Logs'
New-Item -ItemType Directory -Force -Path $logsPath | Out-Null
$buildLog = Join-Path $logsPath 'WebGL-build.log'
$buildProcess = Start-Process -FilePath $UnityPath -ArgumentList @('-batchmode','-nographics','-quit','-projectPath',('"'+$projectPath+'"'),'-buildTarget','WebGL','-executeMethod','Jackpot.Editor.ProjectBuilder.BuildWebGL','-logFile',('"'+$buildLog+'"')) -WindowStyle Hidden -PassThru -Wait
if ($buildProcess.ExitCode -ne 0) { throw "Build failed. Read $buildLog" }
Write-Output "Build complete: $projectPath\Build\WebGL"
