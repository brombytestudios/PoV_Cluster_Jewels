param([string]$Json, [string]$Out, [double]$AnchorGap = 50, [double]$RingAfterAnchor = 140)
# Skizze Variante A: je alte Sockelstelle c3_x_5 eine Linie nach aussen zu einem Cluster-Sockel, Ring dahinter
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Web.Extensions
Add-Type -AssemblyName System.Drawing
$ser = New-Object System.Web.Script.Serialization.JavaScriptSerializer
$ser.MaxJsonLength = [int]::MaxValue
$t = $ser.DeserializeObject([IO.File]::ReadAllText($Json, [Text.Encoding]::UTF8))
$nodes = $t['nodes']
$by = @{}; foreach ($n in $nodes) { $by[$n['id']] = $n }
$rx = [double]$by['root']['x']; $ry = [double]$by['root']['y']
$reach = 0.0; foreach ($n in $nodes) { $dx = [double]$n['x'] - $rx; $dy = [double]$n['y'] - $ry; $r = [Math]::Sqrt($dx*$dx + $dy*$dy); if ($r -gt $reach) { $reach = $r } }
$anchorR = $reach + $AnchorGap
$ringStart = $anchorR + $RingAfterAnchor

$Templates = @{ 0 = 'SNS'; 1 = 'SSNKNS'; 2 = 'SSNSSKNKSSNS' }
$RingR = @{ 0 = 110.0; 1 = 175.0; 2 = 255.0 }
function Get-Ring([double]$ux, [double]$uy, [double]$startR, [int]$size) {
    $r = $RingR[$size]; $tpl = $Templates[$size]; $n = $tpl.Length
    $cx = $rx + $ux * ($startR + $r); $cy = $ry + $uy * ($startR + $r)
    $base = [Math]::Atan2($uy, $ux) + [Math]::PI
    $pts = @()
    for ($i = 0; $i -lt $n; $i++) { $a = $base + $i * 2 * [Math]::PI / $n; $pts += ,@(($cx + [Math]::Cos($a) * $r), ($cy + [Math]::Sin($a) * $r), $tpl[$i]) }
    @{ C = @($cx, $cy); R = $r; P = $pts }
}
function Unit([double]$x, [double]$y) { $dx = $x - $rx; $dy = $y - $ry; $r = [Math]::Sqrt($dx*$dx + $dy*$dy); @(($dx / $r), ($dy / $r)) }
function SegD($px, $py, $a, $b) { $abx = $b[0]-$a[0]; $aby = $b[1]-$a[1]; $len = $abx*$abx+$aby*$aby; $tt = [Math]::Max(0, [Math]::Min(1, (($px-$a[0])*$abx + ($py-$a[1])*$aby)/$len)); $cx = $a[0]+$abx*$tt-$px; $cy = $a[1]+$aby*$tt-$py; [Math]::Sqrt($cx*$cx+$cy*$cy) }

