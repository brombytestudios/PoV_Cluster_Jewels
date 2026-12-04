// Offline-Pruefung der Cluster im Passivbaum (PoV Cluster Jewels 1.2.0 bis 1.3.0) unter .NET Framework statt Unity-Mono.
// Seit 1.2.1 auch: die PoV-Stellen fuer TreeWindow.RebuildNodes werden gefunden, und Sync merkt genau die alten und
// neuen Knoten-Ids zum Nachzeichnen vor (FlushViews selbst braucht ein echtes Fenster und laeuft nur im Spiel).
// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:TreeTest.exe /r:<BepInEx\core>\0Harmony.dll /r:<BepInEx\core>\BepInEx.dll
//       /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll /r:<Managed>\assembly_valheim.dll TreeTest.cs
//   (assembly_valheim hat eigene globale Typen Console und Version: hier immer System.Console schreiben.)
// Seit 1.3.0 zusaetzlich RollTests (wie TreeTest7 fuer 2.1.0): Pools, Wurf, Ring mit Wurf, Runic Anvil, Tooltip, Drops.
// Aufruf: TreeTest.exe "<BepInEx\core>;<valheim_server_Data\Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVClusterJewels.dll>
// Ablauf: PoV-Baum bauen (Tree.Build), Lage pruefen (RefreshOuter/CheckLayout), Large Fire in c3_0_5 und Small Frost
// in c3_3_5 einsetzen (Sync), c3_0_5 auf Medium Steel tauschen, alles entfernen. Prueft Knotenzahl, Verbindungen,
// Boegen, Werte (Mods) und baseMods; gibt am Ende "OK" oder die Fehler aus.
// Grenze: Kein Spiel, kein Spieler, kein Fenster (Laden, Juwelrueckgabe, Fensterneuaufbau zeigt nur ein Spieltest).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

static class TreeTest
{
    static string[] dirs;
    static readonly List<string> errors = new List<string>();
    static readonly List<string> warnings = new List<string>();
    static readonly List<string> infos = new List<string>();
    const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const BindingFlags I = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    static int Main(string[] a)
    {
        dirs = a[0].Split(';');
        AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
        {
            string n = new AssemblyName(e.Name).Name + ".dll";
            foreach (string d in dirs)
            {
                string p = Path.Combine(d, n);
                if (File.Exists(p)) return Assembly.LoadFrom(p);
            }
            return null;
        };
        try { return Run(a[1], a[2]); }
        catch (Exception e) { System.Console.WriteLine("FEHLER " + e); return 2; }
    }

    static void Check(bool ok, string what)
    {
        System.Console.WriteLine((ok ? "  ok   " : "  FAIL ") + what);
        if (!ok) errors.Add(what);
    }

