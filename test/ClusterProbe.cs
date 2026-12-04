// Sonde fuer PoV Cluster Jewels 2.0 im echten Server unter Mono (PoV 7), nur zum Testen.
// Offline unter .NET Framework laeuft PoVs eigener Baumaufbau nicht (TreeRemote.Parse -> GemCatalog: Default-Interface-
// Methoden); TreeTest7 baut den Baum deshalb selbst. Die Sonde prueft dasselbe mit PoVs echtem, beim Start geladenem Baum:
// Cluster-Sockel und Ringe einsetzen (Sync), Lage, Verbindungen, Werte, Beschreibung eines Notables, Boegen, dann alles
// wieder entfernen. Sie schreibt "CLUSTERPROBE"-Zeilen ins Log.
// Bau (Bibliothek, .NET Framework 4):
//   csc /nologo /target:library /out:ClusterProbe.dll /r:<core>\BepInEx.dll /r:<Managed>\UnityEngine.dll
//       /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll ClusterProbe.cs
// Einsatz: nur in server-pov7\BepInEx\plugins\Senfdeckel-TEST-ClusterProbe\, zusammen mit PoV Cluster Jewels 2.x.
// Laeuft einmal, sobald PoVs echter Baum (mit own13838) geladen ist. Danach wieder entfernen.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace Senfdeckel.Test
{
    [BepInPlugin("senfdeckel.test.clusterprobe", "Cluster Probe (TEST)", "1.0.0")]
    [BepInDependency("senfdeckel.povclusterjewels")]
    public class ClusterProbe : BaseUnityPlugin
    {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        static readonly string[] Bases = { "c3_0_5", "c3_1_5", "c3_2_5", "c3_3_5", "c3_4_5", "c3_5_5" };
        static ManualLogSource log;
        Type plug, tTree, tNode;
        IDictionary nodes;
        float next, seenAt = -1f;
        bool done;
        int fails, checks;

        void Awake()
        {
            log = Logger;
            plug = Type.GetType("Senfdeckel.PoVClusterJewels.PoVClusterJewelsPlugin, PoVClusterJewels");
            tTree = Type.GetType("PassiveTree.Tree, PathOfValheiman");
            tNode = Type.GetType("PassiveTree.Node, PathOfValheiman");
            if (plug == null || tTree == null || tNode == null) { log.LogError("CLUSTERPROBE: Typen fehlen"); done = true; return; }
            nodes = tTree.GetField("Nodes", All).GetValue(null) as IDictionary;
            log.LogInfo("CLUSTERPROBE: bereit (Cluster Jewels " + plug.GetField("PluginVersion", All).GetValue(null) +
                        "), wartet auf PoVs echten Baum.");
        }

        void Update()
        {
            if (done || Time.time < next) return;
            next = Time.time + 1f;
            if (nodes == null || !nodes.Contains("own13838")) return;
            if (seenAt < 0f) { seenAt = Time.time; return; }
            if (Time.time - seenAt < 5f) return;
            done = true;
            try { Run(); }
            catch (Exception e) { log.LogError("CLUSTERPROBE: Ausnahme " + e); }
        }

        void Check(bool ok, string what)
        {
            checks++;
            if (!ok) fails++;
            if (ok) log.LogInfo("CLUSTERPROBE ok   " + what);
            else log.LogError("CLUSTERPROBE FAIL " + what);
        }

        object F(object o, string name) { return tNode.GetField(name, All).GetValue(o); }

        void Run()
        {
            if (!(bool)plug.GetField("treeReady", All).GetValue(null)) { Check(false, "Cluster im Passivbaum aktiv (treeReady)"); return; }
            IDictionary injected = (IDictionary)plug.GetField("injected", All).GetValue(null);
            MethodInfo sync = plug.GetMethod("Sync", All);
            int before = nodes.Count;
            int ownBefore = 0;
            foreach (object k in nodes.Keys) if (((string)k).StartsWith("sfc-")) ownBefore++;
            int baseCount = before - ownBefore;
            log.LogInfo("CLUSTERPROBE: PoV-Baum " + baseCount + " Knoten (eigene schon da: " + ownBefore + "), c3_0_5 " +
                        F(nodes["c3_0_5"], "Size") + ", own13838 " + F(nodes["own13838"], "Size"));
            Vector2 root = (Vector2)F(nodes["root"], "Pos");
            float reach = 0f;
            foreach (DictionaryEntry de in nodes)
                if (!((string)de.Key).StartsWith("sfc-")) reach = Math.Max(reach, ((Vector2)F(de.Value, "Pos") - root).magnitude);

            Dictionary<string, string> cd = new Dictionary<string, string>();
            cd["pt.jewel.sfc-c3_0_5"] = "SF_ClusterJewel_LargeFire";
            cd["pt.jewel.sfc-c3_3_5"] = "SF_ClusterJewel_SmallFrost";
            Stopwatch sw = Stopwatch.StartNew();
            sync.Invoke(null, new object[] { null, cd, null, "Sonde" });
            sw.Stop();
            log.LogInfo("CLUSTERPROBE: Sync " + sw.ElapsedMilliseconds + " ms");
            Check(nodes.Count == baseCount + 21 && injected.Count == 21, "21 eigene Knoten (6 Sockel + 12 Large + 3 Small): " +
                  (nodes.Count - baseCount));
            foreach (string b in Bases)
            {
                string id = "sfc-" + b;
                if (!nodes.Contains(id)) { Check(false, id + " fehlt"); continue; }
                object n = nodes[id];
                IList links = (IList)F(n, "Links");
                float r = ((Vector2)F(n, "Pos") - root).magnitude;
                Check(Convert.ToInt32(F(n, "Size")) == 7 && links.Contains(b) && ((IList)F(nodes[b], "Links")).Contains(id) &&
                      Math.Abs(r - (reach + 50f)) < 1f,
                      id + ": Sockel, mit " + b + " verbunden, r = " + Math.Round(r) + ", Zweig " + F(n, "Branch") + ", Name " + F(n, "Name"));
            }
            Check(((IList)F(nodes["sfc-c3_0_5-LFi-0"], "Links")).Contains("sfc-c3_0_5"), "Large-Ring haengt am Cluster-Sockel");
            object notable = nodes["sfc-c3_0_5-LFi-2"];
            string desc = null;
            try { desc = tNode.GetProperty("Description", All).GetValue(notable, null) as string; }
            catch (Exception e) { desc = "Ausnahme: " + e.GetBaseException().Message; }
            Check(((IList)F(notable, "Mods")).Count == 2 && !string.IsNullOrEmpty(desc) && !desc.StartsWith("Ausnahme"),
                  "Notable " + F(notable, "Name") + ": 2 Werte, Beschreibung \"" + (desc ?? "").Replace("\n", " | ") + "\"");
            IDictionary curves = tTree.GetField("LinkCurve", All).GetValue(null) as IDictionary;
            int ourCurves = 0;
            if (curves != null) foreach (object k in curves.Keys) if (k.ToString().Contains("sfc-")) ourCurves++;
            Check(ourCurves == 15, "Boegen 15: " + ourCurves);
            IDictionary baseMods = tTree.GetField("baseMods", All).GetValue(null) as IDictionary;
            int inBase = 0;
            if (baseMods != null) foreach (object k in baseMods.Keys) if (k.ToString().StartsWith("sfc-")) inBase++;
            Check(inBase == 21, "Tree.baseMods 21: " + inBase);

            // Aufraeumen: Ringe weg (Sync ohne Juwele), dann die Cluster-Sockel selbst, damit der Server wie vorher ist
            sync.Invoke(null, new object[] { null, new Dictionary<string, string>(), null, "Sonde-Ende" });
            Check(nodes.Count == baseCount + 6, "ohne Juwele nur die 6 Cluster-Sockel: " + (nodes.Count - baseCount));
            MethodInfo remove = tTree.GetMethod("RemoveNode", All, null, new[] { typeof(string) }, null);
            List<string> ids = new List<string>();
            foreach (object k in injected.Keys) ids.Add((string)k);
            foreach (string id in ids)
            {
                remove.Invoke(null, new object[] { id });
                if (baseMods != null) baseMods.Remove(id);
            }
            injected.Clear();
            plug.GetField("injectedSig", All).SetValue(null, null);
            bool linksBack = true;
            foreach (string b in Bases) foreach (object l in (IList)F(nodes[b], "Links")) if (((string)l).StartsWith("sfc-")) linksBack = false;
            Check(nodes.Count == baseCount && linksBack, "Server-Baum wieder ohne eigene Knoten: " + nodes.Count);
            log.LogInfo("CLUSTERPROBE: fertig, " + checks + " Pruefungen, " + fails + " Fehler.");
        }
    }
}
