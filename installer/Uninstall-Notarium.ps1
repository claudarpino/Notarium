$ErrorActionPreference = 'Stop'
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

$manifest = Get-PackagePath $target 'Notarium.package.json'
$entries = @(Get-Content -LiteralPath $manifest -Raw | ConvertFrom-Json)
$verifiedFiles = foreach ($entry in $entries) {
    $file = Get-PackagePath $target $entry.Path
    if ((Test-Path -LiteralPath $file -PathType Leaf) -and (Get-FileHash -LiteralPath $file).Hash -eq $entry.SHA256) { $file }
}
foreach ($file in $verifiedFiles) { Remove-Item -LiteralPath $file -Force }
Remove-Item -LiteralPath $manifest
$link = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\Notarium.lnk'
if (Test-Path -LiteralPath $link) {
    $shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut($link)
    if ($shortcut.TargetPath -eq (Join-Path $target 'Notarium.App.exe')) { Remove-Item -LiteralPath $link }
}
if (!(Get-ChildItem -LiteralPath $target -Force)) { [IO.Directory]::Delete($target) }
Write-Host 'Notarium desinstalado. Se conservaron los archivos personales o modificados.'
