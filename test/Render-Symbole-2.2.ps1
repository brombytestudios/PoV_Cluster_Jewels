param([string]$Out)
# Vorschau der 18 neuen Cluster-Symbole (2.2.0) aus Tools\PoVIconForge\out: je Thema Small/Medium/Large in 256er-Ansicht
# (verkleinert auf 128) und in Spielgroesse 64, dazu zum Vergleich je ein bisheriges Large-Symbol.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$forge = Join-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) 'PoVIconForge\out'
$new = [ordered]@{ ve = 'Venom'; so = 'Sorcery'; wa = 'Warband'; ru = 'Runeward'; ff = 'Fleetfoot'; ba = 'Banners' }
$old = [ordered]@{ fi = 'Fire'; fr = 'Frost'; li = 'Lightning'; st = 'Steel'; fl = 'Fletching'; bu = 'Bulwark' }
$sizes = [ordered]@{ s = 'Small'; m = 'Medium'; l = 'Large' }
$W = 1060; $H = 900
$bmp = New-Object Drawing.Bitmap $W, $H
$g = [Drawing.Graphics]::FromImage($bmp)
$g.Clear([Drawing.Color]::FromArgb(30, 28, 32)); $g.TextRenderingHint = 'AntiAliasGridFit'
$g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
$fT = New-Object Drawing.Font 'Segoe UI Semibold', 15; $fH = New-Object Drawing.Font 'Segoe UI Semibold', 11
$fL = New-Object Drawing.Font 'Segoe UI', 9
$gold = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(232, 202, 122))
$grey = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(176, 176, 182))
$slot = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(44, 42, 48))
function Put($file, $x, $y, $size) {
    $g.FillRectangle($slot, $x, $y, $size, $size)
    if (Test-Path $file) { $img = [Drawing.Image]::FromFile($file); $g.DrawImage($img, $x, $y, $size, $size); $img.Dispose() }
}
$g.DrawString('PoV Cluster Jewels 2.2.0: sechs neue Themen (IconForge, Small Bronze / Medium Silber / Large Gold)', $fT, $gold, 20, 14)
$g.DrawString('je Thema oben die 256er-Ansicht, darunter Spielgroesse 64 px', $fL, $grey, 22, 40)
$y = 66
$col = 0
foreach ($t in $new.Keys) {
    $x = 20 + ($col % 2) * 610; $yy = $y + [math]::Floor($col / 2) * 230
    $g.DrawString($new[$t], $fH, $gold, $x, $yy)
    $i = 0
    foreach ($s in $sizes.Keys) {
        $xx = $x + $i * 140
        Put (Join-Path $forge "big\sfcj-$s$t.png") $xx ($yy + 24) 128
        $g.DrawString($sizes[$s], $fL, $grey, $xx, $yy + 156)
        Put (Join-Path $forge "cluster\sfcj-$s$t.png") ($xx + 32) ($yy + 176) 64
        $i++
    }
    $col++
}
$y2 = $y + 3 * 230 + 10
$g.DrawString('Zum Vergleich: bisherige Themen (Large, Spielgroesse)', $fH, $gold, 20, $y2)
$i = 0
foreach ($t in $old.Keys) {
    $xx = 20 + $i * 120
    Put (Join-Path $forge "cluster\sfcj-l$t.png") $xx ($y2 + 26) 64
    $g.DrawString($old[$t], $fL, $grey, $xx, $y2 + 94)
    $i++
}
$bmp.Save($Out, [Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $bmp.Dispose()
"gespeichert: $Out"
