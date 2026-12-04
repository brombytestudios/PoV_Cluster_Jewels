// Offline-Pruefung von PoV Cluster Jewels 2.0 (Linie fuer PoV 7) unter .NET Framework statt Unity-Mono.
// Laedt den echten Baum von PoV 7.0.2 aus der eingebetteten Ressource PassiveTree.tree.json.gz (die PoV beim Start als
// "Tree from the build" nimmt) und baut ihn ueber PoVs Tree.AddNode/Link auf: Id, Name, Groesse, Zweig, Lage und
// Verbindungen wie im Spiel, Werte der PoV-Knoten leer. PoVs eigener Weg (TreeRemote.Parse) laeuft unter .NET Framework
// nicht (TypeLoadException in GemCatalog: Default-Interface-Methoden, die Unitys Mono kann).
// Dann setzt der Test die sechs Cluster-Sockel und Ringe ein und prueft Lage, Verbindungen, Werte, die Regeln beim
// Einsetzen und das Verhalten bei Neubau, Tausch, Entfernen und fehlenden Basis-Knoten.
// Seit 2.1.0 (RollTests): Pools der kleinen Passive, Wurf lesen/neu wuerfeln (auch Glyph of Memory), Ring mit Wurf,
// Amboss-Pruefung (Sperren, Glyphen, Plaetze), Kosten, Apply, Tooltip-Zeilen, Drops, dazu echte Harmony-Patches auf PoVs
// Craft.Validate/Apply. Offline nicht lauffaehig (Unity bzw. Unity-Mono noetig): PoVs Craft.Prepare, ItemLock und
// StatText.DescribeMod; das Plugin faellt dort auf eigene Schluessel bzw. Namen zurueck, im Spiel laufen PoVs Wege.
// Bau (x64, .NET Framework 4; assembly_valheim hat eigene globale Typen Console/Version, darum System.Console):
//   csc /nologo /target:exe /platform:x64 /out:TreeTest7.exe /r:<BepInEx\core>\0Harmony.dll /r:<BepInEx\core>\BepInEx.dll
//       /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll /r:<Managed>\assembly_valheim.dll
//       /r:System.Web.Extensions.dll TreeTest7.cs
// Aufruf: TreeTest7.exe "<BepInEx\core>;<valheim_server_Data\Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVClusterJewels.dll>
// Grenze: Kein Spiel, kein Spieler, kein Fenster (Laden, Juwelrueckgabe, Einsetzen per Maus zeigt nur ein Spieltest).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

static class TreeTest7
{
    static string[] dirs;
    static readonly List<string> errors = new List<string>();
    static readonly List<string> warnings = new List<string>();
    static readonly List<string> infos = new List<string>();
    const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const BindingFlags I = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly string[] Bases = { "c3_0_5", "c3_1_5", "c3_2_5", "c3_3_5", "c3_4_5", "c3_5_5" };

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

    // Baut Tree.Nodes/Links aus PoVs eingebautem Baum (PassiveTree.tree.json.gz) ueber Tree.AddNode/Link neu auf.
    static void LoadShippedTree(Assembly pov, Type tTree)
    {
        string text;
        using (Stream st = pov.GetManifestResourceStream("PassiveTree.tree.json.gz"))
        using (System.IO.Compression.GZipStream gz = new System.IO.Compression.GZipStream(st, System.IO.Compression.CompressionMode.Decompress))
        using (StreamReader rd = new StreamReader(gz, System.Text.Encoding.UTF8))
            text = rd.ReadToEnd();
        System.Web.Script.Serialization.JavaScriptSerializer ser = new System.Web.Script.Serialization.JavaScriptSerializer();
        ser.MaxJsonLength = int.MaxValue;
        Dictionary<string, object> t = (Dictionary<string, object>)ser.DeserializeObject(text);
        Type tSize = pov.GetType("PassiveTree.NodeSize", true);
        Type tBranch = pov.GetType("PassiveTree.Branch", true);
        Type tMod = pov.GetType("PassiveTree.Mod", true);
        Type tModList = typeof(List<>).MakeGenericType(tMod);
        MethodInfo add = null;
        foreach (MethodInfo m in tTree.GetMethods(S))
            if (m.Name == "AddNode" && m.GetParameters().Length == 6 && m.GetParameters()[5].ParameterType == tModList) add = m;
        MethodInfo link = tTree.GetMethod("Link", S, null, new[] { typeof(string), typeof(string) }, null);
        IDictionary nodes = (IDictionary)tTree.GetField("Nodes", S).GetValue(null);
        nodes.Clear();
        ((IDictionary)tTree.GetField("LinkCurve", S).GetValue(null)).Clear();
        ((IDictionary)tTree.GetField("baseMods", S).GetValue(null)).Clear();
        foreach (object o in (object[])t["nodes"])
        {
            Dictionary<string, object> n = (Dictionary<string, object>)o;
            string id = (string)n["id"];
            object node = add.Invoke(null, new object[] { id, (string)n["name"], Enum.Parse(tSize, (string)n["size"]),
                Enum.Parse(tBranch, (string)n["branch"]), new Vector2(Convert.ToSingle(n["x"]), Convert.ToSingle(n["y"])),
                Activator.CreateInstance(tModList) });
            if (!nodes.Contains(id)) nodes[id] = node;
        }
        foreach (object o in (object[])t["links"])
        {
            object[] l = (object[])o;
            link.Invoke(null, new object[] { (string)l[0], (string)l[1] });
        }
    }