# ---------- Pruefung aller 6 Richtungen x 3 Groessen
$secs = @()
for ($i = 0; $i -lt 6; $i++) {
    $c = $by["c3_${i}_5"]; $cp = @([double]$c['x'], [double]$c['y']); $u = Unit $cp[0] $cp[1]
    $anc = @(($rx + $u[0] * $anchorR), ($ry + $u[1] * $anchorR))
    $minLine = 1e9; $minRing = 1e9; $minAnc = 1e9
    $rings = @{}; foreach ($s in 0, 1, 2) { $rings[$s] = Get-Ring $u[0] $u[1] $ringStart $s }
    foreach ($n in $nodes) {
        if ($n['id'] -eq $c['id']) { continue }
        $px = [double]$n['x']; $py = [double]$n['y']
        $d = SegD $px $py $cp $anc; if ($d -lt $minLine) { $minLine = $d }
        $da = [Math]::Sqrt(($px-$anc[0])*($px-$anc[0]) + ($py-$anc[1])*($py-$anc[1])); if ($da -lt $minAnc) { $minAnc = $da }
        foreach ($s in 0, 1, 2) { foreach ($q in $rings[$s].P) { $dq = [Math]::Sqrt(($px-$q[0])*($px-$q[0]) + ($py-$q[1])*($py-$q[1])); if ($dq -lt $minRing) { $minRing = $dq } } }
    }
    $secs += @{ Id = $c['id']; P = $cp; U = $u; A = $anc; Rings = $rings }
    '{0}: r={1}, Linie {2} lang, PoV-Knoten min. {3} von der Linie, {4} vom Cluster-Sockel, {5} von Ringknoten' -f $c['id'], [int][Math]::Sqrt(($cp[0]-$rx)*($cp[0]-$rx)+($cp[1]-$ry)*($cp[1]-$ry)), [int]($anchorR - [Math]::Sqrt(($cp[0]-$rx)*($cp[0]-$rx)+($cp[1]-$ry)*($cp[1]-$ry))), [int]$minLine, [int]$minAnc, [int]$minRing
}
"Baum bis r = $([int]$reach), Cluster-Sockel bei r = $([int]$anchorR), Ringe ab r = $([int]$ringStart), Large-Ring aussen bis r = $([int]($ringStart + 510))"

# ---------- Zeichnen
$W = 1800; $H = 1000
$bmp = New-Object System.Drawing.Bitmap($W, $H)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'ClearTypeGridFit'
$g.Clear([System.Drawing.Color]::FromArgb(255, 16, 18, 24))
function C($h) { [System.Drawing.ColorTranslator]::FromHtml($h) }
function Get-Font($s, $b) { New-Object System.Drawing.Font('Segoe UI', $s, $(if ($b) { [System.Drawing.FontStyle]::Bold } else { [System.Drawing.FontStyle]::Regular })) }
$fTitle = Get-Font 17 $true; $fHead = Get-Font 13 $true; $fTxt = Get-Font 10.5 $false; $fSmall = Get-Font 9 $false
$white = New-Object System.Drawing.SolidBrush((C '#e8e2d0')); $grey = New-Object System.Drawing.SolidBrush((C '#9aa0aa'))
$colLink = C '#323844'; $colSmall = C '#7d838e'; $colNot = C '#c2a86a'; $colKey = C '#e09a4a'; $colTrav = C '#555b68'
$colSock = C '#38d0e0'; $colOld = C '#ff8a3a'; $colNew = C '#c27bff'; $colAnchor = C '#ffd24a'

