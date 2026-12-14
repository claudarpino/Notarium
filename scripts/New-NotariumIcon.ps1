$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$images = @()
foreach ($size in @(16,24,32,48,64,128,256)) {
  $bitmap = [Drawing.Bitmap]::new($size,$size)
  $g = [Drawing.Graphics]::FromImage($bitmap)
  $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
  $g.ScaleTransform($size/256.0,$size/256.0)
  $g.Clear([Drawing.Color]::FromArgb(15,59,55))
  $cream = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(247,243,234))
  $gold = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(201,164,100))
  $path = [Drawing.Drawing2D.GraphicsPath]::new()
  $path.AddBezier(25,143,57,15,199,15,231,143)
  $path.AddBezier(231,143,174,43,82,43,25,143)
  $path.CloseFigure()
  $g.FillPath($cream,$path)
  $g.FillEllipse($gold,103,119,50,50)
  $png = [IO.MemoryStream]::new()
  $bitmap.Save($png,[Drawing.Imaging.ImageFormat]::Png)
  $images += @{Size=$size;Data=$png.ToArray()}
  $png.Dispose(); $path.Dispose(); $cream.Dispose(); $gold.Dispose(); $g.Dispose(); $bitmap.Dispose()
}
$stream = [IO.File]::Create((Join-Path $PWD 'installer\Notarium.ico'))
$writer = [IO.BinaryWriter]::new($stream)
$writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$images.Count)
$offset = 6+16*$images.Count
foreach ($img in $images) {
  $dim = [byte]($img.Size % 256)
  $writer.Write($dim); $writer.Write($dim); $writer.Write([byte]0); $writer.Write([byte]0)
  $writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]$img.Data.Length); $writer.Write([uint32]$offset)
  $offset += $img.Data.Length
}
foreach ($img in $images) { $writer.Write([byte[]]$img.Data) }
$writer.Dispose()