    static int Run(string povPath, string ourPath)
    {
        Assembly pov = Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        Type plug = our.GetType("Senfdeckel.PoVClusterJewels.PoVClusterJewelsPlugin", true);
        Type tTree = pov.GetType("PassiveTree.Tree", true);
        Type tNode = pov.GetType("PassiveTree.Node", true);
        Type tRemote = pov.GetType("PassiveTree.TreeRemote", true);

        Check((string)plug.GetField("PluginVersion", S).GetValue(null) == "2.2.0", "Plugin-Version 2.2.0");
        ManualLogSource src = new ManualLogSource("Test");
        src.LogEvent += (s, e) =>
        {
            System.Console.WriteLine("[" + e.Level + "] " + e.Data);
            if (e.Level == LogLevel.Warning || e.Level == LogLevel.Error) warnings.Add(e.Data.ToString());
            else infos.Add(e.Data.ToString());
        };
        plug.GetField("log", S).SetValue(null, src);
        pov.GetType("PassiveTree.Plugin", true).GetField("Log", S).SetValue(null, new ManualLogSource("PoV"));
        string cfgPath = Path.Combine(Path.GetTempPath(), "sfcj-treetest7.cfg");
        if (File.Exists(cfgPath)) File.Delete(cfgPath);
        ConfigFile cfg = new ConfigFile(cfgPath, false);
        string defaults = (string)plug.GetField("DefaultAnchors", S).GetValue(null);
        Check(defaults == string.Join(",", Bases), "Standard-Basis-Knoten c3_0_5 ... c3_5_5");
        ConfigEntry<string> cfgAnchors = cfg.Bind("Tree", "Anchor nodes", defaults, "test");
        plug.GetField("cfgAnchors", S).SetValue(null, cfgAnchors);
        plug.GetField("cfgRollDrops", S).SetValue(null, cfg.Bind("Drops", "Rolled small passives", true, "test"));
        plug.GetField("cfgReroll", S).SetValue(null, cfg.Bind("Anvil", "Reroll small passives", true, "test"));
        ConfigEntry<bool> cfgMemory = cfg.Bind("Anvil", "Glyph of Memory", true, "test");
        plug.GetField("cfgMemory", S).SetValue(null, cfgMemory);
        ConfigEntry<int>[] cfgCost = (ConfigEntry<int>[])plug.GetField("cfgCost", S).GetValue(null);
        cfgCost[0] = cfg.Bind("Anvil", "Small cost", 10, "test");
        cfgCost[1] = cfg.Bind("Anvil", "Medium cost", 20, "test");
        cfgCost[2] = cfg.Bind("Anvil", "Large cost", 30, "test");
        plug.GetMethod("BuildContent", S).Invoke(null, null);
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
        Check(plug.GetField("fNodeLinks", S).GetValue(null) != null, "PoV-Stelle gefunden: Node.Links");
        plug.GetMethod("ValidateRows", S).Invoke(null, null);
        Check(infos.Exists(s => s == "Cluster-Wertzeilen geprueft: 195, ungueltig: 0."),
              "195 Wertzeilen (117 Notables + 78 kleine Passive im Pool) von PoVs Attributes.Parse gelesen");

        // --- Version
        MethodInfo supports = plug.GetMethod("SupportsPoV", S);
        Check((bool)supports.Invoke(null, new object[] { new System.Version(7, 0, 2) }), "PoV 7.0.2 unterstuetzt");
        Check(!(bool)supports.Invoke(null, new object[] { new System.Version(6, 0, 16) }), "PoV 6.0.16 nicht (Linie 1.2.x)");
        Check(!(bool)supports.Invoke(null, new object[] { null }), "unbekannte Version: kein Eingriff");

        // --- PoVs vorlaeufiger Baum beim Start (Tree.Build ohne TreeRemote: 4137 Knoten, an c3_x_5 noch alte Sockel)
        IDictionary nodes = (IDictionary)tTree.GetField("Nodes", S).GetValue(null);
        MethodInfo refresh = plug.GetMethod("RefreshAnchors", S);
        warnings.Clear();
        infos.Clear();
        tTree.GetMethod("Build", S, null, Type.EmptyTypes, null).Invoke(null, null);
        System.Console.WriteLine("Vorlaeufiger PoV-Baum: " + nodes.Count + " Knoten");
        refresh.Invoke(null, null);
        Check(warnings.Count == 0, "vorlaeufiger Baum: keine Warnung (" + warnings.Count + ")");
        Check(infos.Exists(s => s.Contains("vorlaeufiger Baum")) && !infos.Exists(s => s.StartsWith("Cluster-Lage geprueft")),
              "vorlaeufiger Baum: Lagepruefung ausgelassen, mit Hinweis");

        // --- echter 7.0.2-Baum
        Action build = () => LoadShippedTree(pov, tTree);
        build();
        int baseCount = nodes.Count;
        infos.Clear();
        refresh.Invoke(null, null);
        Check(warnings.Count == 0 && infos.Exists(s => s.StartsWith("Cluster-Lage geprueft")),
              "echter Baum: Lage geprueft, keine Warnung");
        System.Console.WriteLine("PoV-Baum gebaut: " + baseCount + " Knoten");
        Check(baseCount == 4343, "echter 7.0.2-Baum mit 4343 Knoten");
        FieldInfo fLinks = tNode.GetField("Links", I);
        FieldInfo fMods = tNode.GetField("Mods", I);
        FieldInfo fPos = tNode.GetField("Pos", I);
        FieldInfo fIcon = tNode.GetField("Icon", I);
        FieldInfo fSize = tNode.GetField("Size", I);
        FieldInfo fName = tNode.GetField("Name", I);
        FieldInfo fBranch = tNode.GetField("Branch", I);
        Func<string, int> sizeOf = id => Convert.ToInt32(fSize.GetValue(nodes[id]));
        Check(sizeOf("c3_0_5") == 5 && sizeOf("own13838") == 7, "c3_0_5 ist Attribut-Weg (Travel), own13838 ist Sockel");
        Vector2 root = (Vector2)fPos.GetValue(nodes["root"]);
        float reach = 0f;
        foreach (DictionaryEntry de in nodes) reach = Math.Max(reach, ((Vector2)fPos.GetValue(de.Value) - root).magnitude);
        System.Console.WriteLine("  Reichweite r = " + Math.Round(reach));
        Func<string, IList> linksOf = id => (IList)fLinks.GetValue(nodes[id]);
        Dictionary<string, int> baseLinks = new Dictionary<string, int>();
        foreach (string b in Bases) baseLinks[b] = linksOf(b).Count;

        MethodInfo sync = plug.GetMethod("Sync", S);
        IDictionary injected = (IDictionary)plug.GetField("injected", S).GetValue(null);
        HashSet<string> anchorSet = (HashSet<string>)plug.GetField("anchorSet", S).GetValue(null);
        HashSet<string> pending = (HashSet<string>)plug.GetField("pendingViews", S).GetValue(null);
        Func<int, string, bool> pendingIs = (n, what) =>
        {
            bool ok = pending.Count == n;
            Check(ok, "Ansichten vorgemerkt: " + what + " (" + pending.Count + ")");
            pending.Clear();
            return ok;
        };
        Dictionary<string, string> cd = new Dictionary<string, string>();

        System.Console.WriteLine("--- ohne Cluster-Juwele: nur die sechs Cluster-Sockel");
        sync.Invoke(null, new object[] { null, cd, null, "Test 1" });
        Check(nodes.Count == baseCount + 6, "6 Knoten eingesetzt (" + (nodes.Count - baseCount) + ")");
        Check(anchorSet.Count == 6, "anchorSet = 6");
        pendingIs(6, "6 Cluster-Sockel");
        foreach (string b in Bases)
        {
            string id = "sfc-" + b;
            bool ok = nodes.Contains(id);
            Check(ok, id + " vorhanden");
            if (!ok) continue;
            object n = nodes[id];
            Vector2 p = (Vector2)fPos.GetValue(n);
            Vector2 bp = (Vector2)fPos.GetValue(nodes[b]);
            float r = (p - root).magnitude;
            float angle = Vector2.Angle(p - root, bp - root);
            Check(Convert.ToInt32(fSize.GetValue(n)) == 7 && (string)fName.GetValue(n) == "Cluster Jewel Socket",
                  id + ": Sockel \"Cluster Jewel Socket\"");
            Check(Math.Abs(r - (reach + 50f)) < 1f && angle < 0.1f, id + ": auf dem Strahl durch " + b + ", r = " + Math.Round(r));
            Check(linksOf(id).Contains(b) && linksOf(b).Contains(id) && linksOf(b).Count == baseLinks[b] + 1,
                  id + ": mit " + b + " verbunden (Basis genau eine Verbindung mehr)");
            System.Console.WriteLine("  " + id + " Zweig " + fBranch.GetValue(n) + " (Basis " + fBranch.GetValue(nodes[b]) + ")");
            Check(fBranch.GetValue(n).ToString() != "Core", id + ": Zweig der Nachbarn, nicht Core");
        }

        System.Console.WriteLine("--- Large Fire, Small Frost; Ruby, Cluster in PoV-Sockel und an alter Stelle ohne Ring");
        cd["pt.jewel.sfc-c3_0_5"] = "SF_ClusterJewel_LargeFire";
        cd["pt.jewel.sfc-c3_3_5"] = "SF_ClusterJewel_SmallFrost";
        cd["pt.jewel.sfc-c3_1_5"] = "Ruby";                          // normales Juwel: kein Ring
        cd["pt.jewel.own13838"] = "SF_ClusterJewel_MediumSteel";     // Cluster in PoV-Sockel (1.2.1 unter PoV 7)
        cd["pt.jewel.c3_2_5"] = "SF_ClusterJewel_LargeBulwark";      // alte Stelle aus PoV 6.0.16
        sync.Invoke(null, new object[] { null, cd, null, "Test 2" });
        Check(nodes.Count == baseCount + 6 + 12 + 3, "21 Knoten: 6 Sockel + 12 Large + 3 Small (" + (nodes.Count - baseCount) + ")");
        Check(injected.Count == 21, "injected = 21");
        Check(!nodes.Contains("sfc-own13838-MSt-0") && !nodes.Contains("sfc-c3_2_5-LBu-0"), "kein Ring an PoV-Sockel oder alter Stelle");
        string e0 = "sfc-c3_0_5-LFi-0";
        Check(nodes.Contains(e0) && linksOf(e0).Contains("sfc-c3_0_5") && linksOf("sfc-c3_0_5").Contains(e0),
              "Large-Eingang mit dem Cluster-Sockel verbunden");
        Check(!linksOf(e0).Contains("c3_0_5") && linksOf("c3_0_5").Count == baseLinks["c3_0_5"] + 1,
              "Ring haengt nicht direkt an c3_0_5");
        Check(linksOf("sfc-c3_0_5").Count == 2, "Cluster-Sockel: Basis + Ring (2 Verbindungen)");
        int ringLinks = 0;
        foreach (DictionaryEntry de in nodes) if (((string)de.Key).StartsWith("sfc-c3_0_5-LFi-")) ringLinks += ((IList)fLinks.GetValue(de.Value)).Count;
        Check(ringLinks == 12 * 2 + 1, "Large-Ring: 12 Knoten x 2 Nachbarn + Cluster-Sockel (" + ringLinks + ")");
        IDictionary curves = (IDictionary)tTree.GetField("LinkCurve", S).GetValue(null);
        int ourCurves = 0;
        foreach (object k in curves.Keys) if (((string)k).Contains("sfc-")) ourCurves++;
        Check(ourCurves == 12 + 3, "Boegen: 12 (Large) + 3 (Small) (" + ourCurves + ")");
        IDictionary baseMods = (IDictionary)tTree.GetField("baseMods", S).GetValue(null);
        int sockets = 0, withMods = 0, withIcon = 0, inBase = 0;
        float minRingR = float.MaxValue;
        foreach (DictionaryEntry de in nodes)
        {
            string id = (string)de.Key;
            if (!id.StartsWith("sfc-")) continue;
            if (baseMods.Contains(id)) inBase++;
            if (anchorSet.Contains(id)) continue;
            if (Convert.ToInt32(fSize.GetValue(de.Value)) == 7) sockets++;
            else
            {
                if (((IList)fMods.GetValue(de.Value)).Count > 0) withMods++;
                if (!string.IsNullOrEmpty(fIcon.GetValue(de.Value) as string)) withIcon++;
            }
            minRingR = Math.Min(minRingR, ((Vector2)fPos.GetValue(de.Value) - root).magnitude);
        }
        Check(sockets == 2, "2 innere Juwelsockel (Large)");
        Check(withMods == 13 && withIcon == 13, "13 Passive/Notables mit Werten und Symbol (" + withMods + "/" + withIcon + ")");
        Check(inBase == 21, "21 Eintraege in Tree.baseMods (" + inBase + ")");
        Check(minRingR > reach + 50f + 140f - 1f, "Ringe ab r = Reichweite + 190 (min r = " + Math.Round(minRingR) + ")");
        float minGap = float.MaxValue;
        string minAt = "-";
        foreach (DictionaryEntry ours in nodes)
        {
            if (!((string)ours.Key).StartsWith("sfc-")) continue;
            Vector2 p = (Vector2)fPos.GetValue(ours.Value);
            foreach (DictionaryEntry theirs in nodes)
            {
                if (((string)theirs.Key).StartsWith("sfc-")) continue;
                float d = (p - (Vector2)fPos.GetValue(theirs.Value)).magnitude;
                if (d < minGap) { minGap = d; minAt = ours.Key + " ~ " + theirs.Key; }
            }
        }
        Check(minGap >= 40f, "kein PoV-Knoten naeher als 40 an eigenen Knoten (min " + Math.Round(minGap) + ", " + minAt + ")");
        // Sync legt alle eigenen Knoten neu an (neue Node-Objekte): auch die 6 Cluster-Sockel muessen neu gezeichnet werden
        pendingIs(6 + 15, "6 neu angelegte Cluster-Sockel + 15 neue Ringknoten");

        System.Console.WriteLine("--- Einsetzen: wer passt wohin");
        MethodInfo refuse = plug.GetMethod("RefusePlace", S);
        string msgAnchor = (string)plug.GetField("MsgAnchorOnly", S).GetValue(null);
        string msgCluster = (string)plug.GetField("MsgClusterOnly", S).GetValue(null);
        Func<string, bool, string> verdict = (id, cl) => (string)refuse.Invoke(null, new object[] { id, cl });
        Check(verdict("sfc-c3_0_5", true) == null, "Cluster-Juwel in Cluster-Sockel: PoV setzt ein");
        Check(verdict("sfc-c3_0_5", false) == msgAnchor, "anderes Juwel in Cluster-Sockel: abgelehnt");
        Check(verdict("own13838", true) == msgCluster, "Cluster-Juwel in PoV-Sockel: abgelehnt");
        Check(verdict("own13838", false) == null, "anderes Juwel in PoV-Sockel: PoV entscheidet");
        Check(verdict("sfc-c3_0_5-LFi-5", true) == msgCluster, "Cluster-Juwel in inneren Ring-Sockel: abgelehnt");
        Check(verdict("sfc-c3_0_5-LFi-5", false) == null, "anderes Juwel in inneren Ring-Sockel: PoV entscheidet");
        System.Console.WriteLine("  Meldungen: \"" + msgAnchor + "\" / \"" + msgCluster + "\"");

        System.Console.WriteLine("--- zweiter Abgleich ohne Aenderung");
        sync.Invoke(null, new object[] { null, cd, null, "Test 3" });
        Check(nodes.Count == baseCount + 21, "unveraendert 21 Knoten");
        pendingIs(0, "keine ohne Aenderung");

        System.Console.WriteLine("--- sfc-c3_0_5 auf Medium Steel tauschen");
        cd["pt.jewel.sfc-c3_0_5"] = "SF_ClusterJewel_MediumSteel";
        sync.Invoke(null, new object[] { null, cd, null, "Test 4" });
        Check(nodes.Count == baseCount + 6 + 6 + 3, "15 Knoten (" + (nodes.Count - baseCount) + ")");
        Check(!nodes.Contains(e0) && nodes.Contains("sfc-c3_0_5-MSt-0"), "Large-Knoten weg, Medium da");
        Check(!baseMods.Contains(e0), "baseMods ohne alte Large-Eintraege");
        Check(linksOf("sfc-c3_0_5").Count == 2 && linksOf("c3_0_5").Count == baseLinks["c3_0_5"] + 1, "Verbindungen wie vorher");
        pendingIs(6 + 12 + 6 + 3, "6 Sockel + 12 alte Large + 6 Medium + 3 Small");

        System.Console.WriteLine("--- Baum neu gebaut (wie TreeSync/RebuildTree), gleicher Stand");
        build();
        Check(nodes.Count == baseCount, "Neubau: wieder der reine PoV-Baum");
        sync.Invoke(null, new object[] { null, cd, null, "Test 5" });
        Check(nodes.Count == baseCount + 15, "nach Neubau wieder 15 Knoten (" + (nodes.Count - baseCount) + ")");
        Check(linksOf("c3_0_5").Contains("sfc-c3_0_5"), "Cluster-Sockel wieder mit c3_0_5 verbunden");
        pendingIs(15, "15 nach Neubau");

        System.Console.WriteLine("--- alle Cluster-Juwele heraus: Cluster-Sockel bleiben");
        cd.Remove("pt.jewel.sfc-c3_0_5");
        cd.Remove("pt.jewel.sfc-c3_3_5");
        sync.Invoke(null, new object[] { null, cd, null, "Test 6" });
        Check(nodes.Count == baseCount + 6, "6 Cluster-Sockel bleiben (" + (nodes.Count - baseCount) + ")");
        bool linksBack = true;
        foreach (string b in Bases) linksBack &= linksOf(b).Count == baseLinks[b] + 1;
        Check(linksBack, "Basis-Knoten je genau eine Verbindung mehr");
        pendingIs(6 + 6 + 3, "6 Sockel + 9 entfernte Ringknoten");

        System.Console.WriteLine("--- Basis-Knoten fehlt (PoV-Update/Tippfehler)");
        warnings.Clear();
        cfgAnchors.Value = "c3_0_5, gibt_es_nicht";
        sync.Invoke(null, new object[] { null, cd, null, "Test 7" });
        Check(nodes.Count == baseCount + 1 && nodes.Contains("sfc-c3_0_5"), "nur noch 1 Cluster-Sockel (" + (nodes.Count - baseCount) + ")");
        Check(warnings.Exists(w => w.Contains("gibt_es_nicht")), "Warnung nennt den fehlenden Knoten");
        Check(linksOf("c3_1_5").Count == baseLinks["c3_1_5"], "c3_1_5 ohne Verbindung zum entfallenen Sockel");
        cfgAnchors.Value = defaults;
        sync.Invoke(null, new object[] { null, cd, null, "Test 8" });
        Check(nodes.Count == baseCount + 6, "Standard wieder: 6 Cluster-Sockel");

        System.Console.WriteLine("--- Config leer: gar keine Cluster-Sockel, alles entfernt");
        cfgAnchors.Value = "";
        sync.Invoke(null, new object[] { null, cd, null, "Test 9" });
        Check(nodes.Count == baseCount && injected.Count == 0, "Baum ohne eigene Knoten");
        cfgAnchors.Value = defaults;
        sync.Invoke(null, new object[] { null, cd, null, "Test 10" });
        pending.Clear();

        RollTests(pov, our, plug, nodes, sync, cd, pending, baseCount, fName, fMods, cfgMemory);

        System.Console.WriteLine(errors.Count == 0 ? "OK" : "FEHLER: " + string.Join("; ", errors.ToArray()));
        return errors.Count == 0 ? 0 : 1;
    }

