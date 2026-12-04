<#
.SYNOPSIS
Baut das Plugin "PoV Cluster Jewels" nach Tools\PoVClusterJewels\dist\Senfdeckel-PoVClusterJewels\.

.DESCRIPTION
- Kompiliert mit dem in Windows enthaltenen csc.exe (.NET Framework 4, C# 5), wie die anderen eigenen Plugins.
- Referenzen: BepInEx.dll und 0Harmony.dll aus dem BepInExPack in downloads\ (Version laut Tools\mods.json),
  assembly_valheim.dll und UnityEngine-Dateien aus server\valheim_server_Data\Managed.
  Path of Valheiman wird nicht referenziert, das Plugin spricht es zur Laufzeit per Reflection an.
- Bettet die Symbole icons\sfcj-<code>.png als Ressourcen SFClusterJewels.icon.<code>.png ein: Linie 1.2 die 18 der
  ersten sechs Themen, Linie pov7 ab 2.2.0 alle 36 (gezeichnet von
  Tools\PoVIconForge\Make-Icons.ps1 -Install; die PNGs liegen fertig im Ordner, das Skript muss nur bei Aenderungen neu laufen).
- Ergebnis: dist\Senfdeckel-PoVClusterJewels\PoVClusterJewels.dll und dist\Senfdeckel-PoVClusterJewels.sha256.txt.
  Gehoert nach BepInEx\plugins\Senfdeckel-PoVClusterJewels\ bei allen Spielern und auf dem Server.

- -Line pov7 (seit 2.0.0, 04.12.2026): baut die Linie fuer PoV 7 aus src-pov7\ nach dist-pov7\. Ohne Parameter wie
  bisher die Linie 1.2.x fuer PoV 6.0.16 aus src\ nach dist\ (Installer, ModZips und Hexium bauen von dort).

.EXAMPLE
.\Tools\PoVClusterJewels\Build-PoVClusterJewels.ps1
.\Tools\PoVClusterJewels\Build-PoVClusterJewels.ps1 -Line pov7
#>
[CmdletBinding()]
param([ValidateSet('1.2', 'pov7')][string]$Line = '1.2')
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$root = Split-Path -Parent (Split-Path -Parent $here)
$suffix = if ($Line -eq 'pov7') { '-pov7' } else { '' }
$src = Join-Path $here ('src' + $suffix)
$distDir = Join-Path $here ('dist' + $suffix)
$out = Join-Path $distDir 'Senfdeckel-PoVClusterJewels'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'csc.exe (.NET Framework 4) nicht gefunden.' }

$mods = Get-Content (Join-Path $root 'Tools\mods.json') -Raw | ConvertFrom-Json
$bep = $mods.packages | Where-Object { $_.kind -eq 'bepinex' } | Select-Object -First 1
$core = Join-Path $root ("downloads\{0}-{1}-{2}\extracted\BepInExPack_Valheim\BepInEx\core" -f $bep.namespace, $bep.name, $bep.version)
foreach ($n in 'BepInEx.dll', '0Harmony.dll') { if (-not (Test-Path (Join-Path $core $n))) { throw "$n fehlt in $core. Erst Tools\Install-Mods.ps1 -DownloadOnly." } }
$managed = Join-Path $root 'server\valheim_server_Data\Managed'
$gameRefs = @('assembly_valheim.dll', 'assembly_utils.dll', 'UnityEngine.dll', 'UnityEngine.CoreModule.dll', 'netstandard.dll') | ForEach-Object { Join-Path $managed $_ } | Where-Object { Test-Path $_ }
foreach ($n in 'assembly_valheim.dll', 'UnityEngine.CoreModule.dll') { if (-not ($gameRefs | Where-Object { $_ -like "*\$n" })) { throw "$n fehlt in $managed." } }

# Linie 1.2: die 18 Symbole der sechs ersten Themen. Linie pov7 (ab 2.2.0): dazu die sechs weiteren Themen, 36 Symbole.
$firstThemes = 'fi', 'fr', 'li', 'st', 'fl', 'bu'
$icons = @(Get-ChildItem (Join-Path $here 'icons') -Filter 'sfcj-*.png' | Sort-Object Name)
if ($Line -ne 'pov7') { $icons = @($icons | Where-Object { $firstThemes -contains $_.BaseName.Substring(6) }) }
$wantIcons = if ($Line -eq 'pov7') { 36 } else { 18 }
if ($icons.Count -ne $wantIcons) { throw "Erwartet $wantIcons Symbole icons\sfcj-*.png, gefunden $($icons.Count). Erst Tools\PoVIconForge\Make-Icons.ps1 -Install." }
$resArgs = $icons | ForEach-Object { '/resource:{0},SFClusterJewels.icon.{1}.png' -f $_.FullName, $_.BaseName.Substring(5) }

if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out | Out-Null

$dll = Join-Path $out 'PoVClusterJewels.dll'
$refArgs = @(("/r:" + (Join-Path $core 'BepInEx.dll')), ("/r:" + (Join-Path $core '0Harmony.dll')), '/r:System.dll', '/r:System.Core.dll') +
           ($gameRefs | ForEach-Object { "/r:$_" })
& $csc /nologo /target:library /platform:anycpu /optimize+ /codepage:65001 /warnaserror+ ("/out:" + $dll) @refArgs @resArgs `
    (Join-Path $src 'PoVClusterJewels.cs')
if ($LASTEXITCODE -ne 0) { throw 'Kompilieren fehlgeschlagen.' }

$lines = foreach ($f in Get-ChildItem $out -File) { '{0}  {1}  {2} Byte' -f (Get-FileHash $f.FullName -Algorithm SHA256).Hash, $f.Name, $f.Length }
$lines | Set-Content (Join-Path $distDir 'Senfdeckel-PoVClusterJewels.sha256.txt') -Encoding ASCII
$lines | ForEach-Object { Write-Host $_ }
Write-Host "Gebaut: $out (gegen BepInEx aus $($bep.name) $($bep.version))"