function New-View($px, $py, $pw, $ph, $wx0, $wy0, $wx1, $wy1) {
    $s = [Math]::Min($pw / ($wx1 - $wx0), $ph / ($wy1 - $wy0))
    @{ PX = $px; PY = $py; PW = $pw; PH = $ph; S = $s; CX = ($wx0 + $wx1) / 2; CY = ($wy0 + $wy1) / 2 }
}
function P($v, [double]$x, [double]$y) { @(($v.PX + $v.PW / 2 + ($x - $v.CX) * $v.S), ($v.PY + $v.PH / 2 - ($y - $v.CY) * $v.S)) }
function Dot($v, [double]$x, [double]$y, $col, [double]$pr) { $p = P $v $x $y; $g.FillEllipse((New-Object System.Drawing.SolidBrush($col)), [float]($p[0] - $pr), [float]($p[1] - $pr), [float](2 * $pr), [float](2 * $pr)) }
function Draw-Tree($v) {
    $g.SetClip((New-Object System.Drawing.RectangleF($v.PX, $v.PY, $v.PW, $v.PH)))
    $pen = New-Object System.Drawing.Pen($colLink, [float][Math]::Max(0.6, 7 * $v.S))
    foreach ($l in $t['links']) { $a = $by[$l[0]]; $b = $by[$l[1]]; if (-not $a -or -not $b) { continue }
        $p = P $v ([double]$a['x']) ([double]$a['y']); $q = P $v ([double]$b['x']) ([double]$b['y'])
        $g.DrawLine($pen, [float]$p[0], [float]$p[1], [float]$q[0], [float]$q[1]) }
    foreach ($n in $nodes) {
        $col = $colSmall; $rad = 13
        switch ($n['size']) { 'Notable' { $col = $colNot; $rad = 20 } 'Keystone' { $col = $colKey; $rad = 28 } 'Travel' { $col = $colTrav; $rad = 10 } 'Socket' { continue } default { if ($n['size'] -ne 'Small') { $col = $colKey; $rad = 26 } } }
        Dot $v ([double]$n['x']) ([double]$n['y']) $col ([Math]::Max(0.9, $rad * $v.S)) }
    foreach ($n in $nodes) { if ($n['size'] -eq 'Socket') { Ring-Mark $v ([double]$n['x']) ([double]$n['y']) $colSock 3 26 } }
    $g.ResetClip()
}
function Ring-Mark($v, [double]$x, [double]$y, $col, [double]$minPx, [double]$rad) {
    $p = P $v $x $y; $pr = [Math]::Max($minPx, $rad * $v.S)
    $g.FillEllipse((New-Object System.Drawing.SolidBrush((C '#10161c'))), [float]($p[0] - $pr), [float]($p[1] - $pr), [float](2 * $pr), [float](2 * $pr))
    $g.DrawEllipse((New-Object System.Drawing.Pen($col, [float][Math]::Max(1.5, $pr * 0.35))), [float]($p[0] - $pr), [float]($p[1] - $pr), [float](2 * $pr), [float](2 * $pr))
}
function Line($v, $a, $b, $col, [double]$w) { $p = P $v $a[0] $a[1]; $q = P $v $b[0] $b[1]; $g.DrawLine((New-Object System.Drawing.Pen($col, [float]$w)), [float]$p[0], [float]$p[1], [float]$q[0], [float]$q[1]) }
function Draw-Cluster($v, $sec, [int]$size, [double]$minPx) {
    $ring = $sec.Rings[$size]
    Line $v $sec.A $ring.P[0] $colNew ([Math]::Max(1.5, 9 * $v.S))
    $pen = New-Object System.Drawing.Pen($colNew, [float][Math]::Max(1.3, 8 * $v.S))
    $c = P $v $ring.C[0] $ring.C[1]; $rr = $ring.R * $v.S
    $g.DrawEllipse($pen, [float]($c[0] - $rr), [float]($c[1] - $rr), [float](2 * $rr), [float](2 * $rr))
    foreach ($q in $ring.P) {
        if ($q[2] -eq 'K') { Ring-Mark $v $q[0] $q[1] $colSock $minPx 24; continue }
        $isN = $q[2] -eq 'N'
        Dot $v $q[0] $q[1] $colNew ([Math]::Max($minPx * $(if ($isN) { 1.4 } else { 1 }), $(if ($isN) { 24 } else { 15 }) * $v.S)) }
}
function Draw-Anchor($v, $sec, [double]$minPx) {
    Line $v $sec.P $sec.A $colAnchor ([Math]::Max(1.5, 9 * $v.S))
    Ring-Mark $v $sec.P[0] $sec.P[1] $colOld ($minPx * 0.8) 28
    Ring-Mark $v $sec.A[0] $sec.A[1] $colAnchor ($minPx * 1.2) 36
}
function Frame($v, $title, $sub) {
    $g.DrawRectangle((New-Object System.Drawing.Pen((C '#4a4030'), 1.5)), [float]$v.PX, [float]$v.PY, [float]$v.PW, [float]$v.PH)
    $g.DrawString($title, $fHead, $white, [float]($v.PX + 10), [float]($v.PY + 8))
    if ($sub) { $g.DrawString($sub, $fSmall, $grey, (New-Object System.Drawing.RectangleF([float]($v.PX + 10), [float]($v.PY + 32), [float]($v.PW - 20), 44))) }
}
function Label($v, [double]$x, [double]$y, $text, [double]$dx = 8, [double]$dy = -8) { $p = P $v $x $y; $g.DrawString($text, $fSmall, $white, [float]($p[0] + $dx), [float]($p[1] + $dy)) }

