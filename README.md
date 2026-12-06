![PoV Cluster Jewels](https://cdn.hexium.gg/upload/3513/images/d48121c5ce146e73f7d200c7.png)

# PoV Cluster Jewels

> **Unofficial sub mod** by Valheim_Senfdeckel. It is not part of Path of Valheiman and is not made, supported or endorsed by treextr or by the authors of the other mods it works with.

Unofficial add-on for **Path of Valheiman 6.0.16**: 18 cluster jewels for the outermost jewel sockets of the passive tree. A socketed cluster jewel grows a ring of extra passive nodes, notables and jewel sockets around its socket.

> Playing the **Path of Valheiman 7 beta**? Use [PoV Cluster Jewels PoV 7 temporary](https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Cluster_Jewels_PoV_7_temporary) instead; never install both.

## Features

- 18 jewels: Small, Medium and Large, each in six themes: Fire, Frost, Lightning, Steel, Fletching and Bulwark.
- They fit only the six outermost jewel sockets of the PoV passive tree.
- Each jewel adds a ring of real PoV nodes to its socket:
  - Large: 7 passives, 3 notables, 2 jewel sockets
  - Medium: 3 passives, 2 notables, 1 jewel socket
  - Small: 2 passives, 1 notable
- Values come from PoV 6.0.16's own tree nodes. The notables have their own names, such as Cinder Crown, Thunder Crown, Raven's Volley and Unbending Oak.
- The new inner sockets take normal and unique PoV jewels, but no cluster jewels.
- **Reroll the small passives at the Runic Anvil.** The small passives of a jewel use two lines from its theme's pool (6 to 7 lines per theme, for example Fire: fire damage, fire penetration, burning damage, burning buildup …). A reroll costs 10, 20 or 30 Azurite Dust (Small, Medium, Large) and never gives exactly the same two lines; with a Glyph of Memory one line stays. Notables stay fixed. The tooltip shows the current lines. Corrupted, mirrored and unidentified cluster jewels cannot be rerolled; other glyphs and alloys do not work on cluster jewels.
- New drops come with a random roll. Jewels from before 1.3 keep their lines until you reroll them.
- Allocating, refunding, searching and saving are handled by PoV itself. Removing a cluster jewel returns its points.
- Drops come from PoV's unique jewel pool: weight Small 3, Medium 2, Large 1; minimum level 20, 45 and 70.
- Admin and test command: `cluster_give [small|medium|large|all] [theme|all] [count]`.

## All jewels

18 jewels: each of the six themes comes as Small, Medium and Large. The notables of a jewel are fixed, with the values below. Its small passives are two lines rolled from the theme's pool (second table) and can be rerolled at the Runic Anvil.

| Theme | Small (1 notable) | Medium (2 notables) | Large (3 notables) |
|---|---|---|---|
| Fire | **Smoulder** (+20% Burning Damage) | **Ember Vein** (+15% Fire Damage); **Ashen Lingering** (+10% Faster Burning, +5% Fire Damage over Time) | **Cinder Crown** (+15% Fire Damage, +40% Burning Buildup); **Surtling Edge** (+12% Fire Penetration); **Pyre Hunger** (+10% Faster Burning, +20% Burning Damage) |
| Frost | **Numbing Cold** (+10% Frost Damage, +10% Chill Duration) | **Glacial Core** (+15% Frost Damage); **Endless Winter** (+5% Frost Damage over Time) | **Hoarfrost Edge** (+12% Frost Penetration); **Frozen Fracture** (+20% Damage against Frozen, 15% of damage gained as extra frost); **Winter's Grip** (+10% Chill Duration, +20% Chill Damage) |
| Lightning | **Spark Echo** (+10% Lightning Damage, +10% Shock Duration) | **Charged Air** (+25% Shock Effect); **Rolling Thunder** (+15% Lightning Damage) | **Thunder Crown** (+15% Lightning Damage, +40% Shock Buildup); **Storm Lance** (+12% Lightning Penetration); **Static Bite** (+40% Shock Buildup, +25% Shock Effect) |
| Steel | **Whetstone** (+15% Melee Damage) | **Battle Rhythm** (+5% Melee Attack Speed); **Keen Edge** (+30% Melee Critical Chance) | **Iron Tempest** (+15% Melee Damage, +5% Melee Attack Speed); **Bonesplitter** (+30% Melee Critical Chance, +20% Melee Critical Damage); **Heavy Hand** (+15% Blunt Damage, +40% Stagger Buildup) |
| Fletching | **Feathered Shaft** (+15% Projectile Damage) | **Long Draw** (+15% Ranged Damage); **Steady Aim** (+30% Ranged Critical Chance) | **Raven's Volley** (+15% Projectile Damage, +10% Arrow Speed); **Hawk's Gaze** (+30% Bow Critical Chance, +20% Bow Critical Damage); **Split Nock** (+20% Additional Arrow Chance) |
| Bulwark | **Forged Skin** (+15% Armour) | **Thick Hide** (+7.5% Maximum Life); **Mountain Stance** (+10% Stagger Resistance, +10% Block Power) | **Unbending Oak** (+15% Armour, +10% Stagger Resistance); **Iron Blood** (+15% Life Regeneration, +5 Armour); **Runic Mantle** (+20 Rune Shield, +12.5% Rune Shield Regeneration) |

**Small passive pools**

| Theme | Small passive pool |
|---|---|
| Fire | Fire Damage, Fire Penetration, Burning Damage, Fire Damage over Time, Burning Buildup, Damage against Burning, Faster Burning |
| Frost | Frost Damage, Frost Penetration, Frost Damage over Time, Chill Buildup, Damage against Frozen, Chill Duration |
| Lightning | Lightning Damage, Lightning Penetration, Lightning Damage over Time, Shock Buildup, Shock Effect, Shock Duration |
| Steel | Melee Damage, Melee Attack Speed, Melee Critical Chance, Melee Critical Damage, Stagger Buildup, One-Handed Attack Speed |
| Fletching | Projectile Damage, Ranged Critical Chance, Projectile Speed, Additional Projectile Chance, Ranged Damage, Draw Speed, Chain Chance |
| Bulwark | Armour, Life, Life Regeneration, Maximum Life, Rune Shield, Block Power |

## Installation

Install with a mod manager (for example Gale), or put the DLL into `BepInEx/plugins/Valheim_Senfdeckel-PoV_Cluster_Jewels/`.

**Install on the server and on every player.** Drops are rolled with the local config of whoever rolls them, so keep the config the same everywhere.

## Configuration

`BepInEx/config/senfdeckel.povclusterjewels.cfg`, created on first start (the descriptions in the file are in German for now):

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Tree | Outer sockets | empty | Sockets that accept cluster jewels; empty means the sockets farthest from the centre |
| Drops | Small / Medium / Large weight | 3 / 2 / 1 | Weight in PoV's unique jewel pool |
| Drops | Small / Medium / Large minimum level | 20 / 45 / 70 | Minimum level for each size |
| Drops | Rolled small passives | true | New drops get a random roll |
| Anvil | Reroll small passives | true | Allow rerolling at the Runic Anvil |
| Anvil | Small / Medium / Large cost | 10 / 20 / 30 | Azurite Dust per reroll |
| Anvil | Glyph of Memory | true | A Glyph of Memory keeps one line |

## Compatibility

- Requires Path of Valheiman 6.0.16 (Valheim 1.0.32).
- For Path of Valheiman 7 (beta) use PoV Cluster Jewels PoV 7 temporary; the jewel types are the same in both.
- Version 1.3.0 is not tested in game yet. Its reroll features come from the PoV 7 version, which runs on our server.
- **Do not remove the mod once cluster jewels exist in your world.** Valheim deletes items it does not know; PoV refunds the points, but the jewels are lost.

## Credits

- [Path of Valheiman](https://valheim.hexium.gg/mods/treextr/PathOfValheiman) by treextr. This is an **unofficial add-on**, not affiliated with or endorsed by treextr. It ships no Path of Valheiman code or graphics and hooks into PoV at runtime.
- Icons and models are original work, rendered with the author's own tools.

## Source in this repository

- `src`: the line for Path of Valheiman 6.0.16 that this page describes.
- `src-pov7`: the 2.x line for the Path of Valheiman 7 beta, published on Hexium as [PoV Cluster Jewels PoV 7 temporary](https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Cluster_Jewels_PoV_7_temporary). Build it with `Build-PoVClusterJewels.ps1 -Line pov7`.

## Download

Releases are on Hexium: https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Cluster_Jewels

## Building

C# 5, compiled with `csc` from .NET Framework 4 by the `Build-*.ps1` script in this repository. The script expects a
local Valheim dedicated server with BepInEx (and Path of Valheiman where needed) in a `server` folder next to the
`Tools` folder this project came from; adjust the paths to build elsewhere. Offline tests, where present, are in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or
redistribute it. See `LICENSE`.
