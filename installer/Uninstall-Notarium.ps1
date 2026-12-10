$ErrorActionPreference = 'Stop'
$target = Join-Path $env:LOCALAPPDATA 'Programs\Notarium'
if (Get-Process -Name 'Notarium.App' -ErrorAction SilentlyContinue) { throw 'Cierre Notarium antes de desinstalar.' }
$link = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\Notarium.lnk'
if (Test-Path -LiteralPath $link) { Remove-Item -LiteralPath $link -Force }
if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Recurse -Force }
Write-Host 'Notarium desinstalado. Las partituras y copias de recuperación no se han eliminado.'
