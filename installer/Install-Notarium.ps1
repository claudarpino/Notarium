$ErrorActionPreference = 'Stop'
$source = $PSScriptRoot
if (-not (Test-Path (Join-Path $source 'Notarium.App.exe'))) { throw 'Extraiga primero todo el ZIP de Notarium.' }
if (Get-Process -Name 'Notarium.App' -ErrorAction SilentlyContinue) { throw 'Cierre Notarium antes de instalar.' }
$target = Join-Path $env:LOCALAPPDATA 'Programs\Notarium'
New-Item -ItemType Directory -Force -Path $target | Out-Null
Get-ChildItem -LiteralPath $source -Force | Where-Object { $_.Name -ne 'Install-Notarium.ps1' } | Copy-Item -Destination $target -Recurse -Force
$menu = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs'
$link = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $menu 'Notarium.lnk'))
$link.TargetPath = Join-Path $target 'Notarium.App.exe'
$link.WorkingDirectory = $target
$link.Save()
Write-Host 'Notarium instalado para el usuario actual.'
