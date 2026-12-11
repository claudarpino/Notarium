$ErrorActionPreference = 'Stop'
$source = $PSScriptRoot
if (-not (Test-Path (Join-Path $source 'Notarium.App.exe'))) { throw 'Extraiga primero todo el ZIP de Notarium.' }
$target = Join-Path $env:LOCALAPPDATA 'Programs\Notarium'
if (Get-Process -Name 'Notarium.App' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $target 'Notarium.App.exe') }) { throw 'Cierre la copia instalada de Notarium.' }
function Get-PackagePath($root, $relative) {
    if ([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|[\\/])\.\.([\\/]|$)|:') { throw "Ruta de paquete inválida: $relative" }
    $base = [IO.Path]::GetFullPath($root).TrimEnd('\')
    $path = [IO.Path]::GetFullPath((Join-Path $base $relative))
    if (!$path.StartsWith($base + '\', [StringComparison]::OrdinalIgnoreCase)) { throw "Ruta fuera del paquete: $relative" }
    for ($probe = $path; $probe.Length -ge $base.Length; $probe = [IO.Path]::GetDirectoryName($probe)) {
        if ((Test-Path -LiteralPath $probe) -and ((Get-Item -Force -LiteralPath $probe).Attributes -band [IO.FileAttributes]::ReparsePoint)) { throw "Enlace no admitido: $probe" }
    }
    return $path
}

$manifest = Join-Path $source 'Notarium.package.json'
$entries = @(Get-Content -LiteralPath $manifest -Raw | ConvertFrom-Json)
foreach ($entry in $entries) {
    $file = Get-PackagePath $source $entry.Path
    $null = Get-PackagePath $target $entry.Path
    if ((Get-FileHash -LiteralPath $file).Hash -ne $entry.SHA256) { throw "Archivo de paquete alterado: $file" }
}
$installedManifest = Get-PackagePath $target 'Notarium.package.json'
foreach ($entry in $entries) {
    $destination = Get-PackagePath $target $entry.Path
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($destination)) | Out-Null
    Copy-Item -LiteralPath (Get-PackagePath $source $entry.Path) -Destination $destination -Force
}
Copy-Item -LiteralPath $manifest -Destination $installedManifest -Force
$menu = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs'
[IO.Directory]::CreateDirectory($menu) | Out-Null
$link = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $menu 'Notarium.lnk'))
$link.TargetPath = Join-Path $target 'Notarium.App.exe'
$link.WorkingDirectory = $target
$link.Save()
Write-Host 'Notarium instalado para el usuario actual.'