    static int Run(string povPath, string ourPath)
    {
        Assembly pov = Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        Type plug = our.GetType("Senfdeckel.PoVClusterJewels.PoVClusterJewelsPlugin", true);
        Type tTree = pov.GetType("PassiveTree.Tree", true);
        Type tNode = pov.GetType("PassiveTree.Node", true);

        ManualLogSource src = new ManualLogSource("Test");
        src.LogEvent += (s, e) =>
        {
            System.Console.WriteLine("[" + e.Level + "] " + e.Data);
            if (e.Level == LogLevel.Warning || e.Level == LogLevel.Error) warnings.Add(e.Data.ToString());
            else infos.Add(e.Data.ToString());
        };
        plug.GetField("log", S).SetValue(null, src);
        string cfgPath = Path.Combine(Path.GetTempPath(), "sfcj-treetest.cfg");
        if (File.Exists(cfgPath)) File.Delete(cfgPath);
        ConfigFile cfg = new ConfigFile(cfgPath, false);
        plug.GetField("cfgOuter", S).SetValue(null, cfg.Bind("Tree", "Outer sockets", "", "test"));
        plug.GetField("cfgRollDrops", S).SetValue(null, cfg.Bind("Drops", "Rolled small passives", true, "test"));
        plug.GetField("cfgReroll", S).SetValue(null, cfg.Bind("Anvil", "Reroll small passives", true, "test"));
        ConfigEntry<bool> cfgMemory = cfg.Bind("Anvil", "Glyph of Memory", true, "test");
        plug.GetField("cfgMemory", S).SetValue(null, cfgMemory);
        ConfigEntry<int>[] cfgCost = (ConfigEntry<int>[])plug.GetField("cfgCost", S).GetValue(null);
        cfgCost[0] = cfg.Bind("Anvil", "Small cost", 10, "test");
        cfgCost[1] = cfg.Bind("Anvil", "Medium cost", 20, "test");
        cfgCost[2] = cfg.Bind("Anvil", "Large cost", 30, "test");
        Check((string)plug.GetField("PluginVersion", S).GetValue(null) == "1.3.0", "Version 1.3.0");
        plug.GetMethod("BuildContent", S).Invoke(null, null);
        // ResolveJewels selbst laeuft hier nicht (es beruehrt Player); die Baumteile davon von Hand:
        plug.GetField("tJewels", S).SetValue(null, pov.GetType("PassiveTree.Jewels", true));
        plug.GetField("tProgress", S).SetValue(null, pov.GetType("PassiveTree.Progress", true));
        plug.GetField("tTree", S).SetValue(null, tTree);
        plug.GetField("tNode", S).SetValue(null, tNode);
        Type tWin = pov.GetType("PassiveTree.UI.TreeWindow", true);
        plug.GetField("tWindow", S).SetValue(null, tWin);
        plug.GetField("fWindowInstance", S).SetValue(null, tWin.GetField("Instance", S));
        plug.GetField("fTreeNodes", S).SetValue(null, tTree.GetField("Nodes", S));
        foreach (string f in new[] { "Id", "Size", "Pos", "Name" })
            plug.GetField("fNode" + f, S).SetValue(null, tNode.GetField(f, I));
        Check((bool)plug.GetMethod("ResolveTree", S).Invoke(null, null), "ResolveTree");
        // 1.2.1: Ansichten ueber TreeWindow.RebuildNodes nachziehen, Reichweite neu messen
        foreach (string f in new[] { "mRebuildNodes", "fWindowViews", "fWindowCraftMode", "fWindowReach", "pBuilding" })
            Check(plug.GetField(f, S).GetValue(null) != null, "PoV-Stelle gefunden: " + f);
        HashSet<string> pending = (HashSet<string>)plug.GetField("pendingViews", S).GetValue(null);
        Func<int, string, bool> pendingIs = (n, what) =>
        {
            bool ok = pending.Count == n;
            Check(ok, "Ansichten vorgemerkt: " + what + " (" + pending.Count + ")");
            pending.Clear();
            return ok;
        };
        infos.Clear();
        plug.GetMethod("ValidateRows", S).Invoke(null, null);
        Check(infos.Exists(s => s == "Cluster-Wertzeilen geprueft: 92, ungueltig: 0."), "Wertzeilen gegen PoV 6.0.16: 54 Notable + 38 Pool, alle gueltig");

        IDictionary nodes = (IDictionary)tTree.GetField("Nodes", S).GetValue(null);
        tTree.GetMethod("Build", S, null, Type.EmptyTypes, null).Invoke(null, null);
        int baseCount = nodes.Count;
        System.Console.WriteLine("PoV-Baum gebaut: " + baseCount + " Knoten");
        Check(baseCount > 4000, "PoV-Baum hat > 4000 Knoten");

        FieldInfo fLinks = tNode.GetField("Links", I);
        FieldInfo fMods = tNode.GetField("Mods", I);
        FieldInfo fPos = tNode.GetField("Pos", I);
        FieldInfo fIcon = tNode.GetField("Icon", I);
        FieldInfo fSize = tNode.GetField("Size", I);
        IDictionary curves = (IDictionary)tTree.GetField("LinkCurve", S).GetValue(null);
        IDictionary baseMods = (IDictionary)tTree.GetField("baseMods", S).GetValue(null);
        Func<string, int> linksOf = id => ((IList)fLinks.GetValue(nodes[id])).Count;
        int sock0Links = linksOf("c3_0_5"), sock3Links = linksOf("c3_3_5");

        MethodInfo sync = plug.GetMethod("Sync", S);
        IDictionary injected = (IDictionary)plug.GetField("injected", S).GetValue(null);
        Dictionary<string, string> cd = new Dictionary<string, string>();

        System.Console.WriteLine("--- Large Fire in c3_0_5, Small Frost in c3_3_5");
        cd["pt.jewel.c3_0_5"] = "SF_ClusterJewel_LargeFire";
        cd["pt.jewel.c3_3_5"] = "SF_ClusterJewel_SmallFrost";
        cd["pt.jewel.c3_1_5"] = "Ruby";   // normales PoV-Juwel: kein Cluster
        sync.Invoke(null, new object[] { null, cd, null, "Test 1" });
        Check(nodes.Count == baseCount + 12 + 3, "15 Knoten eingesetzt (" + (nodes.Count - baseCount) + ")");
        Check(pending.Contains("sfc-c3_0_5-LFi-0") && pending.Contains("sfc-c3_3_5-SFr-2"), "neue Ids vorgemerkt");
        pendingIs(15, "15 neue");
        Check(!(bool)plug.GetField("rebuildPending", S).GetValue(null), "kein ganzer Fensterneuaufbau (1.2.0-Weg)");
        Check(injected.Count == 15, "injected = 15");
        string e0 = "sfc-c3_0_5-LFi-0";
        Check(nodes.Contains(e0) && ((IList)fLinks.GetValue(nodes[e0])).Contains("c3_0_5"), "Large-Eingang mit Sockel verbunden");
        Check(((IList)fLinks.GetValue(nodes["c3_0_5"])).Contains(e0), "Sockel kennt Large-Eingang");
        Check(linksOf("c3_0_5") == sock0Links + 1, "Sockel c3_0_5 hat genau eine Verbindung mehr");
        int ringLinks = 0;
        foreach (DictionaryEntry de in nodes) if (((string)de.Key).StartsWith("sfc-c3_0_5-LFi-")) ringLinks += ((IList)fLinks.GetValue(de.Value)).Count;
        Check(ringLinks == 12 * 2 + 1, "Large-Ring: 12 Knoten x 2 Nachbarn + Sockel (" + ringLinks + ")");
        int ourCurves = 0;
        foreach (object k in curves.Keys) if (((string)k).Contains("sfc-")) ourCurves++;
        Check(ourCurves == 12 + 3, "Boegen: 12 (Large) + 3 (Small) (" + ourCurves + ")");
        int sockets = 0, withMods = 0, withIcon = 0, inBase = 0;
        float minR = float.MaxValue;
        foreach (DictionaryEntry de in nodes)
        {
            if (!((string)de.Key).StartsWith("sfc-")) continue;
            if (Convert.ToInt32(fSize.GetValue(de.Value)) == 7) sockets++;
            else
            {
                if (((IList)fMods.GetValue(de.Value)).Count > 0) withMods++;
                if (!string.IsNullOrEmpty(fIcon.GetValue(de.Value) as string)) withIcon++;
            }
            if (baseMods.Contains(de.Key)) inBase++;
            Vector2 p = (Vector2)fPos.GetValue(de.Value);
            minR = Math.Min(minR, (float)Math.Sqrt(p.x * p.x + p.y * p.y));
        }
        Check(sockets == 2, "2 innere Juwelsockel (Large)");
        Check(withMods == 13, "13 Passive/Notables mit Werten (" + withMods + ")");
        Check(withIcon == 13, "13 Passive/Notables mit Symbol (" + withIcon + ")");
        Check(inBase == 15, "15 Eintraege in Tree.baseMods (" + inBase + ")");
        Check(minR > 4489f, "alle Cluster-Knoten ausserhalb des PoV-Baums (min r = " + Math.Round(minR) + ")");
        object notable = nodes["sfc-c3_0_5-LFi-2"];
        System.Console.WriteLine("  Notable 2: " + tNode.GetField("Name", I).GetValue(notable) + ", Mods " + ((IList)fMods.GetValue(notable)).Count);
        try { System.Console.WriteLine("  Beschreibung: " + tNode.GetProperty("Description", I).GetValue(notable, null)); }
        catch (Exception ex) { System.Console.WriteLine("  (Beschreibung offline nicht lesbar: " + ex.GetBaseException().GetType().Name + ")"); }

        System.Console.WriteLine("--- zweiter Abgleich ohne Aenderung");
        sync.Invoke(null, new object[] { null, cd, null, "Test 2" });
        Check(nodes.Count == baseCount + 15, "unveraendert 15 Knoten");
        pendingIs(0, "keine ohne Aenderung");

        System.Console.WriteLine("--- c3_0_5 auf Medium Steel tauschen");
        cd["pt.jewel.c3_0_5"] = "SF_ClusterJewel_MediumSteel";
        sync.Invoke(null, new object[] { null, cd, null, "Test 3" });
        Check(nodes.Count == baseCount + 6 + 3, "9 Knoten (" + (nodes.Count - baseCount) + ")");
        Check(!nodes.Contains(e0) && nodes.Contains("sfc-c3_0_5-MSt-0"), "Large-Knoten weg, Medium da");
        Check(linksOf("c3_0_5") == sock0Links + 1, "Sockel c3_0_5 wieder genau eine Verbindung mehr");
        Check(!baseMods.Contains(e0), "baseMods ohne alte Large-Eintraege");
        Check(pending.Contains(e0) && pending.Contains("sfc-c3_0_5-MSt-0"), "alte und neue Ids vorgemerkt");
        pendingIs(12 + 6 + 3, "12 alte Large + 6 Medium + 3 Small");

        System.Console.WriteLine("--- Baum neu gebaut (wie TreeSync/RebuildTree), gleicher Stand");
        nodes.Clear();
        tTree.GetMethod("Build", S, null, Type.EmptyTypes, null).Invoke(null, null);
        sync.Invoke(null, new object[] { null, cd, null, "Test 4" });
        Check(nodes.Count == baseCount + 9, "nach Neubau wieder 9 Knoten (" + (nodes.Count - baseCount) + ")");
        pendingIs(9, "9 nach Neubau");

        System.Console.WriteLine("--- alles entfernen");
        cd.Remove("pt.jewel.c3_0_5");
        cd.Remove("pt.jewel.c3_3_5");
        sync.Invoke(null, new object[] { null, cd, null, "Test 5" });
        Check(nodes.Count == baseCount, "Baum wieder ohne Cluster (" + nodes.Count + ")");
        Check(linksOf("c3_0_5") == sock0Links && linksOf("c3_3_5") == sock3Links, "Sockel-Verbindungen wie vorher");
        Check(injected.Count == 0, "injected leer");
        pendingIs(9, "9 entfernte (ihre Ansichten muessen weg)");

        RollTests(pov, our, plug, nodes, sync, cd, pending, baseCount, tNode.GetField("Name", I), fMods, cfgMemory);

        System.Console.WriteLine(errors.Count == 0 ? "OK" : "FEHLER: " + string.Join("; ", errors.ToArray()));
        return errors.Count == 0 ? 0 : 1;
    }

