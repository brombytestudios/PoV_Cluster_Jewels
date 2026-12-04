param([string]$Out)
# Skizze: Cluster-Juwele wuerfeln am Runic Anvil - drei Lesarten am Beispiel Large Cluster Jewel (Fire)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$W = 1800; $H = 1060
$bmp = New-Object System.Drawing.Bitmap($W, $H)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'ClearTypeGridFit'
$g.Clear([System.Drawing.Color]::FromArgb(255, 16, 18, 24))
function C($h) { [System.Drawing.ColorTranslator]::FromHtml($h) }
function Get-Font($s, $b) { New-Object System.Drawing.Font('Segoe UI', $s, $(if ($b) { [System.Drawing.FontStyle]::Bold } else { [System.Drawing.FontStyle]::Regular })) }
$fT = Get-Font 17 $true; $fH = Get-Font 13 $true; $fX = Get-Font 10.5 $false; $fS = Get-Font 9 $false; $fB = Get-Font 10.5 $true
$white = New-Object System.Drawing.SolidBrush((C '#e8e2d0')); $grey = New-Object System.Drawing.SolidBrush((C '#9aa0aa'))
$cFix = C '#e0b050'; $cRoll = C '#c27bff'; $cSock = C '#38d0e0'; $cAnc = C '#ffd24a'; $cFire = C '#ff7a3a'
function B($c) { New-Object System.Drawing.SolidBrush($c) }
function Pen($c, $w) { New-Object System.Drawing.Pen($c, [float]$w) }
function Frame($x, $y, $w, $h, $title, $sub) {
    $g.DrawRectangle((Pen (C '#4a4030') 1.5), $x, $y, $w, $h)
    $g.DrawString($title, $fH, $white, $x + 10, $y + 8)
    if ($sub) { $g.DrawString($sub, $fS, $grey, (New-Object System.Drawing.RectangleF(($x + 10), ($y + 32), ($w - 20), 48))) }
}
# Large-Ring: Vorlage SSNSSKNKSSNS, Knoten 0 oben (zum Cluster-Sockel)
function Ring($cx, $cy, $r, $smallRoll, $notRoll, $labels) {
    $tpl = 'SSNSSKNKSSNS'; $n = $tpl.Length
    $g.DrawEllipse((Pen (C '#6a5a7a') 3), [float]($cx - $r), [float]($cy - $r), [float](2 * $r), [float](2 * $r))
    $g.DrawLine((Pen $cAnc 3), [float]$cx, [float]($cy - $r - 60), [float]$cx, [float]($cy - $r))
    $g.DrawEllipse((Pen $cAnc 4), [float]($cx - 14), [float]($cy - $r - 74), 28, 28)
    $ni = 0
    for ($i = 0; $i -lt $n; $i++) {
        $a = -[Math]::PI / 2 + $i * 2 * [Math]::PI / $n
        $x = $cx + [Math]::Cos($a) * $r; $y = $cy + [Math]::Sin($a) * $r
        $c = $tpl[$i]
        if ($c -eq 'K') { $g.FillEllipse((B (C '#10161c')), [float]($x - 11), [float]($y - 11), 22, 22); $g.DrawEllipse((Pen $cSock 3), [float]($x - 11), [float]($y - 11), 22, 22); continue }
        $isN = $c -eq 'N'; $rr = $(if ($isN) { 15 } else { 8 })
        $roll = $(if ($isN) { $notRoll } else { $smallRoll })
        $col = $(if ($roll) { $cRoll } else { $cFix })
        $g.FillEllipse((B $col), [float]($x - $rr), [float]($y - $rr), [float](2 * $rr), [float](2 * $rr))
        if ($roll) { $g.DrawString('?', $fB, (B (C '#10121a')), [float]($x - 5), [float]($y - 10)) }
        if ($isN -and $labels) {
            $lx = $x + $(if ($x -ge $cx) { 20 } else { -20 }); $txt = $labels[$ni]; $ni++
            $sz = $g.MeasureString($txt, $fS)
            if ($x -lt $cx) { $lx -= $sz.Width }
            $g.DrawString($txt, $fS, $white, [float]$lx, [float]($y - 8))
        }
    }
}
$g.DrawString('Cluster-Juwele würfeln am Runic Anvil – drei Lesarten, Beispiel „Large Cluster Jewel (Fire)“ (Skizze)', $fT, $white, 20, 14)

