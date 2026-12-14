$ErrorActionPreference = 'Stop'
$target = Join-Path $env:RUNNER_TEMP 'Notarium-Setup-Audit'
$setup = (Resolve-Path 'setup/Calderon-Studio-1.1.1-Setup-win-x64.exe').Path
$p = Start-Process $setup -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART',"/DIR=""$target""",'/TASKS=associate') -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Setup exited $($p.ExitCode)" }
$app = Join-Path $target 'Notarium.App.exe'
if (!(Test-Path $app)) { throw 'Missing installed executable' }
if ((Get-Item (Join-Path $target 'Notarium.App.dll')).VersionInfo.FileVersion -ne '1.1.1.0') { throw 'Installed version mismatch' }
$association = Get-Item 'HKCU:\Software\Classes\Notarium.Score\shell\open\command'
if ($association.GetValue('') -ne ('"' + $app + '" "%1"')) { throw 'Incorrect score association command' }
$personal = Join-Path $target 'Personal.notarium'
'{"Title":"Installer audit"}' | Set-Content -LiteralPath $personal -Encoding utf8
$before = (Get-FileHash $personal).Hash
$p = Start-Process $setup -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART',"/DIR=""$target""",'/TASKS=associate') -Wait -PassThru
if ($p.ExitCode -ne 0 -or (Get-FileHash $personal).Hash -ne $before) { throw 'Upgrade failed or modified personal score' }
$uninstaller = Get-ChildItem -LiteralPath $target -Filter 'unins*.exe' | Select-Object -First 1
if (!$uninstaller) { throw 'Missing uninstaller' }
$p = Start-Process $uninstaller.FullName -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') -Wait -PassThru
if ($p.ExitCode -ne 0 -or (Test-Path $app)) { throw 'Uninstall failed' }
if (!(Test-Path $personal) -or (Get-FileHash $personal).Hash -ne $before) { throw 'Uninstall modified personal score' }
Write-Host 'Installation, association, upgrade and personal score preservation verified.'