    sealed class RefEq : IEqualityComparer<object>
    {
        public new bool Equals(object a, object b) { return ReferenceEquals(a, b); }
        public int GetHashCode(object o) { return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o); }
    }

    // 2.1.0: Pools, Wurf, Ring mit Wurf, Amboss (Pruefung, Kosten, Wuerfeln, Sperren), Tooltip-Zeilen, Drops.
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
        Check(themes.Count == 12 && poolRows == 78, "12 Themen, 78 kleine Passive in den Pools (" + themes.Count + "/" + poolRows + ")");

        IList kinds = (IList)plug.GetField("kinds", S).GetValue(null);
        System.Console.WriteLine("--- 2.2.0: 36 Juwelarten, die 18 von 2.0 vorn in alter Reihenfolge");
        List<string> codes = new List<string>();
        foreach (object k in kinds) codes.Add((string)tKindDef.GetField("Code", I).GetValue(k));
        string old18 = "LFi,LFr,LLi,LSt,LFl,LBu,MFi,MFr,MLi,MSt,MFl,MBu,SFi,SFr,SLi,SSt,SFl,SBu";
        string new18 = "LVe,LSo,LWa,LRu,LFf,LBa,MVe,MSo,MWa,MRu,MFf,MBa,SVe,SSo,SWa,SRu,SFf,SBa";
        Check(codes.Count == 36 && string.Join(",", codes.GetRange(0, 18).ToArray()) == old18 &&
              string.Join(",", codes.GetRange(18, 18).ToArray()) == new18, "Reihenfolge: " + string.Join(",", codes.ToArray()));
        HashSet<string> prefabIds = new HashSet<string>();
        foreach (object k in kinds) prefabIds.Add((string)tKindDef.GetField("PrefabId", I).GetValue(k));
        Check(prefabIds.Count == 36 && prefabIds.Contains("SF_ClusterJewel_LargeFire") && prefabIds.Contains("SF_ClusterJewel_SmallBanners") &&
              prefabIds.Contains("SF_ClusterJewel_MediumFleetfoot"), "36 eindeutige Prefab-Ids, alte unveraendert");
        int icons = 0;
        foreach (string res in our.GetManifestResourceNames()) if (res.StartsWith("SFClusterJewels.icon.")) icons++;
        bool allIcons = true;
        foreach (string c in codes) allIcons &= our.GetManifestResourceInfo("SFClusterJewels.icon." + c.ToLowerInvariant() + ".png") != null;
        Check(icons == 36 && allIcons, "36 eigene Symbole in der DLL, je Juwelart eins");
        Type tNotable = our.GetType("Senfdeckel.PoVClusterJewels.Notable", true);
        HashSet<string> notableNames = new HashSet<string>();
        int notables = 0;
        foreach (object t in themes)
            foreach (Array arr in (Array)tTheme.GetField("Notables", I).GetValue(t))
                foreach (object n in arr)
                {
                    notables++;
                    notableNames.Add((string)tNotable.GetField("Name", I).GetValue(n));
                }
        Check(notables == 72 && notableNames.Count == 72, "72 Notables, alle Namen verschieden");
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
        string jewelKey = "pt.jewel.sfc-c3_0_5";
        cd[jewelKey] = "SF_ClusterJewel_LargeFire|" + pack.Invoke(null, new object[] { roll("1:burn,vs") });
        sync.Invoke(null, new object[] { null, cd, null, "Wurf 1" });
        Func<string, string> nameOf = id => nodes.Contains(id) ? (string)fName.GetValue(nodes[id]) : "(fehlt)";
        Check(nodes.Count == baseCount + 6 + 12, "Large-Ring eingesetzt (" + (nodes.Count - baseCount) + ")");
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
        string venomKey = "pt.jewel.sfc-c3_1_5";
        cd[venomKey] = "SF_ClusterJewel_LargeVenom|" + pack.Invoke(null, new object[] { roll("1:bdmg,pbuild") });
        sync.Invoke(null, new object[] { null, cd, null, "Venom" });
        int venomMods = 0;
        for (int i = 0; i < 12; i++)
        {
            string id = "sfc-c3_1_5-LVe-" + i;
            if (nodes.Contains(id) && ((IList)fMods.GetValue(nodes[id])).Count > 0) venomMods++;
        }
        Check(nameOf("sfc-c3_1_5-LVe-0") == "Bleeding Damage" && nameOf("sfc-c3_1_5-LVe-1") == "Poison Buildup" &&
              nameOf("sfc-c3_1_5-LVe-2") == "Nidhogg's Venom" && nameOf("sfc-c3_1_5-LVe-6") == "Red Harvest" &&
              nameOf("sfc-c3_1_5-LVe-10") == "Bog Rot" && venomMods == 10,
              "neues Thema Large Venom im Ring: Wurf, Notables, 10 Knoten mit Werten (" + venomMods + ")");
        cd.Remove(venomKey);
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
        Check(plug.GetField("mLockWhy", S).GetValue(null) != null && plug.GetField("mUnidentified", S).GetValue(null) != null,
              "PoV ItemLock.Why und Identify.Unidentified gefunden");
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
