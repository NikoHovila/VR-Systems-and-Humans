Add-Type -AssemblyName System.Drawing

$outputDirectory = Join-Path $PSScriptRoot '..\Assets\Scripts\Gameplay\Sprites'
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

$gold = [System.Drawing.Color]::FromArgb(255, 221, 151, 15)
$darkGold = [System.Drawing.Color]::FromArgb(255, 176, 110, 8)
$red = [System.Drawing.Color]::FromArgb(255, 213, 38, 48)
$darkRed = [System.Drawing.Color]::FromArgb(255, 145, 24, 35)
$green = [System.Drawing.Color]::FromArgb(255, 48, 147, 91)
$darkGreen = [System.Drawing.Color]::FromArgb(255, 24, 93, 61)

function New-Canvas {
    $bitmap = [System.Drawing.Bitmap]::new(256, 256, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.Clear([System.Drawing.Color]::Transparent)
    return @{ Bitmap = $bitmap; Graphics = $graphics }
}

function Save-Canvas($canvas, $name) {
    $path = Join-Path $outputDirectory "$name.png"
    $canvas.Bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $canvas.Graphics.Dispose()
    $canvas.Bitmap.Dispose()
}

function New-ApplePath {
    $path = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $path.StartFigure()
    $path.AddBezier(128, 83, 111, 74, 95, 72, 79, 76)
    $path.AddBezier(79, 76, 57, 82, 49, 99, 50, 124)
    $path.AddBezier(50, 124, 51, 156, 63, 178, 81, 190)
    $path.AddBezier(81, 190, 96, 203, 111, 182, 128, 192)
    $path.AddBezier(128, 192, 145, 182, 160, 203, 175, 190)
    $path.AddBezier(175, 190, 193, 178, 205, 156, 206, 124)
    $path.AddBezier(206, 124, 207, 99, 199, 82, 177, 76)
    $path.AddBezier(177, 76, 161, 72, 145, 74, 128, 83)
    $path.CloseFigure()
    return $path
}

$canvas = New-Canvas
$brush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::White)
$canvas.Graphics.FillEllipse($brush, 116, 116, 24, 24)
$brush.Dispose()
Save-Canvas $canvas 'seed'

$canvas = New-Canvas
$pen = [System.Drawing.Pen]::new($gold, 7)
$canvas.Graphics.DrawEllipse($pen, 84, 84, 88, 88)
$pen.Dispose()
Save-Canvas $canvas 'seed_ring'

$canvas = New-Canvas
$path = New-ApplePath
$pen = [System.Drawing.Pen]::new($gold, 6)
$pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
$canvas.Graphics.DrawPath($pen, $path)
$pen.Dispose(); $path.Dispose()
Save-Canvas $canvas 'apple_outline'

$canvas = New-Canvas
$path = New-ApplePath
$brush = [System.Drawing.SolidBrush]::new($red)
$pen = [System.Drawing.Pen]::new($darkRed, 5)
$canvas.Graphics.FillPath($brush, $path)
$canvas.Graphics.DrawPath($pen, $path)
$brush.Dispose(); $pen.Dispose(); $path.Dispose()
Save-Canvas $canvas 'apple_fill'

$canvas = New-Canvas
$canvas.Graphics.TranslateTransform(0, 70)
$path = [System.Drawing.Drawing2D.GraphicsPath]::new()
$path.StartFigure()
    $path.AddBezier(128, 77, 108, 57, 111, 36, 117, 24)
    $path.AddBezier(117, 24, 135, 32, 145, 44, 146, 54)
    $path.AddBezier(146, 54, 142, 65, 137, 71, 128, 77)
$path.CloseFigure()
$brush = [System.Drawing.SolidBrush]::new($green)
$pen = [System.Drawing.Pen]::new($darkGreen, 4)
$canvas.Graphics.FillPath($brush, $path)
$canvas.Graphics.DrawPath($pen, $path)
$canvas.Graphics.DrawLine($pen, 128, 76, 124, 40)
$brush.Dispose(); $pen.Dispose(); $path.Dispose()
Save-Canvas $canvas 'leaf'

$canvas = New-Canvas
$canvas.Graphics.TranslateTransform(0, 45)
$pen = [System.Drawing.Pen]::new([System.Drawing.Color]::White, 7)
$pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$canvas.Graphics.DrawLine($pen, 128, 77, 128, 102)
$pen.Dispose()
Save-Canvas $canvas 'notch'

$canvas = New-Canvas
$pen = [System.Drawing.Pen]::new($gold, 5)
$pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
for ($i = 0; $i -lt 8; $i++) {
    $angle = $i * [Math]::PI / 4
    $x1 = [int](128 + [Math]::Cos($angle) * 99)
    $y1 = [int](128 + [Math]::Sin($angle) * 99)
    $x2 = [int](128 + [Math]::Cos($angle) * 115)
    $y2 = [int](128 + [Math]::Sin($angle) * 115)
    $canvas.Graphics.DrawLine($pen, $x1, $y1, $x2, $y2)
}
$pen.Dispose()
Save-Canvas $canvas 'sparkle'
