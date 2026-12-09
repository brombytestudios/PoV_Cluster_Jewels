![PoV Cluster Jewels](https://cdn.hexium.gg/upload/3516/images/e4221b1963e7a62e164e9137.png)

# PoV Cluster Jewels

> **Unofficial sub mod** by Valheim_Senfdeckel. It is not part of Path of Valheiman and is not made, supported or endorsed by treextr or by the authors of the other mods it works with.

> **For Path of Valheiman 7 (7.5.1).** PoV 7 is not on Hexium yet, so this package lists no PoV dependency: install **Path of Valheiman 7** yourself. This package replaces **PoV Cluster Jewels PoV 7 temporary**, which is no longer listed. It is the same plugin: remove the old package before you install this one, and never install both. Settings and cluster jewels carry over (same plugin ID and config file). **PoV 6 is no longer supported:** the last version for PoV 6.0.16 is 1.3.0, which stays in the version list of this package.

Unofficial add-on for **Path of Valheiman 7** (7.5.1): 36 cluster jewels with their own sockets at the outer edge of the passive tree. A socketed cluster jewel grows a ring of extra passive nodes, notables and jewel sockets.

## Features

- **Six Cluster Jewel Sockets:** a line leads outward from each of the six old outer socket positions of the tree to a new socket. Allocating it costs 1 point, as usual after the node before it. These sockets take only cluster jewels, and cluster jewels fit only there.
- 36 jewels: Small, Medium and Large, each in twelve themes: Fire, Frost, Lightning, Steel, Fletching, Bulwark, Venom, Sorcery, Warband, Runeward, Fleetfoot and Banners. Each theme has its own small passive pool, six notables and its own icons.
- Each jewel adds a ring of real PoV nodes behind its socket:
  - Large: 7 passives, 3 notables, 2 jewel sockets
  - Medium: 3 passives, 2 notables, 1 jewel socket
  - Small: 2 passives, 1 notable
- The inner sockets of a ring take normal and unique PoV jewels.
- **Reroll the small passives at the Runic Anvil.** The small passives of a jewel use two lines from its theme's pool (6 to 7 lines per theme, for example Fire: fire damage, fire penetration, burning damage, burning buildup …). A reroll costs 10, 20 or 30 Azurite Dust (Small, Medium, Large) and never gives exactly the same two lines; with a Glyph of Memory one line stays. Notables stay fixed. The tooltip shows the current lines. Corrupted, mirrored and unidentified cluster jewels cannot be rerolled; other glyphs and alloys do not work on cluster jewels.
- New drops come with a random roll. Jewels from before 2.1 keep their lines until you reroll them.
- Drop weights apply per jewel kind (size and theme), so with twelve themes cluster jewels drop about twice as often as with six. Lower the weights in the config if that is too much.
- Allocating, refunding and saving are handled by PoV itself. Admin and test command: `cluster_give [small|medium|large|all] [theme|all] [count]`.

## All jewels

36 jewels: each of the twelve themes comes as Small, Medium and Large. The notables of a jewel are fixed, with the values below. Its small passives are two lines rolled from the theme's pool (second table) and can be rerolled at the Runic Anvil.

| Theme | Small (1 notable) | Medium (2 notables) | Large (3 notables) |
|---|---|---|---|
| Fire | **Smoulder** (+20% Burning Damage) | **Ember Vein** (+15% Fire Damage); **Ashen Lingering** (+10% Faster Burning, +5% Fire Damage over Time) | **Cinder Crown** (+15% Fire Damage, +40% Burning Buildup); **Surtling Edge** (+12% Fire Penetration); **Pyre Hunger** (+10% Faster Burning, +20% Burning Damage) |
| Frost | **Numbing Cold** (+10% Frost Damage, +10% Chill Duration) | **Glacial Core** (+15% Frost Damage); **Endless Winter** (+5% Frost Damage over Time) | **Hoarfrost Edge** (+12% Frost Penetration); **Frozen Fracture** (+20% Damage against Frozen, 15% of damage gained as extra frost); **Winter's Grip** (+10% Chill Duration, +20% Chill Damage) |
| Lightning | **Spark Echo** (+10% Lightning Damage, +10% Shock Duration) | **Charged Air** (+25% Shock Effect); **Rolling Thunder** (+15% Lightning Damage) | **Thunder Crown** (+15% Lightning Damage, +40% Shock Buildup); **Storm Lance** (+12% Lightning Penetration); **Static Bite** (+40% Shock Buildup, +25% Shock Effect) |
| Steel | **Whetstone** (+15% Melee Damage) | **Battle Rhythm** (+5% Melee Attack Speed); **Keen Edge** (+30% Melee Critical Chance) | **Iron Tempest** (+15% Melee Damage, +5% Melee Attack Speed); **Bonesplitter** (+30% Melee Critical Chance, +20% Melee Critical Damage); **Heavy Hand** (+15% Blunt Damage, +40% Stagger Buildup) |
| Fletching | **Feathered Shaft** (+15% Projectile Damage) | **Long Draw** (+15% Ranged Damage); **Steady Aim** (+30% Ranged Critical Chance) | **Raven's Volley** (+15% Projectile Damage, +10% Arrow Speed); **Hawk's Gaze** (+30% Bow Critical Chance, +20% Bow Critical Damage); **Split Nock** (+20% Additional Arrow Chance) |
| Bulwark | **Forged Skin** (+15% Armour) | **Thick Hide** (+7.5% Maximum Life); **Mountain Stance** (+10% Stagger Resistance, +10% Block Power) | **Unbending Oak** (+15% Armour, +10% Stagger Resistance); **Iron Blood** (+15% Life Regeneration, +5 Armour); **Runic Mantle** (+20 Rune Shield, +12.5% Rune Shield Regeneration) |
| Venom | **Festering Bite** (+25% Poison Buildup, +20% Poisoning Damage) | **Adder's Kiss** (+5% Poison Damage over Time); **Opened Vein** (+5% Physical Damage over Time, +20% Bleeding Damage) | **Nidhogg's Venom** (+15% Poison Damage, +25% Poison Buildup, +20% Poisoning Damage); **Red Harvest** (+30% Critical Chance against Bleeding, +20% Damage against Bleeding); **Bog Rot** (+12% Poison Penetration) |
| Sorcery | **Galdr Whisper** (+15% Spell Damage, +10% Maximum Eitr) | **Well of Vision** (+15% Eitr Regeneration); **Wide Sigil** (+10% Spell Area, +5% Cast Speed) | **Allfather's Sign** (+30% Elemental Magic Critical Chance, +20% Elemental Magic Critical Damage); **Spirit Tide** (+15% Spirit Damage, 5% of damage gained as extra spirit); **Deep Well** (10% Lower Eitr Cost, +10% Maximum Eitr) |
| Warband | **Sworn Thrall** (+20% Minion Damage, +12.5% Minion Life) | **Light Yoke** (+12% Minion Reservation Efficiency); **Shieldmate** (+20% Companion Damage) | **Hird Muster** (+20% Minion Damage, +5% Minion Attack Speed); **Bone Oath** (+12.5% Minion Life, 3.75% Less Damage Taken by Minions); **Pack Leader** (+20% Companion Damage, +12.5% Companion Life) |
| Runeward | **Warding Stave** (+15 Rune Shield, +12.5% Rune Shield Regeneration) | **Quick Rune** (+12.5% Rune Shield Regeneration, 12.5% Faster Rune Shield Recovery); **Eitr Ward** (+10% Maximum Eitr, +12.5% Rune Shield) | **Rune Wall** (+12.5% Rune Shield, 12.5% Faster Rune Shield Recovery); **Woven Sigils** (+15% Eitr Regeneration, +12.5% Rune Shield); **Deep Ward** (+10 Maximum Eitr, +15 Rune Shield) |
| Fleetfoot | **Hare's Leap** (+7.5% Evasion, +5% Movement Speed) | **Long Breath** (+12.5% Maximum Stamina); **Light Step** (10% Cheaper Dodging) | **Skadi's Stride** (+5% Movement Speed, +10% Stamina Regeneration); **Shadow in the Pines** (+7.5% Evasion, 7.5% increased Evasion); **Tireless Hunter** (+12.5% Maximum Stamina, +10% Stamina Regeneration) |
| Banners | **Raised Standard** (+10% Aura Area) | **War Presence** (+10% Aura Effect); **Lingering Call** (+3 s Aura Linger) | **Raven Banner** (+15% Aura Damage, +10% Aura Effect); **Berserkergang** (+5 Maximum Rage, +10% Rage Effect); **Smouldering Grudge** (10% Slower Rage Loss, +1.25 s Rage Loss Delay) |

**Small passive pools**

| Theme | Small passive pool |
|---|---|
| Fire | Fire Damage, Fire Penetration, Burning Damage, Fire Damage over Time, Burning Buildup, Damage against Burning, Faster Burning |
| Frost | Frost Damage, Frost Penetration, Frost Damage over Time, Chill Buildup, Damage against Frozen, Chill Duration |
| Lightning | Lightning Damage, Lightning Penetration, Lightning Damage over Time, Shock Buildup, Shock Effect, Shock Duration |
| Steel | Melee Damage, Melee Attack Speed, Melee Critical Chance, Melee Critical Damage, Stagger Buildup, One-Handed Attack Speed |
| Fletching | Projectile Damage, Ranged Critical Chance, Projectile Speed, Additional Projectile Chance, Ranged Damage, Draw Speed, Chain Chance |
| Bulwark | Armour, Life, Life Regeneration, Maximum Life, Rune Shield, Block Power |
| Venom | Poison Damage over Time, Bleed Buildup, Poison Damage, Damage against Poisoned, Bleeding Damage, Physical Damage over Time, Poison Buildup |
| Sorcery | Spell Damage, Eitr Regeneration, Spell Area, Cast Speed, Maximum Eitr, Spirit Damage, Elemental Magic Damage |
| Warband | Minion Damage, Minion Life, Minion Reservation Efficiency, Minion Resistances, Minion Attack Speed, Companion Damage, Companion Life |
| Runeward | Rune Shield, Rune Shield Regeneration, Increased Rune Shield, Faster Rune Shield Recovery, Maximum Eitr, Eitr Regeneration |
| Fleetfoot | Evasion, Stamina Regeneration, Movement Speed, Maximum Stamina, Cheaper Dodging, Cheaper Jumping |
| Banners | Aura Area, Aura Effect, Aura Linger, Aura Damage, Rage Effect, Maximum Rage, Slower Rage Loss |

## Installation

Install with a mod manager (for example Gale), or put the DLL into `BepInEx/plugins/Valheim_Senfdeckel-PoV_Cluster_Jewels/`.

**Install on the server and on every player.** Drops are rolled with the local config of whoever rolls them, so keep the config the same everywhere.

## Configuration

`BepInEx/config/senfdeckel.povclusterjewels.cfg`, created on first start (the descriptions in the file are in German for now):

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Tree | Anchor nodes | `c3_0_5` … `c3_5_5` | Nodes the six cluster sockets attach to |
| Drops | Small / Medium / Large weight | 3 / 2 / 1 | Weight of each jewel kind (per theme) in PoV's unique jewel pool |
| Drops | Small / Medium / Large minimum level | 20 / 45 / 70 | Minimum level for each size |
| Drops | Rolled small passives | true | New drops get a random roll |
| Anvil | Reroll small passives | true | Allow rerolling at the Runic Anvil |
| Anvil | Small / Medium / Large cost | 10 / 20 / 30 | Azurite Dust per reroll |
| Anvil | Glyph of Memory | true | A Glyph of Memory keeps one line |

## Compatibility

- Requires Path of Valheiman **7**. Live on our server since 2026-12-09 (our Version 3.0.0) with **PoV 7.5.1**, on the server and on every player. Version 2.2.1 is the same code as 2.2.0.
  - Server run without players: 77 plugins loaded, 0 failed; this mod registered its 36 cluster jewel kinds with the cluster sockets active.
  - Free test by one player, about 17 minutes: the client loaded 101 plugins, 0 failed, with no error line of this mod. It checked 195 value lines (0 invalid) and loaded a character with 3 socketed cluster jewels (42 ring nodes).
  - Offline checks against the PoV 7.5.1 file pass (167 checks, none failed), as under PoV 7.5.0, 7.4.0 and 7.3.0.
- Earlier in use on our server with PoV 7.0.2, 7.2.1 and 7.3.0; version 2.2.0 since 2026-12-04. The six newer themes have not been checked one by one in game.
- Ravens' nest: read from the code against PoV 7.3.0, the mod does not accept a cluster jewel in the ravens' nest sockets that PoV 7.3.0 added. This was not read again for 7.4 and 7.5 and has not been tried in game.
- **PoV 6 is no longer supported.** On PoV 6 version 2.x only logs a warning and adds no nodes. The last version for PoV 6.0.16 is 1.3.0 of this package (same reroll features, but only the first six themes).
- Coming from PoV 6: the jewel types are the same, so existing cluster jewels stay. If a jewel sat in an old socket, PoV gives it back and refunds the points.
- Without the plugin PoV refunds the points of sockets and rings; the jewel stays stored in the character and is back once the plugin is installed again. Loose cluster jewels in chests or inventories are deleted by Valheim, so **do not remove the mod once cluster jewels exist**.

## Credits

- [Path of Valheiman](https://valheim.hexium.gg/mods/treextr/PathOfValheiman) by treextr. This is an **unofficial add-on**, not affiliated with or endorsed by treextr. It ships no Path of Valheiman code or graphics and hooks into PoV at runtime.
- Icons and models are original work, rendered with the author's own tools.

## Source in this repository

- `src-pov7`: the current 2.x line for Path of Valheiman 7 that this page describes. Build it with `Build-PoVClusterJewels.ps1 -Line pov7`. The source says 2.2.0; version 2.2.1 on Hexium is the same code with only the version number raised.
- `src`: the 1.x line for Path of Valheiman 6.0.16 (last version 1.3.0). PoV 6 is no longer supported.

## Download

Releases are on Hexium: https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Cluster_Jewels

## Building

C# 5, compiled with `csc` from .NET Framework 4 by the `Build-*.ps1` script in this repository. The script expects a
local Valheim dedicated server with BepInEx (and Path of Valheiman where needed) in a `server` folder next to the
`Tools` folder this project came from; adjust the paths to build elsewhere. Offline tests, where present, are in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or
redistribute it. See `LICENSE`.