    sealed class RefEq : IEqualityComparer<object>
    {
        public new bool Equals(object a, object b) { return ReferenceEquals(a, b); }
        public int GetHashCode(object o) { return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
    }

    // 1.3.0 (wie 2.1.0): Pools, Wurf, Ring mit Wurf, Amboss (Pruefung, Kosten, Wuerfeln, Sperren), Tooltip-Zeilen, Drops.
    static void RollTests(Assembly pov, Assembly our, Type plug, IDictionary nodes, MethodInfo sync, Dictionary<string, string> cd,
                          HashSet<string> pending, int baseCount, FieldInfo fName, FieldInfo fMods, ConfigEntry<bool> cfgMemory)
    {
        System.Console.WriteLine("--- 2.1.0: Pools der kleinen Passive");
        Type tPassive = our.GetType("Senfdeckel.PoVClusterJewels.Passive", true);
        Type tTheme = our.GetType("Senfdeckel.PoVClusterJewels.Theme", true);
        Type tKindDef = our.GetType("Senfdeckel.PoVClusterJewels.KindDef", true);
        FieldInfo fPaId = tPassive.GetField("Id", I);
        FieldInfo fPaName = tPassive.GetField("Name", I);
        Func<object, string> idOf = pa => (string)fPaId.GetValue(pa);
        Func<Array, string> pair = arr => idOf(arr.GetValue(0)) + "," + idOf(arr.GetValue(1));
        IList themes = (IList)plug.GetField("themes", S).GetValue(null);
        string[][] base20 =
        {
            new[] { "Fire Damage", "Fire Penetration" }, new[] { "Frost Damage", "Frost Penetration" },
            new[] { "Lightning Damage", "Lightning Penetration" }, new[] { "Melee Damage", "Melee Attack Speed" },
            new[] { "Projectile Damage", "Ranged Critical Chance" }, new[] { "Armour", "Life" },
        };
        int ti = 0, poolRows = 0;
        foreach (object t in themes)
        {
            Array pool = (Array)tTheme.GetField("Pool", I).GetValue(t);
            HashSet<string> ids = new HashSet<string>();
            foreach (object pa in pool) ids.Add(idOf(pa));
            poolRows += pool.Length;
            string title = (string)tTheme.GetField("Title", I).GetValue(t);
            Check(pool.Length >= 6 && ids.Count == pool.Length, title + ": " + pool.Length + " Passive im Pool, Ids eindeutig");
            if (ti < base20.Length)
                Check((string)fPaName.GetValue(pool.GetValue(0)) == base20[ti][0] && (string)fPaName.GetValue(pool.GetValue(1)) == base20[ti][1],
                      title + ": Grundwurf = Zeilen von 2.0 (" + base20[ti][0] + ", " + base20[ti][1] + ")");
            ti++;
        }
        Check(themes.Count == 6 && poolRows == 38, "6 Themen, 38 kleine Passive in den Pools (" + themes.Count + "/" + poolRows + ")");

        IList kinds = (IList)plug.GetField("kinds", S).GetValue(null);
        Func<string, object> kindOf = code =>
        {
            foreach (object k in kinds) if ((string)tKindDef.GetField("Code", I).GetValue(k) == code) return k;
            return null;
        };
        object kLFi = kindOf("LFi"), kMFr = kindOf("MFr"), kSSt = kindOf("SSt");
        object themeFi = tKindDef.GetField("Theme", I).GetValue(kLFi);
        Array poolFi = (Array)tTheme.GetField("Pool", I).GetValue(themeFi);
        MethodInfo picksOf = plug.GetMethod("PicksOf", S);
        MethodInfo newPicks = plug.GetMethod("NewPicks", S);
        MethodInfo pack = plug.GetMethod("Pack", S);
        MethodInfo dataOf = plug.GetMethod("DataOf", S);
        MethodInfo smallCounts = plug.GetMethod("SmallCounts", S);
        string rollKey = (string)plug.GetField("RollKey", S).GetValue(null);
        Check(rollKey == "senfdeckel.cluster.roll", "Wurf-Schluessel senfdeckel.cluster.roll");
        Func<int, string> counts = size => { int[] c = (int[])smallCounts.Invoke(null, new object[] { size }); return c[0] + "/" + c[1]; };
        Check(counts(2) == "4/3" && counts(1) == "2/1" && counts(0) == "1/1", "kleine Knoten je Platz: Large 4/3, Medium 2/1, Small 1/1");

        System.Console.WriteLine("--- Wurf lesen");
        Func<object, Dictionary<string, string>, string> picks = (k, d) => pair((Array)picksOf.Invoke(null, new object[] { k, d }));
        Func<string, Dictionary<string, string>> roll = v => { Dictionary<string, string> d = new Dictionary<string, string>(); d[rollKey] = v; return d; };
        Check(picks(kLFi, new Dictionary<string, string>()) == "dmg,pen", "ohne Wurf: Grundwurf (alte Juwele bleiben wie 2.0)");
        Check(picks(kLFi, null) == "dmg,pen", "ohne Item-Daten: Grundwurf");
        Check(picks(kLFi, roll("1:burn,vs")) == "burn,vs", "Wurf 1:burn,vs gelesen");
        warnings.Clear();
        Check(picks(kLFi, roll("1:xx,pen")) == "dmg,pen" && warnings.Count == 1, "unbekannte Id: Grundwurf mit Warnung");
        Check(picks(kLFi, roll("2:burn,vs")) == "dmg,pen", "unbekanntes Format: Grundwurf");
        Check(picks(kLFi, roll("1:burn,burn")) == "dmg,pen", "doppelte Id: Grundwurf");
        Check(picks(kMFr, roll("1:burn,vs")) == "dmg,pen", "Feuer-Wurf an Frost-Juwel: Grundwurf");

        System.Console.WriteLine("--- Neu wuerfeln (je 3000 Wuerfe)");
        object[] oldBase = { poolFi.GetValue(0), poolFi.GetValue(1) };
        Array oldArr = Array.CreateInstance(tPassive, 2);
        oldArr.SetValue(oldBase[0], 0);
        oldArr.SetValue(oldBase[1], 1);
        System.Random rng = new System.Random(42);
        bool distinct = true, changed = true;
        HashSet<string> slot0 = new HashSet<string>(), slot1 = new HashSet<string>(), pairs = new HashSet<string>();
        for (int i = 0; i < 3000; i++)
        {
            Array n = (Array)newPicks.Invoke(null, new object[] { themeFi, oldArr, rng, -1 });
            string a = idOf(n.GetValue(0)), b = idOf(n.GetValue(1));
            distinct &= a != b;
            changed &= !((a == "dmg" && b == "pen") || (a == "pen" && b == "dmg"));
            slot0.Add(a);
            slot1.Add(b);
            pairs.Add(a + "," + b);
        }
        Check(distinct && changed, "zwei verschiedene Passive, nie die alten zwei");
        Check(slot0.Count == poolFi.Length && slot1.Count == poolFi.Length, "jedes Passiv kommt auf beiden Plaetzen vor");
        Check(pairs.Count == poolFi.Length * (poolFi.Length - 1) - 2, "alle " + pairs.Count + " geordneten Paare ausser den alten zwei");
        bool keep0 = true, keep1 = true;
        for (int i = 0; i < 3000; i++)
        {
            Array n = (Array)newPicks.Invoke(null, new object[] { themeFi, oldArr, rng, 0 });
            keep0 &= idOf(n.GetValue(0)) == "dmg" && idOf(n.GetValue(1)) != "pen" && idOf(n.GetValue(1)) != "dmg";
            n = (Array)newPicks.Invoke(null, new object[] { themeFi, oldArr, rng, 1 });
            keep1 &= idOf(n.GetValue(1)) == "pen" && idOf(n.GetValue(0)) != "dmg" && idOf(n.GetValue(0)) != "pen";
        }
        Check(keep0 && keep1, "Glyph of Memory: ein Passiv bleibt an seinem Platz, das andere wird ein neues");

        System.Console.WriteLine("--- Item-Daten im Sockel (PoV Jewels.Pack)");
        Dictionary<string, string> data = roll("1:burn,vs");
        data["pt.other"] = "x|y";
        string packed = (string)pack.Invoke(null, new object[] { data });
        Dictionary<string, string> back = (Dictionary<string, string>)dataOf.Invoke(null, new object[] { "SF_ClusterJewel_LargeFire|" + packed });
        Check(back.Count == 2 && back[rollKey] == "1:burn,vs" && back["pt.other"] == "x|y", "Pack/DataOf: Hin und zurueck gleich");
        Check(((Dictionary<string, string>)dataOf.Invoke(null, new object[] { "SF_ClusterJewel_LargeFire" })).Count == 0 &&
              ((Dictionary<string, string>)dataOf.Invoke(null, new object[] { "SF_ClusterJewel_LargeFire|%%kein-base64" })).Count == 0,
              "ohne oder mit kaputten Daten: leer");
        try
        {
            Type tJewels = pov.GetType("PassiveTree.Jewels", true);
            string povPacked = (string)tJewels.GetMethod("Pack", S).Invoke(null, new object[] { data });
            IDictionary povBack = (IDictionary)tJewels.GetMethod("Unpack", S).Invoke(null, new object[] { packed });
            Check(povPacked == packed && (string)povBack[rollKey] == "1:burn,vs", "gleiches Format wie PoVs Jewels.Pack/Unpack");
        }
        catch (Exception e)
        {
            System.Console.WriteLine("  (PoVs Jewels.Pack offline nicht aufrufbar: " + (e.InnerException ?? e).GetType().Name + ")");
        }

        System.Console.WriteLine("--- Ring mit Wurf");
        string jewelKey = "pt.jewel.c3_0_5";
        cd[jewelKey] = "SF_ClusterJewel_LargeFire|" + pack.Invoke(null, new object[] { roll("1:burn,vs") });
        sync.Invoke(null, new object[] { null, cd, null, "Wurf 1" });
        Func<string, string> nameOf = id => nodes.Contains(id) ? (string)fName.GetValue(nodes[id]) : "(fehlt)";
        Check(nodes.Count == baseCount + 12, "Large-Ring eingesetzt (" + (nodes.Count - baseCount) + ")");
        Check(nameOf("sfc-c3_0_5-LFi-0") == "Burning Damage" && nameOf("sfc-c3_0_5-LFi-1") == "Damage against Burning" &&
              nameOf("sfc-c3_0_5-LFi-3") == "Burning Damage" && nameOf("sfc-c3_0_5-LFi-4") == "Damage against Burning" &&
              nameOf("sfc-c3_0_5-LFi-11") == "Burning Damage",
              "kleine Knoten mit Wurf: Burning Damage / Damage against Burning abwechselnd (7 kleine: A B A B A B A)");
        Check(nameOf("sfc-c3_0_5-LFi-2") == "Cinder Crown" && nameOf("sfc-c3_0_5-LFi-6") == "Surtling Edge" &&
              nameOf("sfc-c3_0_5-LFi-10") == "Pyre Hunger", "Notables fest: Cinder Crown, Surtling Edge, Pyre Hunger");
        Check(((IList)fMods.GetValue(nodes["sfc-c3_0_5-LFi-0"])).Count == 1 && ((IList)fMods.GetValue(nodes["sfc-c3_0_5-LFi-1"])).Count == 1,
              "gewuerfelte Knoten tragen ihre Werte");
        pending.Clear();
        sync.Invoke(null, new object[] { null, cd, null, "Wurf 1 erneut" });
        Check(pending.Count == 0, "gleicher Wurf: nichts neu gebaut");
        cd[jewelKey] = "SF_ClusterJewel_LargeFire|" + pack.Invoke(null, new object[] { roll("1:dot,fast") });
        sync.Invoke(null, new object[] { null, cd, null, "Wurf 2" });
        Check(nameOf("sfc-c3_0_5-LFi-0") == "Fire Damage over Time" && nameOf("sfc-c3_0_5-LFi-1") == "Faster Burning" && pending.Count > 0,
              "anderer Wurf, gleiche Art im selben Sockel: Ring neu gebaut");
        cd[jewelKey] = "SF_ClusterJewel_LargeFire";
        sync.Invoke(null, new object[] { null, cd, null, "Grundwurf" });
        Check(nameOf("sfc-c3_0_5-LFi-0") == "Fire Damage" && nameOf("sfc-c3_0_5-LFi-1") == "Fire Penetration",
              "Juwel aus 2.0 ohne Wurf: Fire Damage / Fire Penetration wie bisher");
        cd.Remove(jewelKey);
        sync.Invoke(null, new object[] { null, cd, null, "leer" });
        pending.Clear();

        System.Console.WriteLine("--- Runic Anvil");
        plug.GetMethod("ResolveRolls", S).Invoke(null, null);
        Check((bool)plug.GetMethod("AnvilReady", S).Invoke(null, null), "alle PoV-Stellen des Amboss gefunden (Craft.Plan/Outcome)");
        Check(plug.GetField("fModelAffixes", S).GetValue(null) != null && plug.GetField("tTipAffix", S).GetValue(null) != null,
              "PoV-Stellen des Tooltips gefunden (ItemTooltip.Model.Affixes, Affix)");
        Check(plug.GetField("mLockWhy", S).GetValue(null) == null && plug.GetField("mUnidentified", S).GetValue(null) != null,
              "PoV 6.0.16: Identify.Unidentified gefunden, ItemLock gibt es noch nicht (eigene Schluessel-Pruefung)");
        Dictionary<object, string> prefabs = new Dictionary<object, string>(new RefEq());
        plug.GetField("prefabNameOf", S).SetValue(null, new Func<ItemDrop.ItemData, string>(it =>
        {
            string n;
            return prefabs.TryGetValue(it, out n) ? n : null;
        }));
        Func<string, ItemDrop.ItemData> item = name =>
        {
            ItemDrop.ItemData it = new ItemDrop.ItemData();
            if (it.m_customData == null) it.m_customData = new Dictionary<string, string>();
            prefabs[it] = name;
            return it;
        };
        Type tCraft = pov.GetType("PassiveTree.RunicCraft.Craft", true);
        Type tPlan = tCraft.GetNestedType("Plan", BindingFlags.Public | BindingFlags.NonPublic);
        Type tOutcome = tCraft.GetNestedType("Outcome", BindingFlags.Public | BindingFlags.NonPublic);
        Func<ItemDrop.ItemData, object> newPlan = it =>
        {
            object p = Activator.CreateInstance(tPlan, true);
            tPlan.GetField("Item").SetValue(p, it);
            tPlan.GetField("Dust").SetValue(p, 30);
            return p;
        };
        Action<object, string, object> set = (o, f, v) => o.GetType().GetField(f).SetValue(o, v);
        Func<object, string, object> get = (o, f) => o.GetType().GetField(f).GetValue(o);
        MethodInfo anvilWhy = plug.GetMethod("AnvilWhy", S);
        Func<object, ItemDrop.ItemData, string> why = (p, it) => (string)anvilWhy.Invoke(null, new object[] { p, it, 4 });
        Func<string, string> msg = n => (string)plug.GetField(n, S).GetValue(null);

        ItemDrop.ItemData jw = item("SF_ClusterJewel_LargeFire");
        object plan = newPlan(jw);
        Check(why(plan, jw) == null, "sauberes Cluster-Juwel: zugelassen");
        string[][] locks =
        {
            new[] { "senfdeckel.corrupted", "MsgCorrupted" }, new[] { "senfdeckel.mirrored", "MsgMirrored" },
            new[] { "senfdeckel.reflected", "MsgMirrored" }, new[] { "senfdeckel.well.pending", "MsgPending" },
        };
        foreach (string[] l in locks)
        {
            jw.m_customData[l[0]] = "1";
            Check(why(plan, jw) == msg(l[1]), l[0] + ": \"" + msg(l[1]) + "\"");
            jw.m_customData.Remove(l[0]);
        }
        foreach (string k in new[] { "pt.corrupt", "pt.reflected", "pt.unid" })
        {
            jw.m_customData[k] = "1";
            string w = why(plan, jw);
            Check(w != null, k + ": gesperrt (\"" + w + "\")");
            jw.m_customData.Remove(k);
        }
        set(plan, "ThreeKnots", true);
        Check(why(plan, jw) == msg("MsgOnlyMemory"), "andere Glyphe: \"" + msg("MsgOnlyMemory") + "\"");
        set(plan, "ThreeKnots", false);
        set(plan, "Memory", true);
        Check(why(plan, jw) == null, "Glyph of Memory: zugelassen");
        cfgMemory.Value = false;
        Check(why(plan, jw) == msg("MsgNoGlyphs"), "Memory per Config aus: \"" + msg("MsgNoGlyphs") + "\"");
        cfgMemory.Value = true;
        set(plan, "Memory", false);
        IList planMods = (IList)get(plan, "Mods");
        planMods.Add("PT_Glyph_A");
        planMods.Add("PT_Glyph_A");
        Check(why(plan, jw) != null, "dieselbe Glyphe doppelt: abgelehnt");
        planMods.Clear();
        for (int i = 0; i < 5; i++) planMods.Add("PT_Glyph_" + i);
        Check(why(plan, jw) != null, "mehr Glyphen als Plaetze: abgelehnt");
        planMods.Clear();

        MethodInfo validatePrefix = plug.GetMethod("ValidatePrefix", S);
        object[] vargs = { plan, 4, "PoV" };
        Check(!(bool)validatePrefix.Invoke(null, vargs) && vargs[2] == null, "Validate-Prefix: Cluster-Juwel statt PoVs Unique-Sperre");
        ItemDrop.ItemData ruby = item("Ruby");
        vargs = new object[] { newPlan(ruby), 4, "PoV" };
        Check((bool)validatePrefix.Invoke(null, vargs) && (string)vargs[2] == "PoV", "Validate-Prefix: anderes Item bleibt bei PoV");

        MethodInfo preparePostfix = plug.GetMethod("PreparePostfix", S);
        preparePostfix.Invoke(null, new object[] { jw, plan });
        Check((int)get(plan, "Dust") == 30 && ((string)get(plan, "Title")).Contains("now: Fire Damage, Fire Penetration"),
              "Prepare: Large 30 Azurite Dust, Titel \"" + get(plan, "Title") + "\"");
        ItemDrop.ItemData jm = item("SF_ClusterJewel_MediumFrost");
        object planM = newPlan(jm);
        set(planM, "Dust", 45);
        set(planM, "Memory", true);
        preparePostfix.Invoke(null, new object[] { jm, planM });
        Check((int)get(planM, "Dust") == 35 && ((string)get(planM, "Title")).StartsWith("Reroll one small passive"),
              "Prepare: Medium 20 + 15 fuer die Glyphe, Titel mit Memory");
        ItemDrop.ItemData js = item("SF_ClusterJewel_SmallSteel");
        object planS = newPlan(js);
        preparePostfix.Invoke(null, new object[] { js, planS });
        Check((int)get(planS, "Dust") == 10, "Prepare: Small 10 Azurite Dust");

        MethodInfo applyPrefix = plug.GetMethod("ApplyPrefix", S);
        object[] aargs = { plan, jw, new System.Random(7), null };
        Check(!(bool)applyPrefix.Invoke(null, aargs), "Apply-Prefix: PoVs Schmieden uebersprungen");
        object outcome = aargs[3];
        string rolled;
        jw.m_customData.TryGetValue(rollKey, out rolled);
        Check(outcome != null && (bool)get(outcome, "Done") && (bool)get(outcome, "Success") && (bool)get(outcome, "Kept") &&
              rolled != null && rolled != "1:dmg,pen", "Apply: gewuerfelt (" + rolled + "), Meldung \"" + (outcome != null ? get(outcome, "Line") : null) + "\"");
        bool memKeeps = true;
        for (int i = 0; i < 200; i++)
        {
            ItemDrop.ItemData j2 = item("SF_ClusterJewel_LargeFire");
            object p2 = newPlan(j2);
            set(p2, "Memory", true);
            applyPrefix.Invoke(null, new object[] { p2, j2, new System.Random(i), null });
            string[] ids = j2.m_customData[rollKey].Substring(2).Split(',');
            memKeeps &= (ids[0] == "dmg") != (ids[1] == "pen");
        }
        Check(memKeeps, "Apply mit Memory: genau ein altes Passiv bleibt an seinem Platz (200 Wuerfe)");
        ItemDrop.ItemData jc = item("SF_ClusterJewel_LargeFire");
        jc.m_customData["senfdeckel.corrupted"] = "1";
        aargs = new object[] { newPlan(jc), jc, new System.Random(1), null };
        applyPrefix.Invoke(null, aargs);
        Check(!(bool)get(aargs[3], "Done") && (string)get(aargs[3], "Why") == msg("MsgCorrupted") && !jc.m_customData.ContainsKey(rollKey),
              "Apply bei korrumpiertem Juwel: nichts gewuerfelt, Grund gemeldet");
        aargs = new object[] { newPlan(ruby), ruby, new System.Random(1), null };
        Check((bool)applyPrefix.Invoke(null, aargs) && aargs[3] == null, "Apply-Prefix: anderes Item bleibt bei PoV");

        System.Console.WriteLine("--- Echte PoV-Methoden mit Harmony (Bindung der Parameter)");
        try
        {
            HarmonyLib.Harmony h = new HarmonyLib.Harmony("test.sfcj");
            infos.Clear();
            warnings.Clear();
            plug.GetMethod("PatchRolls", S).Invoke(null, new object[] { h });
            Check(infos.Exists(s => s.StartsWith("Kleine Passive wuerfeln: Runic Anvil, Tooltip, Drops")) && warnings.Count == 0,
                  "Patches gesetzt: Runic Anvil, Tooltip, Drops (ohne Warnung)");
            foreach (string w in warnings) System.Console.WriteLine("  Warnung: " + w);
            MethodInfo validate = tCraft.GetMethod("Validate", S, null, new[] { tPlan, typeof(int) }, null);
            object planV = newPlan(item("SF_ClusterJewel_LargeFire"));
            set(planV, "Norns", true);
            Check((string)validate.Invoke(null, new object[] { planV, 4 }) == msg("MsgOnlyMemory"),
                  "PoV Craft.Validate (gepatcht) gibt den Cluster-Grund zurueck");
            MethodInfo apply = tCraft.GetMethod("Apply", S);
            Type tCrafter = tCraft.GetNestedType("Crafter", BindingFlags.Public | BindingFlags.NonPublic);
            ItemDrop.ItemData ja = item("SF_ClusterJewel_LargeLightning");
            object outA = apply.Invoke(null, new object[] { newPlan(ja), ja, Activator.CreateInstance(tCrafter, true), new System.Random(3) });
            Check((bool)get(outA, "Done") && ja.m_customData.ContainsKey(rollKey),
                  "PoV Craft.Apply (gepatcht) wuerfelt: " + ja.m_customData[rollKey]);
            try
            {
                ItemDrop.ItemData jp = item("SF_ClusterJewel_MediumBulwark");
                MethodInfo prepare = tCraft.GetMethod("Prepare", S);
                object planP = prepare.Invoke(null, new object[] { jp, new List<string>(), 4, Activator.CreateInstance(tCrafter, true) });
                Check((string)get(planP, "Why") == null && (int)get(planP, "Dust") == 20,
                      "PoV Craft.Prepare (gepatcht): zugelassen, 20 Azurite Dust, \"" + get(planP, "Title") + "\"");
            }
            catch (Exception e)
            {
                System.Console.WriteLine("  (PoV Craft.Prepare offline nicht lauffaehig, nur der Postfix allein geprueft: " +
                                  (e.InnerException ?? e).GetType().Name + ": " + (e.InnerException ?? e).Message + ")");
            }
            h.UnpatchSelf();
        }
        catch (Exception e)
        {
            Check(false, "Harmony-Patches offline: " + (e.InnerException ?? e));
        }

        System.Console.WriteLine("--- Tooltip und Drops");
        MethodInfo tipLines = plug.GetMethod("TooltipLines", S);
        List<string> lines = (List<string>)tipLines.Invoke(null, new object[] { kLFi, roll("1:burn,vs") });
        foreach (string l in lines) System.Console.WriteLine("  Tooltip: " + l);
        Check(lines.Count == 2 && lines[0].Contains(">4x ") && lines[1].Contains(">3x "), "Large: 4x und 3x");
        lines = (List<string>)tipLines.Invoke(null, new object[] { kSSt, new Dictionary<string, string>() });
        foreach (string l in lines) System.Console.WriteLine("  Tooltip: " + l);
        Check(lines.Count == 2 && lines[0].Contains(">1x ") && lines[1].Contains(">1x "), "Small: 1x und 1x");
        MethodInfo rollFresh = plug.GetMethod("RollFresh", S);
        ItemDrop.ItemData jd = item("SF_ClusterJewel_SmallFletching");
        Check((bool)rollFresh.Invoke(null, new object[] { jd }) && jd.m_customData.ContainsKey(rollKey), "neues Cluster-Juwel: gewuerfelt (" +
              (jd.m_customData.ContainsKey(rollKey) ? jd.m_customData[rollKey] : "-") + ")");
        string first = jd.m_customData[rollKey];
        Check(!(bool)rollFresh.Invoke(null, new object[] { jd }) && jd.m_customData[rollKey] == first, "schon gewuerfelt: bleibt");
        Check(!(bool)rollFresh.Invoke(null, new object[] { ruby }) && !ruby.m_customData.ContainsKey(rollKey), "anderes Item: unberuehrt");
        ItemDrop.ItemData jd2 = item("SF_ClusterJewel_LargeBulwark");
        plug.GetMethod("MaterializePostfix", S).Invoke(null, new object[] { new List<ItemDrop.ItemData> { ruby, jd2 } });
        Check(jd2.m_customData.ContainsKey(rollKey) && !ruby.m_customData.ContainsKey(rollKey), "Materialize-Postfix: nur das Cluster-Juwel gewuerfelt");
    }
}
