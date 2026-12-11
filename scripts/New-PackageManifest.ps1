$root = (Resolve-Path -LiteralPath $args[0]).Path
$files = foreach ($item in Get-ChildItem -LiteralPath $root -File -Recurse) {
    $relative = $item.FullName.Substring($root.Length + 1)
    if ($relative -in 'Install-Notarium.ps1', 'Notarium.package.json') { continue }
    [pscustomobject]@{ Path = $relative; SHA256 = (Get-FileHash -LiteralPath $item.FullName).Hash }
}
@($files) | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $root 'Notarium.package.json') -Encoding UTF8