$g.DrawString('PoV Cluster Jewels 2.0 für PoV 7.0.2 – Weg A: Linie nach außen, Sockel nur für Cluster-Juwele (Skizze aus den echten Baumdaten)', $fTitle, $white, 20, 14)

# Uebersicht mit allen 6 Richtungen, Beispiel-Clustern L/M/S
$v0 = New-View 20 60 900 900 (-5400) (-5400) 5400 5400
Draw-Tree $v0
$sizes = @(2, 1, 0, 2, 1, 0)
for ($i = 0; $i -lt 6; $i++) { Draw-Anchor $v0 $secs[$i] 5; Draw-Cluster $v0 $secs[$i] $sizes[$i] 1.6 }
Frame $v0 'Ganzer Baum: 6 Cluster-Sockel (gold) hinter den alten Stellen' 'Beispielhaft je Richtung ein Large-, Medium- oder Small-Cluster. Ohne Juwel steht nur der goldene Sockel da.'

# Zoom auf c3_3_5 (unten rechts im Spiel, -60 Grad)
$s3 = $secs[3]
$zc = @(($rx + $s3.U[0] * 4640), ($ry + $s3.U[1] * 4640))
$vA = New-View 940 60 840 560 ($zc[0] - 1100) ($zc[1] - 760) ($zc[0] + 1100) ($zc[1] + 760)
Draw-Tree $vA
Draw-Anchor $vA $s3 7; Draw-Cluster $vA $s3 2 3.5
Label $vA $s3.P[0] $s3.P[1] 'c3_3_5 (Attribut-Weg, wie heute)' 12 -2
Label $vA $s3.A[0] $s3.A[1] 'Cluster-Sockel (1 Punkt)' 14 -4
Label $vA $s3.Rings[2].C[0] $s3.Rings[2].C[1] 'Large Cluster' (-38) (-8)
Frame $vA 'Ausschnitt: Richtung c3_3_5 mit Large Cluster' ''

# Regeln
$lx = 940; $ly = 640
$g.DrawRectangle((New-Object System.Drawing.Pen((C '#4a4030'), 1.5)), $lx, $ly, 840, 320)
$g.DrawString('So funktioniert es', $fHead, $white, $lx + 10, $ly + 8)
$rows = @(
 'Von jeder alten Sockelstelle c3_0_5 … c3_5_5 (heute Attribut-Weg) führt eine Linie nach außen zu einem neuen Sockel.',
 'Der Sockel ist ein normaler Knoten: hinskillen kostet 1 Punkt. Er nimmt nur Cluster-Juwele an.',
 'Cluster-Juwele passen nur dort, nicht in PoVs 30 Sockel. Die inneren Sockel im Ring nehmen normale und Unique-Juwele.',
 'Mit Juwel wächst der Ring dahinter (Large 7+3+2, Medium 3+2+1, Small 2+1), Juwel heraus: Ring weg, Punkte zurück.',
 'Ohne Plugin: PoV erstattet die Punkte, das Juwel bleibt im Charakter gespeichert.')
$yy = $ly + 38
$items = @(@($colOld, 'alte Sockelstelle'), @($colAnchor, 'neuer Cluster-Sockel'), @($colNew, 'Cluster-Knoten'), @($colSock, 'Juwelsockel'))
foreach ($r in $rows) { $g.DrawString('•  ' + $r, $fTxt, $white, (New-Object System.Drawing.RectangleF(($lx + 14), $yy, 815, 40))); $yy += 44 }
$xx = $lx + 16
foreach ($it in $items) { $g.FillEllipse((New-Object System.Drawing.SolidBrush($it[0])), $xx, $ly + 292, 12, 12); $g.DrawString($it[1], $fSmall, $grey, $xx + 16, $ly + 289); $xx += 190 }

$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()
"gespeichert: $Out"
