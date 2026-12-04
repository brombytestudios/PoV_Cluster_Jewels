// PoV Cluster Jewels 2.0: Cluster-Juwele wie in Path of Exile fuer Path of Valheiman 7 (Valheim 1.0.32).
// Linie 2.x nur fuer PoV 7; die Linie 1.2.x (Tools\PoVClusterJewels\src) bleibt fuer PoV 6.0.16.
//
// - 18 neue PoV-Juwelarten (Small/Medium/Large x Fire/Frost/Lightning/Steel/Fletching/Bulwark). Sie werden an
//   PassiveTree.Jewels.All angehaengt, bevor ObjectDB.Awake laeuft; PoV baut daraus selbst Prefab, Symbol, Tooltip,
//   das Einsetzen in Juwelsockel und den Unique-Drop (Kind.GlobalWeight / GlobalMinLevel). Ids wie in 1.2.x.
// - Seit 2.2.0 (Wahl des Nutzers, 04.12.2026): sechs weitere Themen Venom, Sorcery, Warband, Runeward, Fleetfoot, Banners,
//   also 36 Juwelarten. Die 18 von 2.0 bleiben mit Id und Reihenfolge in Jewels.All, die neuen stehen dahinter. Symbole
//   aus Tools\PoVIconForge (eigene Seeds ab 1400).
// - Seit 2.1.0 (Entscheidung des Nutzers, 04.12.2026, Lesart a): Notables bleiben je Juwelart fest; die kleinen Passive
//   wuerfeln zwei Wertzeilen aus einem Themen-Pool (6-7 echte PoV-7.0.2-Werte), im Ring abwechselnd wie bisher. Der Wurf
//   steht im Item unter senfdeckel.cluster.roll ("1:<Id>,<Id>"), wandert ueber Gem.Data mit in den Sockel und zurueck und
//   liegt ausserhalb von PoVs Affix-System (pt.loot). Ohne Schluessel gilt der Inhalt von 2.0 ("Grundwurf": Pool 0 und 1),
//   alte Juwele aendern sich also nicht. Neu gefallene Cluster-Juwele kommen gewuerfelt (Postfix LootDrops.Materialize).
//   Neu wuerfeln am Runic Anvil ueber PoVs eigenen Ablauf (Craft.Commit): Prefix auf Craft.Validate (Cluster-Juwele sind
//   Unique, PoV lehnt sie sonst ab; Sperren wie PoV: unidentifiziert, ItemLock, dazu die eigenen Schluessel von Divine Orb
//   und Mirror Well, deren Validate-Postfixe zusaetzlich laufen), Postfix auf Craft.Prepare (Kosten Azurite Dust je Groesse,
//   Titel), Prefix auf Craft.Apply (wuerfelt beide Zeilen neu, mit Glyph of Memory nur eine). Tooltip: Postfix auf
//   ItemTooltip.Build haengt die kleinen Passive an.
// - Seit 2.0.0 (Entscheidung des Nutzers, 04.12.2026): In PoV 7 sind die alten aeusseren Sockel c3_0_5 ... c3_5_5
//   Attribut-Wege. Das Plugin setzt je alte Stelle einen eigenen Knoten "Cluster Jewel Socket" (Id sfc-<Basis>) auf
//   den Strahl von der Mitte durch die Basis, knapp ausserhalb des PoV-Baums, verbunden mit der Basis (Config
//   [Tree] Anchor nodes). Hinskillen kostet 1 Punkt; er nimmt nur Cluster-Juwele, und Cluster-Juwele passen nur dort
//   (Prefix auf PassiveTree.UI.TreeWindow.PlaceIntoSocket).
// - Je Cluster-Juwel in einem Cluster-Sockel setzt das Plugin dahinter einen Ring echter PoV-Knoten (Tree.AddNode/
//   Link/Curve) ein, verbunden mit dem Cluster-Sockel. Large: 7 Passive, 3 Notables, 2 Juwelsockel; Medium:
//   3 + 2 + 1; Small: 2 + 1 (Kreis aus Boegen). Vormerken/Bestaetigen, Refund, Suche, Symbole, Speichern (pt.nodes),
//   Punkte und die inneren Sockel (normale und Unique-Juwele, keine Cluster-Juwele) macht PoV selbst.
// - Einsetzen der Knoten: Prefix auf Progress.Load (vor NodeUpdatePolicy.Restore, sonst erstattet PoV sie) und
//   Abgleich jede Sekunde/nach Jewels.SetGem (nicht, solange PoV das Baumfenster aufbaut). Ids "sfc-<Basis>" (Sockel)
//   und "sfc-<Basis>-<Art>-<n>" (Ring, wie 1.2.x).
// - Seit 1.2.1 zeichnet das Plugin nur die betroffenen Knoten im Baumfenster nach (TreeWindow.RebuildNodes, wie PoV
//   bei aufgedeckten Knoten) und laesst die Reichweite neu messen. 1.2.0 baute das ganze Fenster neu (Demolish + Open);
//   das kam im Spieltest vom 03.12.2026 nie zum Zug, die Cluster-Knoten blieben unsichtbar ("macht nichts").
//   Faellt der Eingriff aus, erstattet PoV die Punkte und gibt Juwele aus inneren Sockeln zurueck (ReturnLoose).
// - Alte Spielstaende (Tab-Version): einmalig Cluster-Punkte erstattet (pov.tree.senfdeckel.cluster geloescht) und
//   Juwele aus senfdeckel.cluster.in.* ins Inventar zurueck, mit Hinweis. Juwele in den aeusseren Sockeln bleiben.
// - Symbole (seit 1.1.0, ab 1.1.1 gerendert): 18 eigene PNGs (Tools\PoVIconForge\Make-Icons.ps1), eingebettet als
//   SFClusterJewels.icon.<code>.png und beim Spieler unter Jewels.icons["sfcj-<code>"] abgelegt; PoV nimmt sie fuer
//   Inventar und Sockel. Fehlt eins, faerbt das Plugin wie in 1.0.0 ein PoV-Symbol ein. Der Server hat keine Grafik.
// - Austausch von Jewels.All (seit 1.1.2 abgesichert): Mono backt die Adresse eines static-readonly-Arrays als
//   Konstante in Code ein, der vor dem Austausch kompiliert wurde (v. a. Harmony-DMDs frueher geladener Plugins).
//   Das Plugin haelt deshalb altes und neues Array fest (sonst gibt der GC das alte frei und dieser Code liest Muell,
//   vgl. ArrayTypeMismatchException in GemCutWindow.Fill, 03.12.2026) und laesst alle Leser von Jewels.All mit einem
//   Identitaets-Transpiler neu bauen: schon gepatchte in jeder Assembly, ungepatchte in PoV (ohne .cctor, SelfTest).
// Path of Valheiman wird nur per Reflection angesprochen: fehlt etwas nach einem Update, schaltet sich nur der
// betroffene Teil ab und schreibt eine Warnung ins Log. Gebaut mit csc (C# 5): Build-PoVClusterJewels.ps1
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace Senfdeckel.PoVClusterJewels
{
    sealed class Row
    {
        public readonly string Stat;
        public readonly float Value;
        public readonly string Form;
        public readonly string[] Chips;
        public object Api;

        public Row(string stat, float value, string form, string[] chips)
        {
            Stat = stat;
            Value = value;
            Form = form;
            Chips = chips;
        }
    }

    sealed class Notable
    {
        public readonly string Name;
        public readonly Row[] Rows;

        public Notable(string name, Row[] rows)
        {
            Name = name;
            Rows = rows;
        }
    }

    // Kleines Passiv aus dem Themen-Pool (seit 2.1.0): Id bleibt fest (steht im Wurf), Name/Symbol wie ein PoV-Knoten.
    sealed class Passive
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Icon;
        public readonly Row Row;

        public Passive(string id, string name, string icon, Row row)
        {
            Id = id;
            Name = name;
            Icon = icon;
            Row = row;
        }
    }

    sealed class Theme
    {
        public string Code;
        public string Title;
        public Color Tint;
        // Pool der kleinen Passive; 0 und 1 sind der Grundwurf (Inhalt von 2.0)
        public Passive[] Pool;
        public Notable[][] Notables;
        public string IconN;
    }

    // Im Sockel gewuenschter Cluster: Art und Wurf der kleinen Passive
    sealed class Want
    {
        public SocketPos Socket;
        public KindDef Kind;
        public Passive[] Picks;
    }

    sealed class KindDef
    {
        public int Size;
        public Theme Theme;
        public string PrefabId;
        public string Code;
        public string ItemName;
        public object Kind;
        public Sprite Icon;
    }

    // Cluster-Sockel (eigener Knoten) hinter einer PoV-Basis (alte Sockelstelle c3_x_5)
    sealed class SocketPos
    {
        public string Id;
        public string Base;
        public float Angle;
        public Vector2 Pos;
        public Vector2 BasePos;
        public object Branch;
    }

    sealed class NodeSpec
    {
        public string Id;
        public string Socket;
        public string Name;
        public int Size;
        public Vector2 Pos;
        public readonly List<string> Links = new List<string>();
        public Row[] Rows;
        public string Icon;
        public string CurveTo;
        public Vector2 Curve;
        public object Branch;
    }

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(PovGuid, BepInDependency.DependencyFlags.HardDependency)]
    public class PoVClusterJewelsPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "senfdeckel.povclusterjewels";
        public const string PluginName = "PoV Cluster Jewels";
        public const string PluginVersion = "2.2.0";
        const string PovGuid = "treextr.pathofvalheiman";

        // Tab-Version (bis 1.1.2): nur noch fuer die einmalige Umstellung alter Spielstaende
        const string TakenKey = "pov.tree.senfdeckel.cluster";
        const string InnerPrefix = "senfdeckel.cluster.in.";
        const string SocketPrefix = "pt.jewel.";
        const string IdPrefix = "sfc-";
        const int NodeSmall = 1;
        const int NodeNotable = 2;
        const int SocketSize = 7;

        const int Small = 0;
        const int Medium = 1;
        const int Large = 2;

        // Themen von 2.0 (Fire bis Bulwark); dahinter seit 2.2.0 sechs weitere
        const int FirstThemes = 6;
        static readonly string[] SizeNames = { "Small", "Medium", "Large" };
        static readonly string[] SizeLetters = { "S", "M", "L" };
        // Ring ab Knoten 0 (zeigt zum Sockel): S = kleines Passiv, N = Notable, K = Juwelsockel
        static readonly string[] Templates = { "SNS", "SSNKNS", "SSNSSKNKSSNS" };
        static readonly float[] RingRadius = { 110f, 175f, 255f };
        static readonly string[] IconBase = { "root-seed", "sun-splinter", "runic-saturation" };
        // Cluster-Sockel: Abstand zum aeussersten PoV-Knoten (PoV 7.0.2: Baum bis r = 4503, Sockel also bei 4553);
        // Ring-Knoten 0 so weit hinter dem Cluster-Sockel.
        const float AnchorGap = 50f;
        const float RingAfterAnchor = 140f;
        // Unter diesem Abstand eines PoV-Knotens zu Linie, Sockel oder Ring warnt die Lagepruefung.
        const float TooClose = 40f;
        const string AnchorName = "Cluster Jewel Socket";
        const string DefaultAnchors = "c3_0_5,c3_1_5,c3_2_5,c3_3_5,c3_4_5,c3_5_5";
        internal const string MsgAnchorOnly = "Only cluster jewels fit a Cluster Jewel Socket.";
        internal const string MsgClusterOnly = "Cluster jewels only fit the Cluster Jewel Sockets at the edge of the passive tree.";

        // Wurf der kleinen Passive (seit 2.1.0): "1:<Id>,<Id>"; Schluessel mit "senfdeckel."-Praefix, den Divine Orb beim
        // Spiegeln mitnimmt.
        internal const string RollKey = "senfdeckel.cluster.roll";
        const string RollFormat = "1";
        // PoV Craft.Prepare beginnt jede Aktion mit 30 Azurite Dust; Glyphen legen ihren Preis darauf.
        const int PovBaseDust = 30;
        internal const string MsgOnlyMemory = "Only the Glyph of Memory works on cluster jewels";
        internal const string MsgNoGlyphs = "Alloys and glyphs do not work on cluster jewels";
        internal const string MsgCorrupted = "Corrupted items cannot be modified";
        internal const string MsgMirrored = "Mirrored items cannot be modified";
        internal const string MsgPending = "Choose a reflection at the Mirror Well first";
        internal const string MsgUnidentified = "This item must be identified before it can be used";
        internal const string MsgFailed = "The action failed; nothing was spent";
        const string MsgDuplicate = "Each alloy and glyph can be used once per action";
        const string MsgSlots = "Not enough open slots on this anvil";
        const string SmallHex = "#C9A0FF";

        static ManualLogSource log;

        static ConfigEntry<string> cfgAnchors;
        static readonly ConfigEntry<float>[] cfgWeight = new ConfigEntry<float>[3];
        static readonly ConfigEntry<int>[] cfgMinLevel = new ConfigEntry<int>[3];
        static ConfigEntry<bool> cfgReroll;
        static readonly ConfigEntry<int>[] cfgCost = new ConfigEntry<int>[3];
        static ConfigEntry<bool> cfgMemory;
        static ConfigEntry<bool> cfgRollDrops;
        static readonly System.Random dropRng = new System.Random();
        // Prefab-Name eines Items (Tests setzen hier einen Ersatz, weil GameObject ohne Unity nicht geht)
        internal static Func<ItemDrop.ItemData, string> prefabNameOf = DefaultPrefabName;

        static readonly List<Theme> themes = new List<Theme>();
        static readonly List<KindDef> kinds = new List<KindDef>();
        static readonly Dictionary<string, KindDef> kindByPrefab = new Dictionary<string, KindDef>();

        // Path of Valheiman (Reflection)
        static Type tJewels, tKind, tGem, tProgress, tTree, tNode, tWindow;
        static FieldInfo fAll, fIcons, fKindId, fKindLimit, fKindWeight, fKindMinLevel, fGemKind;
        static FieldInfo fTreeNodes, fNodeId, fNodeSize, fNodePos, fNodeName, fWindowInstance, fWindowCarried;
        static PropertyInfo pGemRaw, pGemUnidentified, pCurrent;
        static MethodInfo mIcon, mTinted, mGive, mGemParse, mGemOf, mIsAllocated, mBagCursor;
        // Passivbaum (PoV-Interna) und Wertzeilen (PoV-API)
        static Type tRow, tAttributes, tMod, tModList, tNodeSize;
        static MethodInfo mParseRow, mAddNode, mLink, mCurve, mRemoveNode, mReapply, mBuild, mFillTopics;
        static MethodInfo mAfterChange, mLoad, mWindowRebuild, mConcealed;
        static FieldInfo fBaseMods, fNodeIcon, fNodeBranch, fNodeCategory, fNodeTags, fTreePower, fAllocated, fChoices;
        static FieldInfo fWindowBuilt, fWindowViews, fWindowCraftMode, fWindowReach, fNodeLinks;
        static MethodInfo mRebuildNodes;
        static PropertyInfo pOwner, pLifted, pBuilding;
        // Runic Anvil, Tooltip, Drops (seit 2.1.0)
        static Type tCraft, tPlan, tOutcome, tTipAffix;
        static FieldInfo fPlanItem, fPlanMods, fPlanMain, fPlanAlloys, fPlanThreeKnots, fPlanNorns, fPlanDepths, fPlanMemory;
        static FieldInfo fPlanEcho, fPlanDelay, fPlanDust, fPlanTitle, fPlanRisk;
        static FieldInfo fOutDone, fOutWhy, fOutKept, fOutSuccess, fOutLine;
        static FieldInfo fModelAffixes, fTipName, fTipEffect, fTipKind, fTipTint, fTipAccent, fTipWarn;
        static MethodInfo mLockIs, mLockWhy, mUnidentified, mDescribeMod;

        static bool kindsReady;
        static bool treeReady;

        // Cluster-Sockel (eigene Knoten sfc-<Basis>) und ihre Ids
        static List<SocketPos> anchors = new List<SocketPos>();
        static readonly HashSet<string> anchorSet = new HashSet<string>();
        static int anchorsFromCount = -1;
        static string anchorsFromConfig;
        static string anchorSig;
        static Vector2 treeRoot;
        static float treeReach;
        // Eingesetzte Knoten (Id -> Bauplan) und ihr Stand ("Reichweite|Sockel=Art;...")
        static readonly Dictionary<string, NodeSpec> injected = new Dictionary<string, NodeSpec>();
        static string injectedSig;
        static bool dirty;
        static bool rebuildPending;
        static float rebuildAt;
        // Knoten-Ids, deren Ansicht im Baumfenster neu gebaut werden muss (TreeWindow.RebuildNodes, seit 1.2.1)
        static readonly HashSet<string> pendingViews = new HashSet<string>();
        static float buildWaitSince = -1f;
        static float nextPoll;
        static float spawnedAt;
        static bool migrated;
        static Player lastPlayer;
        static readonly HashSet<string> warned = new HashSet<string>();
        // Altes und neues Jewels.All: frueher kompilierter Code kann die Adresse des alten Arrays eingebacken haben.
        static readonly List<object> keepAlive = new List<object>();
        static readonly Dictionary<Module, Dictionary<int, bool>> allTokens = new Dictionary<Module, Dictionary<int, bool>>();

        void Awake()
        {
            log = Logger;
            BindConfig();
            BuildContent();

            Harmony harmony = new Harmony(PluginGuid);
            if (ResolveJewels())
            {
                try
                {
                    RegisterKinds();
                    kindsReady = true;
                }
                catch (Exception e)
                {
                    log.LogError("Cluster-Juwele konnten nicht angemeldet werden: " + Inner(e));
                }
                if (kindsReady) RebuildAllReaders(harmony);
            }
            System.Version pov = PoVVersion();
            bool povOk = pov == null || SupportsPoV(pov);
            if (!povOk)
                log.LogWarning("Path of Valheiman " + pov + " ist aelter als 7.0: Die Linie 2.x setzt keine Cluster-Sockel " +
                               "(dafuer gibt es PoV Cluster Jewels 1.2.x). Die Cluster-Juwele bleiben als Gegenstaende erhalten.");
            if (kindsReady && povOk && ResolveTree())
            {
                ValidateRows();
                treeReady = Patch(harmony, mLoad, "LoadPrefix", null, "Cluster-Knoten vor dem Laden einsetzen");
                if (!treeReady)
                    log.LogWarning("Ohne den Eingriff in Progress.Load bleiben die Cluster im Passivbaum aus (PoV wuerde " +
                                   "sonst beim Laden alle Cluster-Punkte erstatten). Die Juwele bleiben erhalten.");
            }

            if (kindsReady)
            {
                Patch(harmony, AccessTools.Method(tWindow, "PlaceIntoSocket"), "PlacePrefix", null,
                      "Cluster-Juwele nur in Cluster-Sockel");
                Patch(harmony, AccessTools.Method(tJewels, "SetGem"), null, "SetGemPostfix", "Sockelwechsel");
                Patch(harmony, AccessTools.Method(typeof(Terminal), "InitTerminal"), null, "TerminalPostfix",
                      "Befehl cluster_give");
                PatchRolls(harmony);
            }
            if (treeReady)
            {
                try
                {
                    RefreshAnchors();
                }
                catch (Exception e)
                {
                    WarnOnce("anchors", "Cluster-Sockel nicht bestimmbar: " + Inner(e));
                }
            }

            log.LogInfo(string.Format("{0} {1}: {2} Cluster-Juwelarten {3}, Cluster im Passivbaum {4}.", PluginName,
                PluginVersion, kinds.Count, kindsReady ? "angemeldet" : "NICHT angemeldet", treeReady ? "aktiv" : "AUS"));
        }

        // Version von Path of Valheiman laut BepInEx (null, wenn unbekannt: dann wird nichts gesperrt).
        static System.Version PoVVersion()
        {
            try
            {
                BepInEx.PluginInfo info;
                if (BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue(PovGuid, out info) && info != null && info.Metadata != null)
                    return info.Metadata.Version;
            }
            catch
            {
            }
            return null;
        }

        internal static bool SupportsPoV(System.Version v)
        {
            return v != null && v.Major >= 7;
        }

        // ------------------------------------------------------------------ Config

        void BindConfig()
        {
            cfgAnchors = Config.Bind("Tree", "Anchor nodes", DefaultAnchors,
                "PoV-Knoten (durch Komma getrennt), hinter denen je ein Cluster-Sockel steht: auf dem Strahl von der Baummitte " +
                "durch den Knoten, knapp ausserhalb des PoV-Baums, mit ihm verbunden. Standard: die alten aeusseren Sockel " +
                "von PoV 6 (c3_0_5 bis c3_5_5, in PoV 7 Attribut-Wege). Ein fehlender Knoten wird mit Warnung uebersprungen. " +
                "Achtung: Wer hier etwas aendert, verschiebt Cluster-Sockel; Juwele aus weggefallenen Sockeln kommen zurueck " +
                "ins Inventar. Bei allen Spielern gleich lassen.");
            float[] weights = { 3f, 2f, 1f };
            int[] levels = { 20, 45, 70 };
            for (int s = 0; s < 3; s++)
            {
                cfgWeight[s] = Config.Bind("Drops", SizeNames[s] + " weight", weights[s],
                    "Gewicht je " + SizeNames[s] + "-Cluster-Juwel (je Thema, 12 Themen) im Unique-Pool von Path of Valheiman. " +
                    "Zum Vergleich: PoVs Radius-Unique-Juwele haben je 10. 0 = faellt nicht.");
                cfgMinLevel[s] = Config.Bind("Drops", SizeNames[s] + " minimum level", levels[s],
                    "Mindeststufe der Quelle (Gegner/Truhe laut PoV), ab der " + SizeNames[s] +
                    "-Cluster-Juwele fallen koennen. PoVs Radius-Unique-Juwele: 97.");
                cfgWeight[s].SettingChanged += delegate { ApplyAllDrops(); };
                cfgMinLevel[s].SettingChanged += delegate { ApplyAllDrops(); };
            }
            cfgRollDrops = Config.Bind("Drops", "Rolled small passives", true,
                "Neu gefallene Cluster-Juwele (und cluster_give) bekommen gleich einen zufaelligen Wurf der kleinen Passive. " +
                "Aus: Sie kommen mit dem Grundwurf (wie 2.0) und werden erst am Runic Anvil gewuerfelt.");
            cfgReroll = Config.Bind("Anvil", "Reroll small passives", true,
                "Cluster-Juwele am Runic Anvil (Knopf Forge): beide kleinen Passive werden neu gewuerfelt, die Notables bleiben. " +
                "Aus: Der Amboss lehnt Cluster-Juwele ab wie bis 2.0.");
            int[] costs = { 10, 20, 30 };
            for (int s = 0; s < 3; s++)
                cfgCost[s] = Config.Bind("Anvil", SizeNames[s] + " cost", costs[s],
                    "Azurite Dust je Neuwurf eines " + SizeNames[s] + "-Cluster-Juwels (aus dem Vorrat des Ambosses, wie " +
                    "Schmieden; PoV nimmt dafuer 30). Kein Potential.");
            cfgMemory = Config.Bind("Anvil", "Glyph of Memory", true,
                "Mit der Glyph of Memory im Amboss bleibt eines der beiden kleinen Passive, nur das andere wird neu gewuerfelt " +
                "(die Glyphe wird verbraucht, ihr Preis kommt dazu). Aus: Glyphen und Legierungen werden bei Cluster-Juwelen " +
                "abgelehnt. Andere Glyphen und Legierungen wirken nie auf Cluster-Juwele.");
        }

        // ------------------------------------------------------------------ Inhalt

        static Row R(string stat, float value, string form, params string[] chips)
        {
            return new Row(stat, value, form, chips);
        }

        static Notable N(string name, params Row[] rows)
        {
            return new Notable(name, rows);
        }

        static Passive P(string id, string name, string icon, Row row)
        {
            return new Passive(id, name, icon, row);
        }

        static void AddTheme(string code, string title, Color tint, string iconN, Passive[] pool,
                             Notable[] small, Notable[] medium, Notable[] large)
        {
            Theme t = new Theme();
            t.Code = code;
            t.Title = title;
            t.Tint = tint;
            t.IconN = iconN;
            t.Pool = pool;
            t.Notables = new Notable[][] { small, medium, large };
            themes.Add(t);
        }

        // Werte aus echten PoV-Knoten uebernommen (Baum-JSON in der PoV-DLL), Namen neu. Notables seit 2.0 unveraendert.
        // Pools der kleinen Passive (2.1.0): Eintrag 0 und 1 = Grundwurf (die festen Zeilen von 2.0), die uebrigen aus den
        // haeufigsten kleinen Knoten der passenden Kategorien im 7.0.2-Baum (nur Zeilen mit einem Subjekt). Symbole: PoVs
        // eigene Schluessel aus dem Baum-JSON (v2:...).
        static void BuildContent()
        {
            AddTheme("Fi", "Fire", new Color(1f, 0.45f, 0.2f), "v2:ground-burning",
                new[] { P("dmg", "Fire Damage", "v2:fire", R("DamagePct", 0.06f, null, "Fire")),
                        P("pen", "Fire Penetration", "v2:fire", R("PenetrationPct", 0.04f, "flat", "Fire")),
                        P("burn", "Burning Damage", "v2:fire", R("AilmentDamagePct", 0.08f, null, "Burning")),
                        P("dot", "Fire Damage over Time", "v2:fire", R("DamageOverTimeMultiplier", 0.02f, "flat", "Fire")),
                        P("build", "Burning Buildup", "v2:fire", R("AilmentBuildPct", 0.16f, null, "Burning")),
                        P("vs", "Damage against Burning", "v2:fire", R("DamagePct", 0.08f, "increased", "VsBurning")),
                        P("fast", "Faster Burning", "v2:fire", R("DamageOverTimeSpeedPct", 0.04f, null, "Burning")) },
                new[] { N("Smoulder", R("AilmentDamagePct", 0.2f, null, "Burning")) },
                new[] { N("Ember Vein", R("DamagePct", 0.15f, null, "Fire")),
                        N("Ashen Lingering", R("DamageOverTimeSpeedPct", 0.1f, null, "Burning"),
                                             R("DamageOverTimeMultiplier", 0.05f, "flat", "Fire")) },
                new[] { N("Cinder Crown", R("DamagePct", 0.15f, "increased", "Fire"),
                                          R("AilmentBuildPct", 0.4f, "increased", "Burning")),
                        N("Surtling Edge", R("PenetrationPct", 0.12f, "flat", "Fire")),
                        N("Pyre Hunger", R("DamageOverTimeSpeedPct", 0.1f, null, "Burning"),
                                         R("AilmentDamagePct", 0.2f, null, "Burning")) });
            AddTheme("Fr", "Frost", new Color(0.45f, 0.8f, 1f), "v2:ice-crystals",
                new[] { P("dmg", "Frost Damage", "v2:cold", R("DamagePct", 0.06f, null, "Frost")),
                        P("pen", "Frost Penetration", "v2:cold", R("PenetrationPct", 0.04f, "flat", "Frost")),
                        P("dot", "Frost Damage over Time", "v2:cold", R("DamageOverTimeMultiplier", 0.02f, "flat", "Frost")),
                        P("build", "Chill Buildup", "v2:cold", R("AilmentBuildPct", 0.16f, null, "Chill")),
                        P("vs", "Damage against Frozen", "v2:cold", R("DamagePct", 0.08f, "increased", "VsFrozen")),
                        P("dur", "Chill Duration", "v2:cold", R("AilmentDurationPct", 0.04f, null, "Chill")) },
                new[] { N("Numbing Cold", R("DamagePct", 0.1f, null, "Frost"), R("AilmentDurationPct", 0.1f, null, "Chill")) },
                new[] { N("Glacial Core", R("DamagePct", 0.15f, null, "Frost")),
                        N("Endless Winter", R("DamageOverTimeMultiplier", 0.05f, "flat", "Frost")) },
                new[] { N("Hoarfrost Edge", R("PenetrationPct", 0.12f, "flat", "Frost")),
                        N("Frozen Fracture", R("DamagePct", 0.2f, "increased", "VsFrozen"),
                                             R("GainAsExtra", 0.15f, "increased", "Frost")),
                        N("Winter's Grip", R("AilmentDurationPct", 0.1f, null, "Chill"),
                                           R("AilmentDamagePct", 0.2f, "increased", "Chill")) });
            AddTheme("Li", "Lightning", new Color(1f, 0.9f, 0.3f), "v2:ground-shocked",
                new[] { P("dmg", "Lightning Damage", "v2:shock", R("DamagePct", 0.06f, null, "Lightning")),
                        P("pen", "Lightning Penetration", "v2:shock", R("PenetrationPct", 0.04f, "flat", "Lightning")),
                        P("dot", "Lightning Damage over Time", "v2:shock", R("DamageOverTimeMultiplier", 0.02f, "flat", "Lightning")),
                        P("build", "Shock Buildup", "v2:shock", R("AilmentBuildPct", 0.16f, null, "Shock")),
                        P("eff", "Shock Effect", "v2:shock", R("AilmentEffectPct", 0.1f, "increased", "Shock")),
                        P("dur", "Shock Duration", "v2:shock", R("AilmentDurationPct", 0.04f, "increased", "Shock")) },
                new[] { N("Spark Echo", R("DamagePct", 0.1f, null, "Lightning"), R("AilmentDurationPct", 0.1f, null, "Shock")) },
                new[] { N("Charged Air", R("AilmentEffectPct", 0.25f, "increased", "Shock")),
                        N("Rolling Thunder", R("DamagePct", 0.15f, null, "Lightning")) },
                new[] { N("Thunder Crown", R("DamagePct", 0.15f, null, "Lightning"), R("AilmentBuildPct", 0.4f, null, "Shock")),
                        N("Storm Lance", R("PenetrationPct", 0.12f, "flat", "Lightning")),
                        N("Static Bite", R("AilmentBuildPct", 0.4f, null, "Shock"),
                                         R("AilmentEffectPct", 0.25f, "increased", "Shock")) });
            AddTheme("St", "Steel", new Color(0.78f, 0.8f, 0.85f), "v2:weapon-swords",
                new[] { P("dmg", "Melee Damage", "v2:melee", R("DamagePct", 0.06f, null, "Melee")),
                        P("spd", "Melee Attack Speed", "v2:melee", R("AttackSpeedPct", 0.02f, null, "Melee")),
                        P("crit", "Melee Critical Chance", "v2:melee", R("CritChance", 0.1f, "increased", "Melee")),
                        P("critdmg", "Melee Critical Damage", "v2:crit", R("CritDamagePct", 0.06f, "flat", "Melee")),
                        P("stag", "Stagger Buildup", "v2:stagger", R("AilmentBuildPct", 0.16f, null, "Staggering")),
                        P("one", "One-Handed Attack Speed", "v2:onehanded", R("AttackSpeedPct", 0.02f, null, "OneHanded")) },
                new[] { N("Whetstone", R("DamagePct", 0.15f, null, "Melee")) },
                new[] { N("Battle Rhythm", R("AttackSpeedPct", 0.05f, "increased", "Melee")),
                        N("Keen Edge", R("CritChance", 0.3f, "increased", "Melee")) },
                new[] { N("Iron Tempest", R("DamagePct", 0.15f, null, "Melee"), R("AttackSpeedPct", 0.05f, "increased", "Melee")),
                        N("Bonesplitter", R("CritChance", 0.3f, "increased", "Melee"), R("CritDamagePct", 0.2f, "flat", "Melee")),
                        N("Heavy Hand", R("DamagePct", 0.15f, "increased", "Blunt"),
                                        R("AilmentBuildPct", 0.4f, "increased", "Staggering")) });
            AddTheme("Fl", "Fletching", new Color(0.45f, 0.85f, 0.4f), "v2:bow",
                new[] { P("dmg", "Projectile Damage", "v2:projectiles", R("DamagePct", 0.06f, null, "Projectile")),
                        P("crit", "Ranged Critical Chance", "v2:crit", R("CritChance", 0.12f, "increased", "Ranged")),
                        P("speed", "Projectile Speed", "v2:projectiles", R("ProjectileSpeedPct", 0.04f, null)),
                        P("extra", "Additional Projectile Chance", "v2:additional-projectiles",
                          R("AdditionalProjectileChance", 0.08f, "flat")),
                        P("ranged", "Ranged Damage", "v2:projectiles", R("DamagePct", 0.06f, null, "Ranged")),
                        P("draw", "Draw Speed", "v2:bow", R("DrawSpeedPct", 0.04f, null, "Bows")),
                        P("chain", "Chain Chance", "v2:chain", R("ProjectileChainChance", 0.08f, "flat")) },
                new[] { N("Feathered Shaft", R("DamagePct", 0.15f, null, "Projectile")) },
                new[] { N("Long Draw", R("DamagePct", 0.15f, null, "Ranged")),
                        N("Steady Aim", R("CritChance", 0.3f, "increased", "Ranged")) },
                new[] { N("Raven's Volley", R("DamagePct", 0.15f, null, "Projectile"),
                                            R("ProjectileSpeedPct", 0.1f, "increased", "Bows")),
                        N("Hawk's Gaze", R("CritChance", 0.3f, "increased", "Bows"), R("CritDamagePct", 0.2f, "flat", "Bows")),
                        N("Split Nock", R("AdditionalProjectileChance", 0.2f, "flat", "Bows")) });
            AddTheme("Bu", "Bulwark", new Color(0.85f, 0.6f, 0.35f), "v2:composite-health-armour",
                new[] { P("arm", "Armour", "v2:armour", R("ArmorPct", 0.06f, null)),
                        P("life", "Life", "v2:health", R("MaxHealthFlat", 8f, null)),
                        P("regen", "Life Regeneration", "v2:health", R("HealthRegenPct", 0.08f, null)),
                        P("maxlife", "Maximum Life", "v2:health", R("MaxHealthPct", 0.05f, null)),
                        P("shield", "Rune Shield", "v2:rune-shield", R("ShieldFlat", 6f, null)),
                        P("block", "Block Power", "v2:block", R("BlockPowerPct", 0.06f, null)) },
                new[] { N("Forged Skin", R("ArmorPct", 0.15f, null)) },
                new[] { N("Thick Hide", R("MaxHealthFlat", 0.075f, "increased")),
                        N("Mountain Stance", R("StaggerResistPct", 0.1f, null), R("BlockPowerPct", 0.1f, null)) },
                new[] { N("Unbending Oak", R("ArmorPct", 0.15f, null), R("StaggerResistPct", 0.1f, null)),
                        N("Iron Blood", R("HealthRegenPct", 0.15f, null), R("ArmorFlat", 5f, null)),
                        N("Runic Mantle", R("ShieldFlat", 20f, null), R("ShieldRegenPct", 0.125f, null)) });

            // Seit 2.2.0 (Wahl des Nutzers 04.12.2026): sechs weitere Themen. Werte aus den haeufigsten Einzelzeilen und aus
            // Notables der passenden 7.0.2-Kategorien (ohne Bedingungen wie "nach Ausweichen" oder "je Wut"), Namen neu.
            AddTheme("Ve", "Venom", new Color(0.85f, 1f, 0.35f), "v2:poison",
                new[] { P("pdot", "Poison Damage over Time", "v2:poison", R("DamageOverTimeMultiplier", 0.02f, "flat", "Poison")),
                        P("bbuild", "Bleed Buildup", "v2:bleed", R("AilmentBuildPct", 0.04f, "flat", "Bleeding")),
                        P("pdmg", "Poison Damage", "v2:poison", R("DamagePct", 0.06f, null, "Poison")),
                        P("vspois", "Damage against Poisoned", "v2:poison", R("DamagePct", 0.08f, "increased", "VsPoisoned")),
                        P("bdmg", "Bleeding Damage", "v2:bleed", R("AilmentDamagePct", 0.08f, null, "Bleeding")),
                        P("physdot", "Physical Damage over Time", "v2:bleed", R("DamageOverTimeMultiplier", 0.02f, "flat", "Physical")),
                        P("pbuild", "Poison Buildup", "v2:poison", R("AilmentBuildPct", 0.1f, "flat", "Poisoning")) },
                new[] { N("Festering Bite", R("AilmentBuildPct", 0.25f, "flat", "Poisoning"),
                                            R("AilmentDamagePct", 0.2f, "increased", "Poisoning")) },
                new[] { N("Adder's Kiss", R("DamageOverTimeMultiplier", 0.05f, "flat", "Poison")),
                        N("Opened Vein", R("DamageOverTimeMultiplier", 0.05f, "flat", "Physical"),
                                         R("AilmentDamagePct", 0.2f, "increased", "Bleeding")) },
                new[] { N("Nidhogg's Venom", R("DamagePct", 0.15f, null, "Poison"), R("AilmentBuildPct", 0.25f, "flat", "Poisoning"),
                                             R("AilmentDamagePct", 0.2f, null, "Poisoning")),
                        N("Red Harvest", R("CritChance", 0.3f, "increased", "VsBleeding"),
                                         R("DamagePct", 0.2f, "increased", "VsBleeding")),
                        N("Bog Rot", R("PenetrationPct", 0.12f, "flat", "Poison")) });
            AddTheme("So", "Sorcery", new Color(0.8f, 0.65f, 1f), "v2:spell",
                new[] { P("dmg", "Spell Damage", "v2:spell", R("DamagePct", 0.06f, null, "Spell")),
                        P("regen", "Eitr Regeneration", "v2:eitr", R("EitrRegenPct", 0.06f, null)),
                        P("area", "Spell Area", "v2:spell", R("AreaPct", 0.04f, null, "Spell")),
                        P("cast", "Cast Speed", "v2:spell", R("CastSpeedPct", 0.02f, null, "Spell")),
                        P("eitr", "Maximum Eitr", "v2:eitr", R("MaxEitrFlat", 4f, null)),
                        P("spirit", "Spirit Damage", "v2:spirit", R("DamagePct", 0.06f, null, "Spirit")),
                        P("elem", "Elemental Magic Damage", "v2:spell", R("DamagePct", 0.08f, "increased", "ElementalMagic")) },
                new[] { N("Galdr Whisper", R("DamagePct", 0.15f, null, "Spell"), R("MaxEitrPct", 0.1f, null)) },
                new[] { N("Well of Vision", R("EitrRegenPct", 0.15f, null)),
                        N("Wide Sigil", R("AreaPct", 0.1f, "increased", "Spell"), R("CastSpeedPct", 0.05f, "increased", "Spell")) },
                new[] { N("Allfather's Sign", R("CritChance", 0.3f, "increased", "ElementalMagic"),
                                              R("CritDamagePct", 0.2f, "flat", "ElementalMagic")),
                        N("Spirit Tide", R("DamagePct", 0.15f, "increased", "Spirit"), R("GainAsExtra", 0.05f, "increased", "Spirit")),
                        N("Deep Well", R("EitrCostPct", -0.1f, "increased"), R("MaxEitrPct", 0.1f, "increased")) });
            AddTheme("Wa", "Warband", new Color(1f, 0.55f, 0.75f), "v2:minions",
                new[] { P("mdmg", "Minion Damage", "v2:minions", R("DamagePct", 0.08f, "increased", "Minion")),
                        P("mlife", "Minion Life", "v2:minions", R("MaxHealthPct", 0.05f, "increased", "Minion")),
                        P("res", "Minion Reservation Efficiency", "v2:minions", R("ReservationEfficiencyPct", 0.04f, "increased", "Minion")),
                        P("mres", "Minion Resistances", "v2:minions", R("ResistancePct", 0.03f, "flat", "Minion")),
                        P("mspd", "Minion Attack Speed", "v2:minions", R("AttackSpeedPct", 0.02f, "increased", "Minion")),
                        P("cdmg", "Companion Damage", "v2:companions", R("DamagePct", 0.08f, "increased", "Companion")),
                        P("clife", "Companion Life", "v2:companions", R("MaxHealthPct", 0.05f, "increased", "Companion")) },
                new[] { N("Sworn Thrall", R("DamagePct", 0.2f, null, "Minion"), R("MaxHealthPct", 0.125f, null, "Minion")) },
                new[] { N("Light Yoke", R("ReservationEfficiencyPct", 0.12f, "increased", "Minion")),
                        N("Shieldmate", R("DamagePct", 0.2f, "increased", "Companion")) },
                new[] { N("Hird Muster", R("DamagePct", 0.2f, "increased", "Minion"), R("AttackSpeedPct", 0.05f, "increased", "Minion")),
                        N("Bone Oath", R("MaxHealthPct", 0.125f, "increased", "Minion"),
                                       R("DamageTakenPct", -0.0375f, "increased", "Minion")),
                        N("Pack Leader", R("DamagePct", 0.2f, "increased", "Companion"),
                                         R("MaxHealthPct", 0.125f, "increased", "Companion")) });
            AddTheme("Ru", "Runeward", new Color(0.5f, 1f, 0.95f), "v2:rune-shield",
                new[] { P("flat", "Rune Shield", "v2:rune-shield", R("ShieldFlat", 6f, null)),
                        P("regen", "Rune Shield Regeneration", "v2:rune-shield", R("ShieldRegenPct", 0.05f, null)),
                        P("pct", "Increased Rune Shield", "v2:rune-shield", R("ShieldPct", 0.05f, null)),
                        P("delay", "Faster Rune Shield Recovery", "v2:rune-shield", R("ShieldDelayPct", -0.05f, null)),
                        P("eitr", "Maximum Eitr", "v2:composite-eitr-rune", R("MaxEitrFlat", 4f, null)),
                        P("eregen", "Eitr Regeneration", "v2:composite-eitr-rune", R("EitrRegenPct", 0.06f, null)) },
                new[] { N("Warding Stave", R("ShieldFlat", 15f, null), R("ShieldRegenPct", 0.125f, null)) },
                new[] { N("Quick Rune", R("ShieldRegenPct", 0.125f, null), R("ShieldDelayPct", -0.125f, null)),
                        N("Eitr Ward", R("MaxEitrPct", 0.1f, null), R("ShieldPct", 0.125f, null)) },
                new[] { N("Rune Wall", R("ShieldPct", 0.125f, "increased"), R("ShieldDelayPct", -0.125f, "increased")),
                        N("Woven Sigils", R("EitrRegenPct", 0.15f, null), R("ShieldPct", 0.125f, null)),
                        N("Deep Ward", R("MaxEitrFlat", 10f, null), R("ShieldFlat", 15f, null)) });
            AddTheme("Ff", "Fleetfoot", new Color(0.6f, 1f, 0.75f), "v2:movement",
                new[] { P("eva", "Evasion", "v2:evasion", R("EvasionRatingPct", 0.03f, null)),
                        P("stam", "Stamina Regeneration", "v2:stamina", R("StaminaRegenPct", 0.04f, "increased")),
                        P("move", "Movement Speed", "v2:movement", R("MoveSpeedPct", 0.02f, null)),
                        P("maxstam", "Maximum Stamina", "v2:stamina", R("MaxStaminaPct", 0.05f, "increased")),
                        P("dodge", "Cheaper Dodging", "v2:evasion", R("CostPct", -0.04f, "increased", "Evade")),
                        P("jump", "Cheaper Jumping", "v2:stamina", R("CostPct", -0.04f, "increased", "Jump")) },
                new[] { N("Hare's Leap", R("EvasionRatingPct", 0.075f, null), R("MoveSpeedPct", 0.05f, null)) },
                new[] { N("Long Breath", R("MaxStaminaPct", 0.125f, "increased")),
                        N("Light Step", R("CostPct", -0.1f, "increased", "Evade")) },
                new[] { N("Skadi's Stride", R("MoveSpeedPct", 0.05f, null), R("StaminaRegenPct", 0.1f, "increased")),
                        N("Shadow in the Pines", R("EvasionRatingPct", 0.075f, null), R("EvasionRatingPct", 0.075f, "increased")),
                        N("Tireless Hunter", R("MaxStaminaPct", 0.125f, "increased"), R("StaminaRegenPct", 0.1f, "increased")) });
            AddTheme("Ba", "Banners", new Color(1f, 0.82f, 0.4f), "v2:auras",
                new[] { P("area", "Aura Area", "v2:auras", R("AreaPct", 0.04f, null, "Aura")),
                        P("eff", "Aura Effect", "v2:auras", R("AuraEffectPct", 0.04f, null)),
                        P("linger", "Aura Linger", "v2:auras", R("AuraLingerSeconds", 1.2f, null)),
                        P("dmg", "Aura Damage", "v2:auras", R("DamagePct", 0.06f, "increased", "Aura")),
                        P("rage", "Rage Effect", "v2:rage", R("RageEffectPct", 0.04f, null)),
                        P("ragemax", "Maximum Rage", "v2:rage", R("RageFlat", 2f, "flat")),
                        P("rageloss", "Slower Rage Loss", "v2:rage", R("RageLossRatePct", -0.04f, "increased")) },
                new[] { N("Raised Standard", R("AreaPct", 0.1f, null, "Aura")) },
                new[] { N("War Presence", R("AuraEffectPct", 0.1f, null)),
                        N("Lingering Call", R("AuraLingerSeconds", 3f, null)) },
                new[] { N("Raven Banner", R("DamagePct", 0.15f, "increased", "Aura"), R("AuraEffectPct", 0.1f, null)),
                        N("Berserkergang", R("RageFlat", 5f, "flat"), R("RageEffectPct", 0.1f, "increased")),
                        N("Smouldering Grudge", R("RageLossRatePct", -0.1f, "increased"), R("RageLossDelaySeconds", 1.25f, "flat")) });

            // Juwelarten: erst die sechs Themen von 2.0 (Reihenfolge in Jewels.All wie bisher), dahinter die von 2.2.0
            List<Theme> first = themes.GetRange(0, FirstThemes);
            List<Theme> later = themes.GetRange(FirstThemes, themes.Count - FirstThemes);
            foreach (List<Theme> group in new[] { first, later })
            for (int s = 2; s >= 0; s--)
            {
                foreach (Theme t in group)
                {
                    KindDef k = new KindDef();
                    k.Size = s;
                    k.Theme = t;
                    k.Code = SizeLetters[s] + t.Code;
                    k.PrefabId = "SF_ClusterJewel_" + SizeNames[s] + t.Title;
                    k.ItemName = SizeNames[s] + " Cluster Jewel (" + t.Title + ")";
                    kinds.Add(k);
                    kindByPrefab[k.PrefabId] = k;
                }
            }
        }

        static string Shape(int size)
        {
            if (size == Large) return "7 passives, 3 notables and 2 jewel sockets";
            if (size == Medium) return "3 passives, 2 notables and 1 jewel socket";
            return "2 passives and 1 notable";
        }

        static string Flavor(KindDef k)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Fits only the Cluster Jewel Sockets at the edge of the passive tree. Grows a ").Append(k.Theme.Title)
              .Append(" cluster out of that socket: ").Append(Shape(k.Size)).Append(". Notables: ");
            Notable[] ns = k.Theme.Notables[k.Size];
            for (int i = 0; i < ns.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(ns[i].Name);
            }
            sb.Append(". Its small passives are two of ").Append(k.Theme.Pool.Length).Append(' ').Append(k.Theme.Title)
              .Append(" passives and can be rerolled at a Runic Anvil. Each node costs one passive point.");
            if (k.Size != Small) sb.Append(" Its jewel sockets take regular and unique jewels, not cluster jewels.");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ Reflection

        static bool ResolveJewels()
        {
            tJewels = AccessTools.TypeByName("PassiveTree.Jewels");
            tProgress = AccessTools.TypeByName("PassiveTree.Progress");
            tTree = AccessTools.TypeByName("PassiveTree.Tree");
            tNode = AccessTools.TypeByName("PassiveTree.Node");
            tWindow = AccessTools.TypeByName("PassiveTree.UI.TreeWindow");
            if (tJewels != null)
            {
                tKind = AccessTools.Inner(tJewels, "Kind");
                tGem = AccessTools.Inner(tJewels, "Gem");
                fAll = AccessTools.Field(tJewels, "All");
                fIcons = AccessTools.Field(tJewels, "icons");
                mIcon = AccessTools.Method(tJewels, "Icon", new[] { typeof(string) });
                mTinted = AccessTools.Method(tJewels, "Tinted");
                if (tGem != null) mGive = AccessTools.Method(tJewels, "Give", new[] { typeof(Player), tGem });
            }
            if (tKind != null)
            {
                fKindId = AccessTools.Field(tKind, "Id");
                fKindLimit = AccessTools.Field(tKind, "Limit");
                fKindWeight = AccessTools.Field(tKind, "GlobalWeight");
                fKindMinLevel = AccessTools.Field(tKind, "GlobalMinLevel");
            }
            if (tGem != null)
            {
                fGemKind = AccessTools.Field(tGem, "Kind");
                pGemRaw = AccessTools.Property(tGem, "Raw");
                pGemUnidentified = AccessTools.Property(tGem, "Unidentified");
                mGemParse = AccessTools.Method(tGem, "Parse", new[] { typeof(string) });
                mGemOf = AccessTools.Method(tGem, "Of", new[] { typeof(ItemDrop.ItemData) });
            }
            if (tProgress != null)
            {
                pCurrent = AccessTools.Property(tProgress, "Current");
                mIsAllocated = AccessTools.Method(tProgress, "IsAllocated", new[] { typeof(string) });
            }
            if (tTree != null) fTreeNodes = AccessTools.Field(tTree, "Nodes");
            if (tNode != null)
            {
                fNodeId = AccessTools.Field(tNode, "Id");
                fNodeSize = AccessTools.Field(tNode, "Size");
                fNodePos = AccessTools.Field(tNode, "Pos");
                fNodeName = AccessTools.Field(tNode, "Name");
            }
            if (tWindow != null)
            {
                fWindowInstance = AccessTools.Field(tWindow, "Instance");
                fWindowCarried = AccessTools.Field(tWindow, "carried");
                mBagCursor = AccessTools.Method(tWindow, "BagCursorJewel");
            }

            List<string> missing = new List<string>();
            Need(missing, tJewels, "Jewels");
            Need(missing, tKind, "Jewels.Kind");
            Need(missing, tGem, "Jewels.Gem");
            Need(missing, fAll, "Jewels.All");
            Need(missing, fKindId, "Kind.Id");
            Need(missing, fKindLimit, "Kind.Limit");
            Need(missing, fKindWeight, "Kind.GlobalWeight");
            Need(missing, fKindMinLevel, "Kind.GlobalMinLevel");
            Need(missing, fGemKind, "Gem.Kind");
            Need(missing, pGemRaw, "Gem.Raw");
            Need(missing, mGemParse, "Gem.Parse");
            Need(missing, mGemOf, "Gem.Of");
            Need(missing, mGive, "Jewels.Give");
            Need(missing, pCurrent, "Progress.Current");
            Need(missing, mIsAllocated, "Progress.IsAllocated");
            Need(missing, fTreeNodes, "Tree.Nodes");
            Need(missing, fNodeId, "Node.Id");
            Need(missing, fNodeSize, "Node.Size");
            Need(missing, fNodePos, "Node.Pos");
            Need(missing, tWindow, "UI.TreeWindow");
            if (missing.Count > 0)
            {
                log.LogWarning("Path of Valheiman hat folgende Stellen nicht mehr (anderes Update?): " +
                               string.Join(", ", missing.ToArray()) + ". Cluster-Juwele bleiben aus.");
                return false;
            }
            if (pGemUnidentified == null) log.LogWarning("Gem.Unidentified fehlt: unidentifizierte Juwele werden nicht erkannt.");
            if (fIcons == null)
                log.LogWarning("Jewels.icons fehlt: Cluster-Juwele nutzen die PoV-Standardsymbole.");
            return true;
        }

        // PoV-Interna fuer die Cluster im Passivbaum. Fehlt ein Pflichtteil, bleiben die Cluster aus (die Juwele bleiben
        // Gegenstaende); fehlt ein Zusatzteil, laeuft der Rest mit Warnung.
        static bool ResolveTree()
        {
            const BindingFlags st = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            tRow = AccessTools.TypeByName("Valheiman.Api.AttributeRow");
            tAttributes = AccessTools.TypeByName("Valheiman.Api.Attributes");
            tMod = AccessTools.TypeByName("PassiveTree.Mod");
            tNodeSize = AccessTools.TypeByName("PassiveTree.NodeSize");
            Type tPlugin = AccessTools.TypeByName("PassiveTree.Plugin");
            Type tReveal = AccessTools.TypeByName("PassiveTree.JewelReveal");
            if (tMod != null) tModList = typeof(List<>).MakeGenericType(tMod);
            if (tAttributes != null && tRow != null)
            {
                foreach (MethodInfo m in tAttributes.GetMethods(st))
                {
                    ParameterInfo[] ps = m.GetParameters();
                    if (m.Name == "Parse" && ps.Length == 3 && ps[0].ParameterType == tRow) mParseRow = m;
                }
            }
            if (tTree != null)
            {
                foreach (MethodInfo m in tTree.GetMethods(st))
                {
                    ParameterInfo[] ps = m.GetParameters();
                    if (m.Name == "AddNode" && ps.Length == 6 && tModList != null && ps[5].ParameterType == tModList)
                        mAddNode = m;
                }
                mLink = AccessTools.Method(tTree, "Link", new[] { typeof(string), typeof(string) });
                mCurve = AccessTools.Method(tTree, "Curve", new[] { typeof(string), typeof(string), typeof(Vector2) });
                mRemoveNode = AccessTools.Method(tTree, "RemoveNode", new[] { typeof(string) });
                mReapply = AccessTools.Method(tTree, "Reapply", new[] { typeof(float) });
                mBuild = AccessTools.Method(tTree, "Build", Type.EmptyTypes);
                mFillTopics = AccessTools.Method(tTree, "FillStatTopics", Type.EmptyTypes);
                fBaseMods = AccessTools.Field(tTree, "baseMods");
            }
            if (tNode != null)
            {
                fNodeIcon = AccessTools.Field(tNode, "Icon");
                fNodeBranch = AccessTools.Field(tNode, "Branch");
                fNodeCategory = AccessTools.Field(tNode, "Category");
                fNodeTags = AccessTools.Field(tNode, "Tags");
                fNodeLinks = AccessTools.Field(tNode, "Links");
            }
            if (tPlugin != null) fTreePower = AccessTools.Field(tPlugin, "TreePower");
            if (tProgress != null)
            {
                fAllocated = AccessTools.Field(tProgress, "Allocated");
                fChoices = AccessTools.Field(tProgress, "Choices");
                mAfterChange = AccessTools.Method(tProgress, "AfterChange", Type.EmptyTypes);
                pOwner = AccessTools.Property(tProgress, "Owner");
                mLoad = AccessTools.Method(tProgress, "Load", Type.EmptyTypes);
            }
            if (tJewels != null) pLifted = AccessTools.Property(tJewels, "Lifted");
            if (tWindow != null)
            {
                mWindowRebuild = AccessTools.Method(tWindow, "Rebuild", Type.EmptyTypes);
                pBuilding = AccessTools.Property(tWindow, "Building");
                fWindowBuilt = AccessTools.Field(tWindow, "built");
                fWindowViews = AccessTools.Field(tWindow, "views");
                fWindowCraftMode = AccessTools.Field(tWindow, "craftMode");
                fWindowReach = AccessTools.Field(tWindow, "reachCache");
                mRebuildNodes = AccessTools.Method(tWindow, "RebuildNodes", new[] { typeof(HashSet<string>) });
            }
            if (tReveal != null && tNode != null) mConcealed = AccessTools.Method(tReveal, "Concealed", new[] { tNode });

            List<string> missing = new List<string>();
            Need(missing, tRow, "Api.AttributeRow");
            Need(missing, mParseRow, "Api.Attributes.Parse");
            Need(missing, tMod, "Mod");
            Need(missing, tNodeSize, "NodeSize");
            Need(missing, mAddNode, "Tree.AddNode(..., List<Mod>)");
            Need(missing, mLink, "Tree.Link");
            Need(missing, mRemoveNode, "Tree.RemoveNode");
            Need(missing, mBuild, "Tree.Build");
            Need(missing, fNodeBranch, "Node.Branch");
            Need(missing, fAllocated, "Progress.Allocated");
            Need(missing, pOwner, "Progress.Owner");
            Need(missing, mLoad, "Progress.Load()");
            Need(missing, mWindowRebuild, "TreeWindow.Rebuild");
            if (missing.Count > 0)
            {
                log.LogWarning("Path of Valheiman hat folgende Stellen fuer die Cluster im Passivbaum nicht mehr: " +
                               string.Join(", ", missing.ToArray()) + ". Die Cluster bleiben aus; Cluster-Juwele bleiben " +
                               "als Gegenstaende erhalten.");
                return false;
            }
            if (mCurve == null) log.LogWarning("Tree.Curve fehlt: Cluster-Ringe werden mit geraden Linien gezeichnet.");
            if (fBaseMods == null || mReapply == null || fTreePower == null)
                log.LogWarning("Tree.baseMods/Reapply/Plugin.TreePower fehlt: Cluster-Werte folgen der Baumstaerke nicht.");
            if (mFillTopics == null) log.LogWarning("Tree.FillStatTopics fehlt: Cluster-Knoten nur ueber den Namen suchbar.");
            if (mRebuildNodes == null || fWindowViews == null || fWindowInstance == null)
                log.LogWarning("TreeWindow.RebuildNodes/views fehlt: ein offenes Baumfenster wird nach dem Einsetzen ganz neu " +
                               "aufgebaut (wie 1.2.0).");
            if (fWindowReach == null) log.LogWarning("TreeWindow.reachCache fehlt: Cluster-Ringe evtl. nicht ganz erreichbar.");
            if (fNodeIcon == null) log.LogWarning("Node.Icon fehlt: Cluster-Knoten ohne Symbol.");
            if (fChoices == null || mAfterChange == null) log.LogWarning("Progress.Choices/AfterChange fehlt: Punkte entfernter Cluster kommen erst beim naechsten Laden zurueck.");
            return true;
        }

        static void Need(List<string> missing, object member, string name)
        {
            if (member == null) missing.Add(name);
        }

        static bool Patch(Harmony h, MethodInfo target, string prefix, string postfix, string what)
        {
            if (target == null)
            {
                log.LogWarning("Ziel fuer \"" + what + "\" fehlt in Path of Valheiman/Valheim; dieser Teil bleibt aus.");
                return false;
            }
            try
            {
                h.Patch(target,
                        prefix != null ? new HarmonyMethod(typeof(PoVClusterJewelsPlugin), prefix) : null,
                        postfix != null ? new HarmonyMethod(typeof(PoVClusterJewelsPlugin), postfix) : null);
                return true;
            }
            catch (Exception e)
            {
                log.LogWarning("Patch \"" + what + "\" fehlgeschlagen: " + Inner(e));
                return false;
            }
        }

        static string Inner(Exception e)
        {
            Exception x = e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
            return x.GetType().Name + ": " + x.Message;
        }

        static void WarnOnce(string key, string text)
        {
            if (warned.Add(key)) log.LogWarning(text);
        }

        // ------------------------------------------------------------------ Juwelarten

        static void RegisterKinds()
        {
            ConstructorInfo ctor = null;
            foreach (ConstructorInfo c in tKind.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                ParameterInfo[] ps = c.GetParameters();
                if (ps.Length == 5 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(string) &&
                    ps[2].ParameterType == typeof(Color)) ctor = c;
            }
            if (ctor == null) throw new MissingMethodException("Jewels.Kind(string, string, Color, ItemRarity?, string)");
            Type tRarity = AccessTools.TypeByName("PassiveTree.ItemRarity");
            object unique = tRarity != null ? Enum.ToObject(tRarity, 3) : null;

            Array old = (Array)fAll.GetValue(null);
            foreach (object existing in old)
            {
                string id = existing != null ? fKindId.GetValue(existing) as string : null;
                if (id != null && kindByPrefab.ContainsKey(id))
                    throw new InvalidOperationException("Jewels.All enthaelt schon " + id);
            }

            bool headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            IDictionary icons = fIcons != null ? fIcons.GetValue(null) as IDictionary : null;
            int tinted = 0, ownIcons = 0;
            List<object> made = new List<object>();
            foreach (KindDef k in kinds)
            {
                string icon = IconBase[k.Size];
                if (!headless && icons != null)
                {
                    string code = k.Code.ToLowerInvariant();
                    string own = "sfcj-" + code;
                    Sprite s = LoadOwnIcon(code);
                    if (s != null) ownIcons++;
                    else
                    {
                        s = MakeIcon(icon, k.Theme.Tint);
                        if (s != null) tinted++;
                    }
                    if (s != null)
                    {
                        icons[own] = s;
                        // Sockel-Ansicht: PoV sucht zuerst "socket.<Symbol>" (Jewels.SocketIconOf) und warnt sonst bei
                        // jedem Neuzeichnen "нет значка socket.sfcj-…" (Spieltest 03.12.2026)
                        icons["socket." + own] = s;
                        icon = own;
                        k.Icon = s;
                    }
                }
                object kind = ctor.Invoke(new object[] { icon, k.ItemName, k.Theme.Tint, unique, Flavor(k) });
                fKindId.SetValue(kind, k.PrefabId);
                fKindLimit.SetValue(kind, 0);
                k.Kind = kind;
                ApplyDrop(k);
                made.Add(kind);
            }
            Array grown = Array.CreateInstance(tKind, old.Length + made.Count);
            Array.Copy(old, grown, old.Length);
            for (int i = 0; i < made.Count; i++) grown.SetValue(made[i], old.Length + i);
            keepAlive.Add(old);
            keepAlive.Add(grown);
            fAll.SetValue(null, grown);
            log.LogInfo("Jewels.All: " + old.Length + " -> " + grown.Length + " Arten" +
                        (headless ? " (Server ohne Grafik: PoV-Standardsymbole)"
                                  : ", eigene Symbole: " + ownIcons + (tinted > 0 ? ", eingefaerbte PoV-Symbole: " + tinted : "")));
        }

        // Laesst jeden Leser von Jewels.All neu kompilieren, damit er das neue Array sieht: alle schon (von frueher
        // geladenen Plugins) gepatchten Methoden in jeder Assembly und die ungepatchten in PoV selbst (ohne .cctor und
        // SelfTest), die vor dem Austausch kompiliert worden sein koennten. Ein Identitaets-Transpiler genuegt: Harmony
        // baut die Methode dann aus dem Original-IL samt aller Patches neu.
        static void RebuildAllReaders(Harmony h)
        {
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            List<MethodBase> targets = new List<MethodBase>();
            HashSet<string> patched = new HashSet<string>();   // Modul + Token: ReflectedType darf abweichen
            try
            {
                foreach (MethodBase m in Harmony.GetAllPatchedMethods())
                    if (IsAllReader(m) && patched.Add(MethodKey(m))) targets.Add(m);

                Type[] types;
                try { types = tJewels.Assembly.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types; }
                const BindingFlags all = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static |
                                         BindingFlags.Public | BindingFlags.NonPublic;
                foreach (Type t in types)
                {
                    if (t == null || t.ContainsGenericParameters) continue;
                    string tn = t.FullName ?? "";
                    if (tn == "PassiveTree.SelfTest" || tn.StartsWith("PassiveTree.SelfTest+")) continue;
                    foreach (MethodInfo m in t.GetMethods(all))
                        if (!patched.Contains(MethodKey(m)) && IsAllReader(m)) targets.Add(m);
                    foreach (ConstructorInfo c in t.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance |
                                                                    BindingFlags.Public | BindingFlags.NonPublic))
                        if (!patched.Contains(MethodKey(c)) && IsAllReader(c)) targets.Add(c);
                }
            }
            catch (Exception e)
            {
                log.LogWarning("Leser von Jewels.All nicht vollstaendig gesucht: " + Inner(e));
            }

            HarmonyMethod keep = new HarmonyMethod(typeof(PoVClusterJewelsPlugin), "KeepIL");
            List<string> done = new List<string>();
            int failed = 0, foreign = 0;
            foreach (MethodBase m in targets)
            {
                try
                {
                    h.Patch(m, null, null, keep, null, null);
                    bool wasPatched = patched.Contains(MethodKey(m));
                    if (wasPatched) foreign++;
                    done.Add(ShortName(m) + (wasPatched ? "*" : ""));
                }
                catch (Exception e)
                {
                    failed++;
                    log.LogWarning("Jewels.All-Leser " + ShortName(m) + " nicht neu gebaut: " + Inner(e) +
                                   (e.InnerException != null ? " / " + Inner(e.InnerException) : ""));
                    // HarmonyX laesst den gescheiterten Transpiler eingetragen; wieder austragen, damit spaetere
                    // Patches anderer Plugins nicht darueber stolpern.
                    try { h.Unpatch(m, HarmonyPatchType.Transpiler, h.Id); }
                    catch (Exception) { }
                }
            }
            log.LogInfo("Jewels.All-Leser neu gebaut: " + done.Count + " (davon schon gepatcht: " + foreign + ")" +
                        (failed > 0 ? ", fehlgeschlagen: " + failed : "") + ", " + watch.ElapsedMilliseconds + " ms" +
                        (done.Count > 0 ? ": " + string.Join(", ", done.ToArray()) : ""));
        }

        // true, wenn der IL-Code der Methode Jewels.All laedt (ldsfld/ldsflda). Rohsuche nach Opcode + Token, jeder
        // Treffer wird ueber Module.ResolveField bestaetigt; Zufallstreffer in anderen Operanden fallen dabei heraus.
        static bool IsAllReader(MethodBase m)
        {
            if (m == null || m.IsAbstract || m.ContainsGenericParameters || (m.IsConstructor && m.IsStatic)) return false;
            byte[] il;
            try
            {
                MethodBody body = m.GetMethodBody();
                il = body != null ? body.GetILAsByteArray() : null;
            }
            catch (Exception)
            {
                return false;
            }
            if (il == null) return false;
            Module mod = m.Module;
            for (int i = 0; i + 4 < il.Length; i++)
            {
                if (il[i] != 0x7E && il[i] != 0x7F) continue;
                int tok = BitConverter.ToInt32(il, i + 1);
                int table = (tok >> 24) & 0xFF;
                if ((table == 0x04 || table == 0x0A) && TokenIsAll(mod, tok)) return true;
            }
            return false;
        }

        static bool TokenIsAll(Module mod, int tok)
        {
            Dictionary<int, bool> known;
            if (!allTokens.TryGetValue(mod, out known))
            {
                known = new Dictionary<int, bool>();
                allTokens[mod] = known;
            }
            bool hit;
            if (known.TryGetValue(tok, out hit)) return hit;
            try
            {
                FieldInfo f = mod.ResolveField(tok);
                hit = f != null && f.Module == fAll.Module && f.MetadataToken == fAll.MetadataToken;
            }
            catch (Exception)
            {
                hit = false;
            }
            known[tok] = hit;
            return hit;
        }

        static IEnumerable<CodeInstruction> KeepIL(IEnumerable<CodeInstruction> code)
        {
            return code;
        }

        static string MethodKey(MethodBase m)
        {
            return m.Module.ModuleVersionId + ":" + m.MetadataToken;
        }

        static string ShortName(MethodBase m)
        {
            string t = m.DeclaringType != null ? m.DeclaringType.FullName ?? m.DeclaringType.Name : "?";
            if (t.StartsWith("PassiveTree.")) t = t.Substring(12);
            return t + "." + m.Name;
        }

        static MethodInfo mLoadImage;

        // Eigenes Symbol aus der DLL (SFClusterJewels.icon.<code>.png, 64x64). null, wenn es fehlt oder nicht ladbar ist.
        static Sprite LoadOwnIcon(string code)
        {
            string res = "SFClusterJewels.icon." + code + ".png";
            try
            {
                byte[] data;
                using (Stream st = typeof(PoVClusterJewelsPlugin).Assembly.GetManifestResourceStream(res))
                {
                    if (st == null)
                    {
                        WarnOnce("ownicon-missing", "Eigenes Symbol fehlt in der DLL (" + res + "); nehme eingefaerbtes PoV-Symbol.");
                        return null;
                    }
                    data = new byte[st.Length];
                    int read = 0;
                    while (read < data.Length)
                    {
                        int n = st.Read(data, read, data.Length - read);
                        if (n <= 0) break;
                        read += n;
                    }
                }
                if (mLoadImage == null)
                {
                    // Per Reflection: die Span-Ueberladung neuerer Unity-Versionen laesst sich mit csc/.NET 4 nicht binden.
                    Type tConv = AccessTools.TypeByName("UnityEngine.ImageConversion");
                    if (tConv != null)
                        mLoadImage = tConv.GetMethod("LoadImage", BindingFlags.Public | BindingFlags.Static, null,
                                                     new[] { typeof(Texture2D), typeof(byte[]), typeof(bool) }, null);
                    if (mLoadImage == null)
                    {
                        WarnOnce("ownicon-load", "ImageConversion.LoadImage fehlt; nehme eingefaerbte PoV-Symbole.");
                        return null;
                    }
                }
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!(bool)mLoadImage.Invoke(null, new object[] { tex, data, false }))
                {
                    UnityEngine.Object.Destroy(tex);
                    WarnOnce("ownicon-load", "Eigenes Symbol nicht lesbar (" + res + "); nehme eingefaerbtes PoV-Symbol.");
                    return null;
                }
                tex.name = "SF_ClusterJewel_" + code;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                Sprite s = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                s.name = "SF_ClusterJewel_" + code;
                s.hideFlags = HideFlags.DontUnloadUnusedAsset;
                return s;
            }
            catch (Exception e)
            {
                WarnOnce("ownicon-load", "Eigenes Symbol nicht ladbar (" + res + "): " + Inner(e));
                return null;
            }
        }

        static Sprite MakeIcon(string baseKey, Color tint)
        {
            if (mIcon == null || mTinted == null) return null;
            try
            {
                Sprite basis = mIcon.Invoke(null, new object[] { baseKey }) as Sprite;
                if (basis == null || basis.texture == null) return null;
                Texture2D tex = mTinted.Invoke(null, new object[] { basis.texture, tint }) as Texture2D;
                if (tex == null) return null;
                Sprite s = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                s.name = "SF_ClusterJewel_" + baseKey;
                return s;
            }
            catch (Exception e)
            {
                WarnOnce("icon", "Cluster-Symbol konnte nicht eingefaerbt werden: " + Inner(e));
                return null;
            }
        }

        static void ApplyDrop(KindDef k)
        {
            if (k.Kind == null) return;
            fKindWeight.SetValue(k.Kind, Mathf.Max(0f, cfgWeight[k.Size].Value));
            fKindMinLevel.SetValue(k.Kind, Mathf.Max(0, cfgMinLevel[k.Size].Value));
        }

        static void ApplyAllDrops()
        {
            if (!kindsReady) return;
            foreach (KindDef k in kinds) ApplyDrop(k);
        }

        static KindDef KindOfRaw(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            int bar = raw.IndexOf('|');
            string id = bar >= 0 ? raw.Substring(0, bar) : raw;
            KindDef k;
            return kindByPrefab.TryGetValue(id, out k) ? k : null;
        }

        static KindDef KindOfItem(ItemDrop.ItemData item)
        {
            string name = item != null ? prefabNameOf(item) : null;
            KindDef k;
            return name != null && kindByPrefab.TryGetValue(name, out k) ? k : null;
        }

        static string DefaultPrefabName(ItemDrop.ItemData item)
        {
            return item.m_dropPrefab != null ? item.m_dropPrefab.name : null;
        }

        // ------------------------------------------------------------------ Wurf der kleinen Passive (seit 2.1.0)

        static Passive[] BasePicks(Theme t)
        {
            return new[] { t.Pool[0], t.Pool[1] };
        }

        static Passive PoolEntry(Theme t, string id)
        {
            foreach (Passive pa in t.Pool)
                if (pa.Id == id) return pa;
            return null;
        }

        // Wurf aus den Item-Daten; ohne (oder mit unlesbarem) Schluessel der Grundwurf.
        internal static Passive[] PicksOf(KindDef k, IDictionary<string, string> cd)
        {
            string raw;
            if (cd == null || !cd.TryGetValue(RollKey, out raw) || string.IsNullOrEmpty(raw)) return BasePicks(k.Theme);
            int colon = raw.IndexOf(':');
            string[] ids = colon > 0 && raw.Substring(0, colon) == RollFormat ? raw.Substring(colon + 1).Split(',') : null;
            Passive a = ids != null && ids.Length == 2 ? PoolEntry(k.Theme, ids[0]) : null;
            Passive b = ids != null && ids.Length == 2 ? PoolEntry(k.Theme, ids[1]) : null;
            if (a == null || b == null || a == b)
            {
                WarnOnce("roll:" + k.Code + ":" + raw, "Wurf \"" + raw + "\" passt nicht zu " + k.ItemName +
                         " (anderer Plugin-Stand?): es gilt der Grundwurf. Die Daten bleiben im Item.");
                return BasePicks(k.Theme);
            }
            return new[] { a, b };
        }

        internal static string RollCode(Passive[] picks)
        {
            return RollFormat + ":" + picks[0].Id + "," + picks[1].Id;
        }

        // Neuer Wurf: zwei verschiedene Passive aus dem Pool, nie genau die alten zwei. keep = 0/1: dieses alte Passiv bleibt
        // an seinem Platz (Glyph of Memory), nur das andere wird neu gezogen (nie wieder das alte); -1: beide neu.
        internal static Passive[] NewPicks(Theme t, Passive[] old, System.Random rng, int keep)
        {
            List<Passive[]> options = new List<Passive[]>();
            Passive[] pool = t.Pool;
            for (int i = 0; i < pool.Length; i++)
                for (int j = 0; j < pool.Length; j++)
                {
                    if (i == j) continue;
                    Passive a = pool[i], b = pool[j];
                    if (keep == 0 && (a != old[0] || b == old[1])) continue;
                    if (keep == 1 && (b != old[1] || a == old[0])) continue;
                    if (keep < 0 && old != null && ((a == old[0] && b == old[1]) || (a == old[1] && b == old[0]))) continue;
                    options.Add(new[] { a, b });
                }
            if (options.Count == 0) return old ?? BasePicks(t);
            return options[rng.Next(options.Count)];
        }

        // Wuerfelt die kleinen Passive eines Items neu (Amboss, Drop). Gibt den neuen Wurf zurueck.
        internal static Passive[] Reroll(KindDef k, Dictionary<string, string> cd, System.Random rng, bool memory)
        {
            Passive[] old = PicksOf(k, cd);
            int keep = memory ? rng.Next(2) : -1;
            Passive[] next = NewPicks(k.Theme, old, rng, keep);
            cd[RollKey] = RollCode(next);
            return next;
        }

        // Anzahl der kleinen Knoten je Wurf-Platz (0/1) in der Ringvorlage: Large 4/3, Medium 2/1, Small 1/1
        internal static int[] SmallCounts(int size)
        {
            int[] n = new int[2];
            int idx = 0;
            foreach (char c in Templates[size])
                if (c == 'S') n[idx++ % 2]++;
            return n;
        }

        // Item-Daten aus dem Sockel-Eintrag "<Art>|<Daten>" (PoV Jewels.Pack: Base64 von UTF-8, Eintraege durch 0x1E, Schluessel
        // und Wert durch 0x1F getrennt). Unlesbar: leer.
        internal static Dictionary<string, string> DataOf(string raw)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            int bar = raw != null ? raw.IndexOf('|') : -1;
            if (bar < 0 || bar == raw.Length - 1) return d;
            try
            {
                string text = Encoding.UTF8.GetString(Convert.FromBase64String(raw.Substring(bar + 1)));
                foreach (string part in text.Split((char)30))
                {
                    int sep = part.IndexOf((char)31);
                    if (sep > 0) d[part.Substring(0, sep)] = part.Substring(sep + 1);
                }
            }
            catch (FormatException)
            {
                d.Clear();
            }
            return d;
        }

        internal static string Pack(Dictionary<string, string> d)
        {
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in d)
            {
                if (sb.Length > 0) sb.Append((char)30);
                sb.Append(kv.Key).Append((char)31).Append(kv.Value);
            }
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        static object GemOf(ItemDrop.ItemData item)
        {
            return mGemOf.Invoke(null, new object[] { item });
        }

        static bool Unidentified(object gem)
        {
            if (gem == null || pGemUnidentified == null) return false;
            object v = pGemUnidentified.GetValue(gem, null);
            return v is bool && (bool)v;
        }

        // ------------------------------------------------------------------ Wertzeilen

        static void ValidateRows()
        {
            int rows = 0, bad = 0;
            List<Row> all = new List<Row>();
            foreach (Theme t in themes)
            {
                foreach (Passive pa in t.Pool) all.Add(pa.Row);
                foreach (Notable[] ns in t.Notables)
                    foreach (Notable n in ns)
                        all.AddRange(n.Rows);
            }
            foreach (Row r in all)
            {
                rows++;
                object[] args = { ApiRow(r), null, null };
                object ok = mParseRow.Invoke(null, args);
                if (!(ok is bool) || !(bool)ok)
                {
                    bad++;
                    log.LogWarning("Wertzeile ungueltig: " + r.Stat + " " + r.Value + " [" + string.Join(",", r.Chips) + "]: " + args[2]);
                }
            }
            log.LogInfo("Cluster-Wertzeilen geprueft: " + rows + ", ungueltig: " + bad + ".");
        }

        static object ApiRow(Row r)
        {
            if (r.Api != null) return r.Api;
            object o = Activator.CreateInstance(tRow);
            AccessTools.Field(tRow, "Attribute").SetValue(o, r.Stat);
            AccessTools.Field(tRow, "Value").SetValue(o, r.Value);
            AccessTools.Field(tRow, "Form").SetValue(o, r.Form);
            AccessTools.Field(tRow, "Chips").SetValue(o, new List<string>(r.Chips));
            r.Api = o;
            return o;
        }

        // PoV-Mods aus den Wertzeilen, ueber PoVs eigenes Attributes.Parse (dieselben Werte wie im frueheren Tab).
        static IList MakeMods(Row[] rows, string nodeId)
        {
            IList list = (IList)Activator.CreateInstance(tModList);
            if (rows == null) return list;
            foreach (Row r in rows)
            {
                object[] args = { ApiRow(r), null, null };
                object ok = mParseRow.Invoke(null, args);
                if (ok is bool && (bool)ok && args[1] != null) list.Add(args[1]);
                else WarnOnce("mod:" + r.Stat, "Wertzeile " + r.Stat + " fuer " + nodeId + " nicht lesbar: " + args[2]);
            }
            return list;
        }

        // ------------------------------------------------------------------ Passivbaum

        static IDictionary TreeNodes()
        {
            return fTreeNodes.GetValue(null) as IDictionary;
        }

        static bool IsOwn(string id)
        {
            return id != null && id.StartsWith(IdPrefix, StringComparison.Ordinal);
        }

        // Cluster-Sockel hinter den Basis-Knoten (Config "Anchor nodes") und Reichweite des PoV-Baums; eigene Knoten
        // zaehlen nicht mit. Laeuft neu, wenn sich die Knotenzahl oder die Config aendert (z. B. Baumwechsel beim Laden).
        static void RefreshAnchors()
        {
            IDictionary nodes = TreeNodes();
            if (nodes == null || nodes.Count == 0) return;
            string cfg = cfgAnchors != null ? (cfgAnchors.Value ?? "") : DefaultAnchors;
            if (nodes.Count == anchorsFromCount && cfg == anchorsFromConfig) return;
            anchorsFromCount = nodes.Count;
            anchorsFromConfig = cfg;
            Vector2 root = Vector2.zero;
            if (nodes.Contains("root")) root = (Vector2)fNodePos.GetValue(nodes["root"]);
            float reach = 0f;
            int povCount = 0;
            foreach (object n in nodes.Values)
            {
                if (n == null || IsOwn(fNodeId.GetValue(n) as string)) continue;
                povCount++;
                float r = ((Vector2)fNodePos.GetValue(n) - root).magnitude;
                if (r > reach) reach = r;
            }
            List<SocketPos> result = new List<SocketPos>();
            List<string> missing = new List<string>();
            HashSet<string> seen = new HashSet<string>();
            int provisional = 0;
            foreach (string part in cfg.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string id = part.Trim();
                if (id.Length == 0 || IsOwn(id) || !seen.Add(id)) continue;
                object b = nodes.Contains(id) ? nodes[id] : null;
                Vector2 bp = b != null ? (Vector2)fNodePos.GetValue(b) : Vector2.zero;
                if (b == null || (bp - root).sqrMagnitude < 1f)
                {
                    missing.Add(id);
                    continue;
                }
                if (Convert.ToInt32(fNodeSize.GetValue(b)) == SocketSize) provisional++;
                Vector2 u = (bp - root).normalized;
                SocketPos sp = new SocketPos();
                sp.Id = IdPrefix + id;
                sp.Base = id;
                sp.BasePos = bp;
                sp.Pos = root + u * (reach + AnchorGap);
                sp.Angle = Mathf.Atan2(u.y, u.x);
                sp.Branch = BranchNear(nodes, b);
                result.Add(sp);
            }
            result.Sort(delegate(SocketPos a, SocketPos c) { return string.CompareOrdinal(a.Id, c.Id); });
            anchors = result;
            anchorSet.Clear();
            List<string> names = new List<string>();
            foreach (SocketPos sp in result)
            {
                anchorSet.Add(sp.Id);
                names.Add(sp.Base);
            }
            treeRoot = root;
            treeReach = reach;
            if (missing.Count > 0)
                WarnOnce("anchor-missing:" + string.Join(",", missing.ToArray()), "Basis-Knoten fuer Cluster-Sockel fehlen im " +
                         "PoV-Baum (" + povCount + " Knoten): " + string.Join(", ", missing.ToArray()) + ". Diese Richtungen entfallen; " +
                         "Juwele aus ihren Cluster-Sockeln kommen zurueck ins Inventar. Config [Tree] Anchor nodes pruefen.");
            string sig = string.Join(",", names.ToArray()) + " | " + Mathf.RoundToInt(reach) + " | " + povCount;
            if (sig == anchorSig) return;
            anchorSig = sig;
            log.LogInfo("Cluster-Sockel hinter " + (names.Count == 0 ? "keinem Knoten" : string.Join(", ", names.ToArray())) +
                        " bei r = " + Mathf.RoundToInt(reach + AnchorGap) + " (PoV-Baum: " + povCount + " Knoten, reicht bis r = " +
                        Mathf.RoundToInt(reach) + ")");
            if (result.Count == 0) return;
            // PoV 7 baut beim Start zuerst einen vorlaeufigen Baum (4137 Knoten, an c3_x_5 noch die alten Sockel samt
            // Aufdeck-Knoten) und laedt den echten erst danach ("Tree from the build"). Dort nicht pruefen: falscher Alarm.
            if (provisional > 0)
            {
                log.LogInfo("Cluster-Lage: PoVs vorlaeufiger Baum (an " + provisional + " Basis-Knoten noch alte Sockel), " +
                            "geprueft wird mit dem echten Baum.");
                return;
            }
            try
            {
                CheckLayout(nodes);
            }
            catch (Exception e)
            {
                WarnOnce("layout", "Lagepruefung der Cluster fehlgeschlagen: " + Inner(e));
            }
        }

        // Zweig (Farbe) fuer Cluster-Sockel und Ring: der haeufigste Zweig der Nachbarn der Basis ausser "Core", bei
        // Gleichstand der alphabetisch erste (bei allen Spielern gleich); sonst der Zweig der Basis.
        static object BranchNear(IDictionary nodes, object b)
        {
            object own = fNodeBranch != null ? fNodeBranch.GetValue(b) : null;
            IEnumerable links = fNodeLinks != null ? fNodeLinks.GetValue(b) as IEnumerable : null;
            if (links == null || fNodeBranch == null) return own;
            Dictionary<string, int> count = new Dictionary<string, int>();
            Dictionary<string, object> byName = new Dictionary<string, object>();
            foreach (object l in links)
            {
                string lid = l as string;
                if (lid == null || IsOwn(lid) || !nodes.Contains(lid)) continue;
                object br = fNodeBranch.GetValue(nodes[lid]);
                string name = br != null ? br.ToString() : null;
                if (name == null || name == "Core") continue;
                int c;
                count.TryGetValue(name, out c);
                count[name] = c + 1;
                byName[name] = br;
            }
            string best = null;
            foreach (KeyValuePair<string, int> kv in count)
                if (best == null || kv.Value > count[best] || (kv.Value == count[best] && string.CompareOrdinal(kv.Key, best) < 0))
                    best = kv.Key;
            return best != null ? byName[best] : own;
        }

        // Bauplan des Cluster-Sockels: eigener Juwelsockel, verbunden mit seiner PoV-Basis.
        static NodeSpec AnchorSpec(SocketPos s)
        {
            NodeSpec ns = new NodeSpec();
            ns.Id = s.Id;
            ns.Socket = s.Base;
            ns.Name = AnchorName;
            ns.Size = SocketSize;
            ns.Pos = s.Pos;
            ns.Branch = s.Branch;
            ns.Links.Add(s.Base);
            return ns;
        }

        // Bauplan eines Clusters am Cluster-Sockel s: Ring dahinter, Knoten 0 zeigt zum Cluster-Sockel und ist mit ihm
        // verbunden. Die Ringverbindungen sind Boegen (Tree.Curve), damit auch der Small-Cluster ein Kreis ist.
        static void Layout(SocketPos s, KindDef k, Passive[] picks, List<NodeSpec> into)
        {
            Vector2 u = new Vector2(Mathf.Cos(s.Angle), Mathf.Sin(s.Angle));
            float r = RingRadius[k.Size];
            Vector2 center = treeRoot + u * (treeReach + AnchorGap + RingAfterAnchor + r);
            string tpl = Templates[k.Size];
            int n = tpl.Length;
            float baseAngle = s.Angle + Mathf.PI;
            string prefix = IdPrefix + s.Base + "-" + k.Code + "-";
            int smallIdx = 0, notableIdx = 0;
            NodeSpec[] ring = new NodeSpec[n];
            for (int i = 0; i < n; i++)
            {
                float a = baseAngle + i * 2f * Mathf.PI / n;
                NodeSpec ns = new NodeSpec();
                ns.Id = prefix + i;
                ns.Socket = s.Id;
                ns.Branch = s.Branch;
                ns.Pos = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                char c = tpl[i];
                if (c == 'S')
                {
                    Passive pa = picks[smallIdx++ % 2];
                    ns.Name = pa.Name;
                    ns.Rows = new[] { pa.Row };
                    ns.Icon = pa.Icon;
                    ns.Size = NodeSmall;
                }
                else if (c == 'N')
                {
                    Notable nt = k.Theme.Notables[k.Size][notableIdx++];
                    ns.Name = nt.Name;
                    ns.Rows = nt.Rows;
                    ns.Icon = k.Theme.IconN;
                    ns.Size = NodeNotable;
                }
                else
                {
                    ns.Name = "Jewel Socket";
                    ns.Size = SocketSize;
                }
                ring[i] = ns;
                into.Add(ns);
            }
            for (int i = 0; i < n; i++)
            {
                NodeSpec a = ring[i], b = ring[(i + 1) % n];
                a.Links.Add(b.Id);
                // Quadratischer Bogen durch die Kreismitte der Sehne: Kontrollpunkt = Sehnenmitte + 2 x Bogenhoehe
                Vector2 mid = (a.Pos + b.Pos) * 0.5f;
                Vector2 off = mid - center;
                float dist = off.magnitude;
                a.CurveTo = b.Id;
                a.Curve = dist > 0.01f ? off / dist * (2f * (r - dist)) : Vector2.zero;
            }
            ring[0].Links.Add(s.Id);
        }

        // Bei jedem neuen Baum (auch auf dem Server): Abstand der PoV-Knoten zu den Linien Basis -> Cluster-Sockel, zu den
        // Cluster-Sockeln und zu allen moeglichen Ringknoten (alle drei Groessen) messen und loggen.
        static void CheckLayout(IDictionary nodes)
        {
            float minLine = float.MaxValue, minSock = float.MaxValue, minRing = float.MaxValue;
            string atLine = "-", atSock = "-", atRing = "-";
            foreach (SocketPos s in anchors)
            {
                List<NodeSpec> specs = new List<NodeSpec>();
                for (int size = 0; size < 3; size++)
                {
                    KindDef k = null;
                    foreach (KindDef kd in kinds) if (kd.Size == size) { k = kd; break; }
                    if (k != null) Layout(s, k, BasePicks(k.Theme), specs);
                }
                foreach (object n in nodes.Values)
                {
                    string id = fNodeId.GetValue(n) as string;
                    if (IsOwn(id) || id == s.Base) continue;
                    Vector2 pos = (Vector2)fNodePos.GetValue(n);
                    float d = SegmentDistance(pos, s.BasePos, s.Pos);
                    if (d < minLine) { minLine = d; atLine = id; }
                    d = (pos - s.Pos).magnitude;
                    if (d < minSock) { minSock = d; atSock = id; }
                    foreach (NodeSpec ns in specs)
                    {
                        d = (pos - ns.Pos).magnitude;
                        if (d < minRing) { minRing = d; atRing = id; }
                    }
                }
            }
            string text = "Cluster-Lage geprueft: " + anchors.Count + " Cluster-Sockel bei r = " +
                          Mathf.RoundToInt(treeReach + AnchorGap) + ", Ringe ab r = " +
                          Mathf.RoundToInt(treeReach + AnchorGap + RingAfterAnchor) + "; naechster PoV-Knoten an einer Linie " +
                          Mathf.RoundToInt(minLine) + " (" + atLine + "), an einem Cluster-Sockel " + Mathf.RoundToInt(minSock) +
                          " (" + atSock + "), an einem Ringknoten " + Mathf.RoundToInt(minRing) + " (" + atRing + ")";
            if (Mathf.Min(minLine, Mathf.Min(minSock, minRing)) < TooClose)
                log.LogWarning(text + ". Unter " + Mathf.RoundToInt(TooClose) + ": Cluster liegen zu nah an PoV-Knoten (PoV-Baum " +
                               "geaendert?), Config [Tree] Anchor nodes pruefen.");
            else log.LogInfo(text + ".");
        }

        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float len = ab.sqrMagnitude;
            float t = len > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / len) : 0f;
            return (a + ab * t - p).magnitude;
        }

        // Bringt Cluster-Sockel und Cluster-Knoten im PoV-Baum auf den Stand der Juwele in den Cluster-Sockeln des Spielers.
        // Die Cluster-Sockel stehen immer im Baum, die Ringe nur mit Cluster-Juwel.
        // pr == null (vor dem Laden): nur Knoten setzen; PoV erstattet beim Laden selbst, was fehlt.
        // p (Player) darf null sein (Offline-Test): dann gibt Sync keine Juwele zurueck. Als object, damit der Test unter
        // .NET Framework laeuft (das Player aus assembly_valheim nicht laden kann).
        static void Sync(object p, Dictionary<string, string> cd, object pr, string why)
        {
            IDictionary nodes = TreeNodes();
            if (cd == null || nodes == null || nodes.Count == 0) return;
            RefreshAnchors();
            StringBuilder sb = new StringBuilder();
            sb.Append(Mathf.RoundToInt(treeReach)).Append('|');
            List<Want> want = new List<Want>();
            foreach (SocketPos s in anchors)
            {
                sb.Append(s.Id).Append(';');
                string raw;
                if (!cd.TryGetValue(SocketPrefix + s.Id, out raw)) continue;
                KindDef k = KindOfRaw(raw);
                if (k == null) continue;
                Want w = new Want();
                w.Socket = s;
                w.Kind = k;
                w.Picks = PicksOf(k, DataOf(raw));
                want.Add(w);
                // Wurf in der Signatur: anderes Juwel gleicher Art im selben Sockel baut den Ring neu
                sb.Append('=').Append(k.Code).Append(':').Append(w.Picks[0].Id).Append(',').Append(w.Picks[1].Id).Append(';');
            }
            string sig = sb.ToString();
            bool intact = true;
            foreach (string id in injected.Keys)
                if (!nodes.Contains(id))
                {
                    intact = false;
                    break;
                }
            if (sig == injectedSig && intact) return;

            List<NodeSpec> specs = new List<NodeSpec>();
            foreach (SocketPos s in anchors) specs.Add(AnchorSpec(s));
            foreach (Want w in want) Layout(w.Socket, w.Kind, w.Picks, specs);
            HashSet<string> next = new HashSet<string>();
            foreach (NodeSpec s in specs) next.Add(s.Id);
            List<string> gone = new List<string>();
            foreach (string id in injected.Keys)
                if (!next.Contains(id)) gone.Add(id);

            // Alle alten und neuen Ids: ihre Ansichten im Baumfenster zeigen auf die alten Node-Objekte
            HashSet<string> changed = new HashSet<string>(injected.Keys);
            changed.UnionWith(next);

            // Alles Alte heraus (auch bei geaenderter Lage), dann den neuen Stand einsetzen: erst die Cluster-Sockel, dann
            // die Ringe (deren Knoten 0 haengt am Cluster-Sockel)
            IDictionary baseMods = fBaseMods != null ? fBaseMods.GetValue(null) as IDictionary : null;
            foreach (string id in injected.Keys)
            {
                if (nodes.Contains(id)) mRemoveNode.Invoke(null, new object[] { id });
                if (baseMods != null) baseMods.Remove(id);
            }
            injected.Clear();
            injectedSig = null;
            int anchorCount = 0;
            foreach (NodeSpec s in specs)
            {
                object socket = nodes.Contains(s.Socket) ? nodes[s.Socket] : null;
                if (socket == null) continue;
                IList mods = MakeMods(s.Rows, s.Id);
                object branch = s.Branch ?? fNodeBranch.GetValue(socket);
                object node = mAddNode.Invoke(null, new object[] { s.Id, s.Name, Enum.ToObject(tNodeSize, s.Size),
                                                                   branch, s.Pos, mods });
                if (node == null) continue;
                if (!nodes.Contains(s.Id)) nodes[s.Id] = node;
                if (fNodeIcon != null) fNodeIcon.SetValue(node, s.Icon);
                if (fNodeCategory != null) fNodeCategory.SetValue(node, "Cluster Jewel");
                if (fNodeTags != null) fNodeTags.SetValue(node, new List<string> { "cluster", "jewel" });
                if (baseMods != null)
                {
                    Array arr = Array.CreateInstance(tMod, mods.Count);
                    mods.CopyTo(arr, 0);
                    baseMods[s.Id] = arr;
                }
                injected[s.Id] = s;
                if (anchorSet.Contains(s.Id)) anchorCount++;
            }
            foreach (NodeSpec s in specs)
            {
                if (!injected.ContainsKey(s.Id)) continue;
                foreach (string l in s.Links)
                    if (nodes.Contains(l)) mLink.Invoke(null, new object[] { s.Id, l });
                if (mCurve != null && s.CurveTo != null && s.Curve.sqrMagnitude > 0.01f && injected.ContainsKey(s.CurveTo))
                    mCurve.Invoke(null, new object[] { s.Id, s.CurveTo, s.Curve });
            }
            injectedSig = sig;

            // Entfernte Knoten (Cluster oder ganze Cluster-Sockel): Punkte zurueck, Juwele aus ihren Sockeln ins Inventar
            // (nicht das gerade angehobene)
            int freed = 0, returned = 0;
            if (pr != null && gone.Count > 0)
            {
                HashSet<string> alloc = fAllocated.GetValue(pr) as HashSet<string>;
                IDictionary choices = fChoices != null ? fChoices.GetValue(pr) as IDictionary : null;
                string lifted = pLifted != null ? pLifted.GetValue(null, null) as string : null;
                foreach (string id in gone)
                {
                    if (alloc != null && alloc.Remove(id)) freed++;
                    if (choices != null && choices.Contains(id)) choices.Remove(id);
                    string key = SocketPrefix + id;
                    if (p != null && id != lifted && cd.ContainsKey(key) && GiveBack(p, cd, key)) returned++;
                }
            }

            if (mFillTopics != null)
            {
                try
                {
                    mFillTopics.Invoke(null, null);
                }
                catch (Exception e)
                {
                    WarnOnce("topics", "Suchbegriffe der Cluster-Knoten nicht gesetzt: " + Inner(e));
                }
            }
            float power = TreePower();
            if (baseMods != null && mReapply != null && !Mathf.Approximately(power, 1f))
                mReapply.Invoke(null, new object[] { power });
            if ((freed > 0 || returned > 0) && mAfterChange != null) mAfterChange.Invoke(pr, null);
            // Ansichten im schon gebauten Baumfenster nachziehen (Update, naechster Frame): nur die betroffenen Knoten ueber
            // PoVs eigenes TreeWindow.RebuildNodes, das Fenster bleibt offen. Ein ungebautes Fenster baut PoV spaeter mit
            // den neuen Knoten.
            if (changed.Count > 0)
            {
                if (mRebuildNodes != null && fWindowViews != null && fWindowInstance != null) pendingViews.UnionWith(changed);
                else if (WindowBuilt()) ScheduleRebuild();
            }
            log.LogInfo("Cluster im Passivbaum (" + why + "): " + anchorCount + " Cluster-Sockel, " + want.Count + " Cluster, " +
                        injected.Count + " Knoten" + (gone.Count > 0 ? ", entfernt: " + gone.Count : "") +
                        (freed > 0 ? ", Punkte zurueck: " + freed : "") + (returned > 0 ? ", Juwele zurueck: " + returned : "") + ".");
        }

        static float TreePower()
        {
            if (fTreePower == null) return 1f;
            ConfigEntry<float> c = fTreePower.GetValue(null) as ConfigEntry<float>;
            return c != null ? c.Value : 1f;
        }

        static bool GiveBack(object p, Dictionary<string, string> cd, string key)
        {
            return ReturnInner((Player)p, cd, key) != null;
        }

        static string ReturnInner(Player p, Dictionary<string, string> cd, string key)
        {
            string raw;
            if (!cd.TryGetValue(key, out raw)) return null;
            object gem = string.IsNullOrEmpty(raw) ? null : mGemParse.Invoke(null, new object[] { raw });
            if (gem == null)
            {
                WarnOnce("parse:" + key, "Juwel in " + key + " ist nicht lesbar (" + raw + "); es bleibt gespeichert.");
                return null;
            }
            mGive.Invoke(null, new object[] { p, gem });
            cd.Remove(key);
            KindDef k = KindOfRaw(raw);
            return k != null ? k.ItemName : raw;
        }

        // Einmalige Umstellung aus der Tab-Version (bis 1.1.2): Tab-Punkte erstatten, Juwele aus inneren Sockeln zurueck.
        static void Migrate(Player p)
        {
            Dictionary<string, string> cd = p.m_customData;
            if (cd == null) return;
            int points = 0, jewels = 0;
            string raw;
            if (cd.TryGetValue(TakenKey, out raw))
            {
                if (!string.IsNullOrEmpty(raw))
                    foreach (string part in raw.Split(','))
                        if (part.Length > 0 && part != "hub" && !part.EndsWith(".start", StringComparison.Ordinal)) points++;
                cd.Remove(TakenKey);
            }
            List<string> keys = new List<string>();
            foreach (string key in cd.Keys)
                if (key.StartsWith(InnerPrefix, StringComparison.Ordinal)) keys.Add(key);
            foreach (string key in keys)
                if (ReturnInner(p, cd, key) != null) jewels++;
            if (points == 0 && jewels == 0) return;
            log.LogInfo("Umstellung auf " + PluginVersion + ": Cluster-Tab-Punkte erstattet: " + points +
                        ", Juwele aus inneren Cluster-Sockeln zurueck: " + jewels + ".");
            Message(p, "PoV Cluster Jewels " + PluginVersion + ": clusters now grow in the passive tree. " + points +
                       " cluster point(s) refunded" + (jewels > 0 ? ", " + jewels +
                       " cluster jewel(s) from cluster sockets are back in your inventory" : "") + ".");
            dirty = true;
        }

        static void Message(Player p, string text)
        {
            try
            {
                p.Message(MessageHud.MessageType.Center, text, 0, null);
            }
            catch
            {
            }
        }

        static void ScheduleRebuild()
        {
            rebuildPending = true;
            rebuildAt = Time.time + 0.1f;
        }

        // Baut PoV das Baumfenster gerade auf? Dann darf Tree.Nodes nicht veraendert werden: TreeWindow.BuildTree haelt
        // ueber mehrere Frames einen Enumerator auf Tree.Nodes.
        static bool WindowBuilding()
        {
            try
            {
                UnityEngine.Object w = fWindowInstance != null ? fWindowInstance.GetValue(null) as UnityEngine.Object : null;
                if (w == null || pBuilding == null) return false;
                object b = pBuilding.GetValue(w, null);
                return b is bool && (bool)b;
            }
            catch
            {
                return false;
            }
        }

        // Vorgemerkte Knoten im Baumfenster neu zeichnen (PoV: TreeWindow.RebuildNodes, wie bei JewelReveal.RevealChanged):
        // alte Ansichten und Verbindungen der Ids weg, vorhandene Knoten samt Verbindungen neu. Das Fenster bleibt offen.
        static void FlushViews()
        {
            UnityEngine.Object w = fWindowInstance.GetValue(null) as UnityEngine.Object;
            if (w == null)
            {
                pendingViews.Clear();   // kein Fenster: PoV baut es spaeter mit den neuen Knoten
                return;
            }
            if (pBuilding != null)
            {
                object b = pBuilding.GetValue(w, null);
                if (b is bool && (bool)b) return;   // nach dem Aufbau nachziehen
            }
            if (fWindowCraftMode != null)
            {
                object c = fWindowCraftMode.GetValue(w);
                if (c is bool && (bool)c) return;   // Handwerksansicht offen: erst zurueck im Passivbaum
            }
            IDictionary views = fWindowViews.GetValue(w) as IDictionary;
            if (views == null || views.Count == 0)
            {
                pendingViews.Clear();   // noch nichts gebaut: PoV baut spaeter mit den neuen Knoten
                return;
            }
            HashSet<string> ids = new HashSet<string>(pendingViews);
            pendingViews.Clear();
            try
            {
                // Reichweite (Grenze fuers Verschieben und Herauszoomen) neu messen lassen, sonst endet sie am PoV-Baum
                if (fWindowReach != null) fWindowReach.SetValue(w, 0f);
                mRebuildNodes.Invoke(w, new object[] { ids });
                int shown = 0;
                foreach (string id in injected.Keys)
                    if (views.Contains(id)) shown++;
                log.LogInfo("Baumfenster nachgezogen: " + ids.Count + " Ids, Cluster-Knoten sichtbar: " + shown + "/" +
                            injected.Count + ".");
            }
            catch (Exception e)
            {
                WarnOnce("views", "Cluster-Knoten nicht ins Baumfenster gezeichnet, baue es ganz neu: " + Inner(e));
                ScheduleRebuild();
            }
        }

        static bool WindowBuilt()
        {
            try
            {
                object w = fWindowInstance != null ? fWindowInstance.GetValue(null) : null;
                if (w == null) return false;
                if (fWindowBuilt == null) return true;
                object b = fWindowBuilt.GetValue(w);
                return !(b is bool) || (bool)b;
            }
            catch
            {
                return true;
            }
        }

        static bool WindowBusy()
        {
            try
            {
                if (pLifted != null && pLifted.GetValue(null, null) != null) return true;
                UnityEngine.Object w = fWindowInstance != null ? fWindowInstance.GetValue(null) as UnityEngine.Object : null;
                if (w == null) return false;
                if (fWindowCarried != null && fWindowCarried.GetValue(w) != null) return true;
                if (pBuilding != null)
                {
                    object b = pBuilding.GetValue(w, null);
                    if (b is bool && (bool)b) return true;
                }
            }
            catch
            {
            }
            return false;
        }

        void Update()
        {
            // Die Umstellung alter Spielstaende braucht nur die Juwelarten, nicht den Eingriff in den Baum.
            if (!kindsReady) return;
            Player p = Player.m_localPlayer;
            if (p == null)
            {
                lastPlayer = null;
                return;
            }
            if (!ReferenceEquals(p, lastPlayer))
            {
                lastPlayer = p;
                spawnedAt = Time.time;
                migrated = false;
                dirty = true;
            }
            if (!migrated && Time.time - spawnedAt > 3f)
            {
                migrated = true;
                try
                {
                    Migrate(p);
                }
                catch (Exception e)
                {
                    WarnOnce("migrate", "Umstellung alter Cluster-Spielstaende fehlgeschlagen: " + Inner(e));
                }
            }
            if (!treeReady) return;
            if (dirty || Time.time >= nextPoll)
            {
                // Waehrend PoV das Baumfenster aufbaut, Tree.Nodes nicht anfassen (hoechstens 30 s warten)
                bool wait = false;
                if (WindowBuilding())
                {
                    if (buildWaitSince < 0f) buildWaitSince = Time.time;
                    wait = Time.time - buildWaitSince < 30f;
                    if (!wait) WarnOnce("buildwait", "Baumfenster baut seit 30 s; Cluster-Abgleich laeuft trotzdem.");
                }
                else buildWaitSince = -1f;
                if (!wait)
                {
                    dirty = false;
                    nextPoll = Time.time + 1f;
                    try
                    {
                        Sync(p, p.m_customData, pCurrent.GetValue(null, null), "Abgleich");
                    }
                    catch (Exception e)
                    {
                        WarnOnce("sync", "Cluster-Abgleich fehlgeschlagen: " + Inner(e));
                    }
                }
            }
            if (pendingViews.Count > 0)
            {
                try
                {
                    FlushViews();
                }
                catch (Exception e)
                {
                    pendingViews.Clear();
                    WarnOnce("flush", "Baumfenster nicht nachgezogen: " + Inner(e));
                }
            }
            if (rebuildPending && Time.time >= rebuildAt)
            {
                if (WindowBusy())
                {
                    rebuildAt = Time.time + 0.25f;
                }
                else
                {
                    rebuildPending = false;
                    try
                    {
                        mWindowRebuild.Invoke(null, null);
                    }
                    catch (Exception e)
                    {
                        WarnOnce("rebuild", "Passivbaum-Fenster nicht neu aufgebaut: " + Inner(e));
                    }
                }
            }
        }

        // ------------------------------------------------------------------ Harmony

        // Vor Progress.Load des eigenen Spielers: Cluster-Knoten einsetzen, sonst verwirft PoV sie beim Laden.
        static void LoadPrefix(object __instance)
        {
            if (!treeReady) return;
            try
            {
                Player p = pOwner.GetValue(__instance, null) as Player;
                if (p == null || p != Player.m_localPlayer) return;
                IDictionary nodes = TreeNodes();
                if (nodes == null) return;
                if (nodes.Count == 0) mBuild.Invoke(null, null);
                Sync(p, p.m_customData, null, "Laden");
            }
            catch (Exception e)
            {
                WarnOnce("load", "Cluster-Knoten vor dem Laden nicht eingesetzt (PoV erstattet dann ihre Punkte): " + Inner(e));
            }
        }

        // Wer darf in welchen Sockel? null = PoV entscheidet allein, sonst die Meldung fuer den Spieler.
        // Cluster-Sockel nehmen nur Cluster-Juwele; Cluster-Juwele passen nur in Cluster-Sockel (nicht in PoVs Sockel und
        // nicht in die inneren Ring-Sockel).
        internal static string RefusePlace(string socketId, bool cluster)
        {
            bool anchor = socketId != null && anchorSet.Contains(socketId);
            if (anchor && !cluster) return MsgAnchorOnly;
            if (!anchor && cluster) return MsgClusterOnly;
            return null;
        }

        static bool PlacePrefix(object __instance, object __0, ref bool __result)
        {
            try
            {
                if (__0 == null || !kindsReady) return true;
                if (Convert.ToInt32(fNodeSize.GetValue(__0)) != SocketSize) return true;
                if (treeReady) RefreshAnchors();
                string id = fNodeId.GetValue(__0) as string;
                if (id == null) return true;
                object gem = fWindowCarried != null ? fWindowCarried.GetValue(__instance) : null;
                if (gem == null && mBagCursor != null)
                {
                    ItemDrop.ItemData item = mBagCursor.Invoke(__instance, null) as ItemDrop.ItemData;
                    if (item != null) gem = GemOf(item);
                }
                if (gem == null) return true;
                object kind = fGemKind.GetValue(gem);
                string kid = kind != null ? fKindId.GetValue(kind) as string : null;
                string refuse = RefusePlace(id, kid != null && kindByPrefab.ContainsKey(kid));
                if (refuse == null) return true;
                // Nicht vergebene Sockel lehnt PoV selbst ab (mit eigener Meldung)
                object pr = pCurrent.GetValue(null, null);
                object alloc = pr != null ? mIsAllocated.Invoke(pr, new object[] { id }) : null;
                if (!(alloc is bool) || !(bool)alloc) return true;
                if (Player.m_localPlayer != null) Message(Player.m_localPlayer, refuse);
                __result = true;
                return false;
            }
            catch (Exception e)
            {
                WarnOnce("place", "Pruefung beim Einsetzen fehlgeschlagen, PoV entscheidet allein: " + Inner(e));
                return true;
            }
        }

        static void SetGemPostfix()
        {
            dirty = true;
        }

        static void TerminalPostfix()
        {
            new Terminal.ConsoleCommand("cluster_give",
                "[small|medium|large|all] [fire|frost|lightning|steel|fletching|bulwark|venom|sorcery|warband|runeward|" +
                "fleetfoot|banners|all] [count] - PoV Cluster Jewels zum Testen",
                new Terminal.ConsoleEvent(GiveCommand), true, false, false, false, false, false, null, false, false, false);
        }

        static void GiveCommand(Terminal.ConsoleEventArgs args)
        {
            Player p = Player.m_localPlayer;
            if (p == null) return;
            string size = args.Args.Length > 1 ? args.Args[1] : "all";
            string theme = args.Args.Length > 2 ? args.Args[2] : "all";
            int count = 1;
            if (args.Args.Length > 3 && (!int.TryParse(args.Args[3], out count) || count < 1)) count = 1;
            if (count > 20) count = 20;
            int given = 0;
            foreach (KindDef k in kinds)
            {
                if (!Match(size, SizeNames[k.Size]) || !Match(theme, k.Theme.Title)) continue;
                for (int i = 0; i < count; i++)
                {
                    string raw = k.PrefabId;
                    if (cfgRollDrops == null || cfgRollDrops.Value)
                    {
                        Dictionary<string, string> d = new Dictionary<string, string>();
                        lock (dropRng) d[RollKey] = RollCode(NewPicks(k.Theme, null, dropRng, -1));
                        raw += "|" + Pack(d);
                    }
                    object gem = mGemParse.Invoke(null, new object[] { raw });
                    if (gem == null) continue;
                    mGive.Invoke(null, new object[] { p, gem });
                    given++;
                }
            }
            if (args.Context != null) args.Context.AddString("PoV Cluster Jewels: " + given + " jewel(s) given.");
        }

        static bool Match(string want, string value)
        {
            return want == "all" || value.StartsWith(want, StringComparison.OrdinalIgnoreCase);
        }

        // ------------------------------------------------------------------ Runic Anvil, Tooltip, Drops (seit 2.1.0)

        // PoV-Stellen fuer Amboss, Tooltip und Drops. Fehlt etwas, bleibt nur der betroffene Teil aus (Warnung im Log).
        internal static void ResolveRolls()
        {
            tCraft = AccessTools.TypeByName("PassiveTree.RunicCraft.Craft");
            if (tCraft != null)
            {
                tPlan = AccessTools.Inner(tCraft, "Plan");
                tOutcome = AccessTools.Inner(tCraft, "Outcome");
            }
            if (tPlan != null)
            {
                fPlanItem = AccessTools.Field(tPlan, "Item");
                fPlanMods = AccessTools.Field(tPlan, "Mods");
                fPlanMain = AccessTools.Field(tPlan, "Main");
                fPlanAlloys = AccessTools.Field(tPlan, "Alloys");
                fPlanThreeKnots = AccessTools.Field(tPlan, "ThreeKnots");
                fPlanNorns = AccessTools.Field(tPlan, "Norns");
                fPlanDepths = AccessTools.Field(tPlan, "Depths");
                fPlanMemory = AccessTools.Field(tPlan, "Memory");
                fPlanEcho = AccessTools.Field(tPlan, "Echo");
                fPlanDelay = AccessTools.Field(tPlan, "Delay");
                fPlanDust = AccessTools.Field(tPlan, "Dust");
                fPlanTitle = AccessTools.Field(tPlan, "Title");
                fPlanRisk = AccessTools.Field(tPlan, "Risk");
            }
            if (tOutcome != null)
            {
                fOutDone = AccessTools.Field(tOutcome, "Done");
                fOutWhy = AccessTools.Field(tOutcome, "Why");
                fOutKept = AccessTools.Field(tOutcome, "Kept");
                fOutSuccess = AccessTools.Field(tOutcome, "Success");
                fOutLine = AccessTools.Field(tOutcome, "Line");
            }
            Type tLock = AccessTools.TypeByName("PassiveTree.Loot.ItemLock");
            if (tLock != null)
            {
                mLockIs = AccessTools.Method(tLock, "Is", new[] { typeof(ItemDrop.ItemData) });
                mLockWhy = AccessTools.Method(tLock, "Why", new[] { typeof(ItemDrop.ItemData) });
            }
            Type tIdentify = AccessTools.TypeByName("PassiveTree.Identify");
            if (tIdentify != null) mUnidentified = AccessTools.Method(tIdentify, "Unidentified", new[] { typeof(ItemDrop.ItemData) });
            Type tStatText = AccessTools.TypeByName("PassiveTree.StatText");
            if (tStatText != null && tMod != null) mDescribeMod = AccessTools.Method(tStatText, "DescribeMod", new[] { tMod });
            Type tTip = AccessTools.TypeByName("PassiveTree.UI.ItemTooltip");
            if (tTip != null)
            {
                tTipAffix = AccessTools.Inner(tTip, "Affix");
                Type tModel = AccessTools.Inner(tTip, "Model");
                if (tModel != null) fModelAffixes = AccessTools.Field(tModel, "Affixes");
            }
            if (tTipAffix != null)
            {
                fTipName = AccessTools.Field(tTipAffix, "Name");
                fTipEffect = AccessTools.Field(tTipAffix, "Effect");
                fTipKind = AccessTools.Field(tTipAffix, "Kind");
                fTipTint = AccessTools.Field(tTipAffix, "Tint");
                fTipAccent = AccessTools.Field(tTipAffix, "Accent");
                fTipWarn = AccessTools.Field(tTipAffix, "Warn");
            }
        }

        internal static bool AnvilReady()
        {
            return fPlanItem != null && fPlanMods != null && fPlanMain != null && fPlanAlloys != null && fPlanThreeKnots != null &&
                   fPlanNorns != null && fPlanDepths != null && fPlanMemory != null && fPlanEcho != null && fPlanDelay != null &&
                   fPlanDust != null && fPlanTitle != null && fOutDone != null && fOutWhy != null && fOutKept != null &&
                   fOutSuccess != null && fOutLine != null;
        }

        static void PatchRolls(Harmony h)
        {
            ResolveRolls();
            List<string> parts = new List<string>();
            if (AnvilReady())
            {
                MethodInfo validate = AccessTools.Method(tCraft, "Validate", new[] { tPlan, typeof(int) });
                MethodInfo prepare = AccessTools.Method(tCraft, "Prepare");
                MethodInfo apply = AccessTools.Method(tCraft, "Apply");
                // Erst Apply und Validate: ohne sie wuerde der Amboss ein Cluster-Juwel wie ein Unique behandeln
                if (Patch(h, apply, "ApplyPrefix", null, "Cluster-Juwele am Runic Anvil wuerfeln") &&
                    Patch(h, validate, "ValidatePrefix", null, "Cluster-Juwele am Runic Anvil zulassen"))
                {
                    parts.Add("Runic Anvil");
                    if (!Patch(h, prepare, null, "PreparePostfix", "Kosten und Titel am Runic Anvil"))
                        log.LogWarning("Ohne Craft.Prepare zeigt der Amboss bei Cluster-Juwelen PoVs Standardpreis (30 Azurite Dust).");
                }
            }
            else log.LogWarning("Path of Valheiman hat die Stellen des Runic Anvil (Craft.Plan/Outcome) nicht mehr: Cluster-Juwele " +
                                "lassen sich dort nicht wuerfeln.");
            if (tTipAffix != null && fModelAffixes != null && fTipName != null &&
                Patch(h, AccessTools.Method(AccessTools.TypeByName("PassiveTree.UI.ItemTooltip"), "Build", new[] { typeof(ItemDrop.ItemData) }),
                      null, "TooltipPostfix", "kleine Passive im Tooltip"))
                parts.Add("Tooltip");
            Type tDrops = AccessTools.TypeByName("PassiveTree.Loot.LootDrops");
            if (tDrops != null && Patch(h, AccessTools.Method(tDrops, "Materialize"), null, "MaterializePostfix",
                                        "gewuerfelte Drops"))
                parts.Add("Drops");
            log.LogInfo("Kleine Passive wuerfeln: " + (parts.Count > 0 ? string.Join(", ", parts.ToArray()) : "aus") +
                        (mDescribeMod == null ? " (Tooltip-Text ohne PoVs StatText)" : "") + ".");
        }

        // Sperren fuer Cluster-Juwele: unidentifiziert, PoV ItemLock (pt.corrupt, pt.reflected), eigene Schluessel von
        // Divine Orb und Mirror Well (deren Validate-Postfixe laufen ohnehin; dies gilt auch ohne sie).
        internal static string LockWhy(ItemDrop.ItemData item)
        {
            Dictionary<string, string> cd = item.m_customData;
            if (cd != null)
            {
                if (cd.ContainsKey("senfdeckel.well.pending")) return MsgPending;
                if (cd.ContainsKey("senfdeckel.corrupted") || cd.ContainsKey("pt.corrupt")) return MsgCorrupted;
                if (cd.ContainsKey("senfdeckel.mirrored") || cd.ContainsKey("senfdeckel.reflected")) return MsgMirrored;
            }
            try
            {
                if (mLockIs != null && mLockWhy != null && (bool)mLockIs.Invoke(null, new object[] { item }))
                    return (mLockWhy.Invoke(null, new object[] { item }) as string) ?? MsgMirrored;
            }
            catch (Exception e)
            {
                WarnOnce("itemlock", "PoV ItemLock nicht lesbar: " + Inner(e));
            }
            if (cd != null && cd.ContainsKey("pt.reflected")) return MsgMirrored;
            return null;
        }

        internal static bool IsUnidentified(ItemDrop.ItemData item)
        {
            try
            {
                if (mUnidentified != null) return (bool)mUnidentified.Invoke(null, new object[] { item });
            }
            catch (Exception e)
            {
                WarnOnce("identify", "PoV Identify nicht lesbar: " + Inner(e));
            }
            return item.m_customData != null && item.m_customData.ContainsKey("pt.unid");
        }

        static bool Flag(FieldInfo f, object o)
        {
            object v = f.GetValue(o);
            return v is bool && (bool)v;
        }

        // Grund, warum der Amboss dieses Cluster-Juwel nicht wuerfelt (null = geht).
        internal static string AnvilWhy(object p, ItemDrop.ItemData item, int slots)
        {
            if (IsUnidentified(item)) return MsgUnidentified;
            string locked = LockWhy(item);
            if (locked != null) return locked;
            IList mods = fPlanMods.GetValue(p) as IList;
            if (mods != null && mods.Count > 0)
            {
                HashSet<string> seen = new HashSet<string>();
                foreach (object m in mods)
                    if (!seen.Add(m as string ?? "")) return MsgDuplicate;
                if (mods.Count > slots) return MsgSlots;
            }
            IList alloys = fPlanAlloys.GetValue(p) as IList;
            bool other = fPlanMain.GetValue(p) != null || (alloys != null && alloys.Count > 0) || Flag(fPlanThreeKnots, p) ||
                         Flag(fPlanNorns, p) || Flag(fPlanDepths, p) || Flag(fPlanEcho, p) || Flag(fPlanDelay, p);
            bool memory = Flag(fPlanMemory, p);
            if (!cfgMemory.Value && (other || memory)) return MsgNoGlyphs;
            if (other) return MsgOnlyMemory;
            return null;
        }

        internal static int CostOf(KindDef k)
        {
            return Mathf.Max(0, cfgCost[k.Size].Value);
        }

        static bool ValidatePrefix(object p, int slots, ref string __result)
        {
            try
            {
                if (!cfgReroll.Value || p == null) return true;
                ItemDrop.ItemData item = fPlanItem.GetValue(p) as ItemDrop.ItemData;
                if (KindOfItem(item) == null) return true;
                __result = AnvilWhy(p, item, slots);
                return false;
            }
            catch (Exception e)
            {
                WarnOnce("validate", "Amboss-Pruefung fuer Cluster-Juwele fehlgeschlagen: " + Inner(e));
                return true;
            }
        }

        // Kosten: eigener Preis je Groesse statt PoVs 30 Azurite Dust; was Glyphen dazulegen (Memory), bleibt dazu.
        static void PreparePostfix(ItemDrop.ItemData item, object __result)
        {
            try
            {
                if (!cfgReroll.Value || __result == null) return;
                KindDef k = KindOfItem(item);
                if (k == null) return;
                int glyphs = Mathf.Max(0, (int)fPlanDust.GetValue(__result) - PovBaseDust);
                fPlanDust.SetValue(__result, CostOf(k) + glyphs);
                if (fPlanRisk != null) fPlanRisk.SetValue(__result, true);
                fPlanTitle.SetValue(__result, AnvilTitle(k, item, Flag(fPlanMemory, __result) && cfgMemory.Value));
            }
            catch (Exception e)
            {
                WarnOnce("prepare", "Amboss-Anzeige fuer Cluster-Juwele fehlgeschlagen: " + Inner(e));
            }
        }

        internal static string AnvilTitle(KindDef k, ItemDrop.ItemData item, bool memory)
        {
            Passive[] now = PicksOf(k, item.m_customData);
            string head = memory ? "Reroll one small passive, the Glyph of Memory keeps the other"
                                 : "Reroll both small passives";
            return head + " (now: " + now[0].Name + ", " + now[1].Name + ")";
        }

        // Neu wuerfeln statt PoVs Schmieden. Commit hat schon bezahlt und gibt die Kopie (it) danach ans echte Item weiter.
        static bool ApplyPrefix(object p, ItemDrop.ItemData it, System.Random rng, ref object __result)
        {
            KindDef k;
            try
            {
                if (!cfgReroll.Value) return true;
                k = KindOfItem(it);
                if (k == null) return true;
            }
            catch (Exception e)
            {
                WarnOnce("apply-kind", "Amboss: Juwelart nicht lesbar: " + Inner(e));
                return true;
            }
            object o = Activator.CreateInstance(tOutcome);
            try
            {
                string why = LockWhy(it);
                if (why != null)
                {
                    fOutWhy.SetValue(o, why);
                    __result = o;
                    return false;
                }
                bool memory = p != null && Flag(fPlanMemory, p) && cfgMemory.Value;
                if (it.m_customData == null) it.m_customData = new Dictionary<string, string>();
                Passive[] next = Reroll(k, it.m_customData, rng ?? new System.Random(), memory);
                fOutDone.SetValue(o, true);
                fOutSuccess.SetValue(o, true);
                fOutKept.SetValue(o, true);
                fOutLine.SetValue(o, "New small passives: " + next[0].Name + ", " + next[1].Name);
                log.LogInfo("Runic Anvil: " + k.ItemName + " -> " + RollCode(next) + (memory ? " (Glyph of Memory)" : ""));
            }
            catch (Exception e)
            {
                log.LogWarning("Runic Anvil: Cluster-Juwel nicht gewuerfelt: " + Inner(e));
                fOutDone.SetValue(o, false);
                fOutWhy.SetValue(o, MsgFailed);
            }
            __result = o;
            return false;
        }

        // Tooltip: die kleinen Passive mit Anzahl im Ring, in eigener Farbe.
        static void TooltipPostfix(ItemDrop.ItemData item, object __result)
        {
            try
            {
                if (__result == null) return;
                KindDef k = KindOfItem(item);
                if (k == null || IsUnidentified(item)) return;
                IList list = fModelAffixes.GetValue(__result) as IList;
                if (list == null) return;
                foreach (string line in TooltipLines(k, item.m_customData)) list.Add(TipRow(line));
            }
            catch (Exception e)
            {
                WarnOnce("tooltip", "Tooltip der Cluster-Juwele fehlgeschlagen: " + Inner(e));
            }
        }

        internal static List<string> TooltipLines(KindDef k, IDictionary<string, string> cd)
        {
            Passive[] picks = PicksOf(k, cd);
            int[] counts = SmallCounts(k.Size);
            List<string> lines = new List<string>();
            for (int i = 0; i < 2; i++)
                lines.Add("<color=" + SmallHex + ">" + counts[i] + "x " + Describe(picks[i]) + "</color>");
            return lines;
        }

        // Text einer Zeile wie im Passivbaum (PoV StatText.DescribeMod), sonst der Name.
        internal static string Describe(Passive pa)
        {
            if (mDescribeMod != null && mParseRow != null)
            {
                try
                {
                    object[] args = { ApiRow(pa.Row), null, null };
                    object ok = mParseRow.Invoke(null, args);
                    if (ok is bool && (bool)ok && args[1] != null)
                    {
                        string s = mDescribeMod.Invoke(null, new[] { args[1] }) as string;
                        if (!string.IsNullOrEmpty(s)) return s;
                    }
                }
                catch (Exception e)
                {
                    WarnOnce("describe", "PoV StatText.DescribeMod nicht nutzbar: " + Inner(e));
                }
            }
            return pa.Name;
        }

        static object TipRow(string name)
        {
            Color col;
            ColorUtility.TryParseHtmlString(SmallHex, out col);
            object row = Activator.CreateInstance(tTipAffix);
            fTipName.SetValue(row, name);
            if (fTipEffect != null) fTipEffect.SetValue(row, "");
            if (fTipKind != null) fTipKind.SetValue(row, "C");
            if (fTipTint != null) fTipTint.SetValue(row, col);
            if (fTipAccent != null) fTipAccent.SetValue(row, col);
            if (fTipWarn != null) fTipWarn.SetValue(row, true);
            return row;
        }

        // Neu erzeugte Beute: Cluster-Juwele ohne Wurf bekommen einen.
        static void MaterializePostfix(List<ItemDrop.ItemData> __result)
        {
            try
            {
                if (__result == null || !cfgRollDrops.Value) return;
                foreach (ItemDrop.ItemData it in __result) RollFresh(it);
            }
            catch (Exception e)
            {
                WarnOnce("drops", "Wurf fuer neue Cluster-Juwele fehlgeschlagen: " + Inner(e));
            }
        }

        internal static bool RollFresh(ItemDrop.ItemData it)
        {
            KindDef k = KindOfItem(it);
            if (k == null) return false;
            if (it.m_customData == null) it.m_customData = new Dictionary<string, string>();
            if (it.m_customData.ContainsKey(RollKey)) return false;
            lock (dropRng) it.m_customData[RollKey] = RollCode(NewPicks(k.Theme, null, dropRng, -1));
            return true;
        }
    }
}