$panels = @(
  @{ X = 20; T = '(a) Notables fest, kleine Knoten würfelbar'; S = 'Wörtlich gelesen: „große Notables fest, kleine würfeln“. Die 3 Notables bleiben je Juwel gleich. Die 7 kleinen Knoten würfeln 2 Wertzeilen aus einem Feuer-Pool (abwechselnd wie heute).'; Sm = $true; No = $false; L = @('Cinder Crown', 'Surtling Edge', 'Pyre Hunger'); Ex = @('kleine Knoten z. B.:', '+8% Burning Damage / +5% Fire Resistance', 'statt immer +6% Fire Damage / +4% Fire Penetration') },
  @{ X = 610; T = '(b) Large-Notables fest, Medium/Small würfelbar'; S = 'Large-Cluster bleiben wie heute (fest). Medium- und Small-Cluster würfeln ihre Notables aus dem Themen-Pool. Kleine Knoten überall fest.'; Sm = $false; No = $false; L = @('Cinder Crown', 'Surtling Edge', 'Pyre Hunger'); Ex = @('Medium (Fire) z. B.:', '2 aus 6: Ember Vein, Ashen Lingering, …', 'Small (Fire): 1 aus 4: Smoulder, …') },
  @{ X = 1200; T = '(c) Wie im Vorbild: Notables würfelbar'; S = 'Kleine Knoten je Thema fest (wie die Verzauberung im Vorbild). Alle Notables würfeln aus einem Themen-Pool ohne Doppelte; Large 3 aus ~8, Medium 2 aus ~6, Small 1 aus ~4.'; Sm = $false; No = $true; L = @('? (aus 8)', '? (aus 8)', '? (aus 8)'); Ex = @('Large (Fire) z. B.:', 'Cinder Crown + Pyre Hunger + Ember Vein', 'oder Surtling Edge + Smoulder + …') }
)
foreach ($p in $panels) {
    Frame $p.X 60 580 560 $p.T $p.S
    Ring ($p.X + 290) 370 150 $p.Sm $p.No $p.L
    $yy = 548
    foreach ($e in $p.Ex) { $g.DrawString($e, $fS, $(if ($yy -eq 548) { $grey } else { $white }), [float]($p.X + 14), [float]$yy); $yy += 18 }
}
# Legende
$lx = 30; $ly = 632
foreach ($it in @(@($cFix, 'fest (gehört zur Juwelart)'), @($cRoll, 'würfelbar am Runic Anvil'), @($cAnc, 'Cluster-Sockel'), @($cSock, 'Juwelsockel im Ring'))) {
    $g.FillEllipse((B $it[0]), $lx, $ly + 3, 12, 12); $g.DrawString($it[1], $fX, $white, $lx + 18, $ly - 1); $lx += 260 }

# Tooltip-Mock (Lesart a)
Frame 20 670 580 370 'Tooltip im Inventar (Beispiel Lesart a)' ''
$tx = 40; $ty = 712
$g.FillRectangle((B (C '#1c1a16')), $tx, $ty, 540, 312); $g.DrawRectangle((Pen (C '#8a6a2a') 2), $tx, $ty, 540, 312)
$g.DrawString('Large Cluster Jewel (Fire)', (Get-Font 13 $true), (B (C '#e0874a')), $tx + 12, $ty + 10)
$g.DrawString('Unique Jewel', $fS, $grey, $tx + 12, $ty + 34)
$lines = @(@($cFix, 'Notables: Cinder Crown, Surtling Edge, Pyre Hunger'), @($cRoll, 'Kleine Knoten (gewürfelt):'), @($cRoll, '   4× +8% Burning Damage'), @($cRoll, '   3× +5% Fire Resistance'), @($cFix, '2 Juwelsockel'), @($grey.Color, ''), @($grey.Color, 'Fits only the Cluster Jewel Sockets at the edge'), @($grey.Color, 'of the passive tree. Reroll at a Runic Anvil.'))
$yy = $ty + 62
foreach ($l in $lines) { $g.DrawString($l[1], $fX, (B $l[0]), $tx + 12, $yy); $yy += 26 }

# Anvil-Mock
Frame 610 670 580 370 'Runic Anvil mit Cluster-Juwel' ''
$ax = 630; $ay = 712
$g.FillRectangle((B (C '#181c22')), $ax, $ay, 540, 312); $g.DrawRectangle((Pen (C '#3a5a7a') 2), $ax, $ay, 540, 312)
$g.DrawRectangle((Pen $cRoll 3), $ax + 20, $ay + 20, 64, 64); $g.DrawString('Juwel', $fS, $white, $ax + 30, $ay + 42)
$g.DrawString('Cluster neu würfeln', (Get-Font 12 $true), $white, $ax + 100, $ay + 22)
$g.DrawString('alle würfelbaren Zeilen werden ersetzt', $fX, $grey, $ax + 100, $ay + 48)
$g.DrawString('Kosten: 30 Azurite Dust (Small 10, Medium 20)', $fX, (B $cAnc), $ax + 20, $ay + 104)
$g.DrawString('aus dem Vorrat des Ambosses, wie beim Schmieden', $fS, $grey, $ax + 20, $ay + 128)
$g.DrawString('Glyph of Memory: eine gewürfelte Zeile bleibt (optional)', $fX, $white, $ax + 20, $ay + 160)
$g.DrawString('gesperrt bei: korrumpiert, gespiegelt (PoV und eigene Sperren)', $fX, (B (C '#ff6a5a')), $ax + 20, $ay + 192)
$g.FillRectangle((B (C '#3a2e18')), $ax + 380, $ay + 250, 140, 42); $g.DrawRectangle((Pen $cAnc 2), $ax + 380, $ay + 250, 140, 42)
$g.DrawString('Schmieden', $fB, $white, $ax + 412, $ay + 260)

# Migration
Frame 1200 670 580 370 'Bestehende Cluster-Juwele' ''
$rows = @('Ohne Wurf-Daten gilt der heutige Inhalt als „Grundwurf“: nichts ändert sich, bis man selbst am Amboss würfelt.',
          'Gespeichert wird der Wurf im Item (eigener Schlüssel); PoV trägt ihn beim Einsetzen mit in den Sockel und zurück.',
          'Nicht in PoVs Affix-System: PoVs Neuberechnung beim Laden fasst ihn nicht an.',
          'Die 18 Juwelarten (Ids) bleiben gleich, PoV7 Respec bleibt verträglich.')
$yy = 712
foreach ($r in $rows) { $g.DrawString('•  ' + $r, $fX, $white, (New-Object System.Drawing.RectangleF(1216, $yy, 550, 70))); $yy += 74 }

$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()
"gespeichert: $Out"
