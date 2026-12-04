// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:ReaderTest.exe /r:<BepInEx\core>\0Harmony.dll /r:<BepInEx\core>\BepInEx.dll ReaderTest.cs
// Aufruf: ReaderTest.exe "<BepInEx\core>;<valheim_server_Data\Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVClusterJewels.dll>
// (Umgebungsvariable HARNESS_SPAWN=1: nur Jewels.SpawnAll einzeln patchen und die ganze Ausnahmekette zeigen.)
// Grenze: .NET Framework kann Typen mit Default-Interface-Methoden nicht laden (SpawnAll scheitert hier daran),
// Unitys Mono schon. Die Harmony-Neubauten unter Mono zeigt nur ein Probestart.
// Offline-Pruefung von PoVClusterJewels.RebuildAllReaders (.NET Framework statt Unity-Mono):
// laedt PoV und das Plugin, simuliert einen fremden Patch auf Jewels.Find und ruft RebuildAllReaders auf.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

static class Harness
{
    static string[] dirs;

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
        catch (Exception e) { Console.WriteLine("FEHLER " + e); return 2; }
    }

    static int Run(string povPath, string ourPath)
    {
        const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        Assembly pov = Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        Type tJ = pov.GetType("PassiveTree.Jewels", true);
        Type plug = our.GetType("Senfdeckel.PoVClusterJewels.PoVClusterJewelsPlugin", true);
        plug.GetField("tJewels", S).SetValue(null, tJ);
        plug.GetField("fAll", S).SetValue(null, tJ.GetField("All", S));
        ManualLogSource src = new ManualLogSource("Test");
        src.LogEvent += (s, e) => Console.WriteLine("[" + e.Level + "] " + e.Data);
        plug.GetField("log", S).SetValue(null, src);

        if (Environment.GetEnvironmentVariable("HARNESS_SPAWN") == "1")
        {
            HarmonyLib.Tools.Logger.ChannelFilter = HarmonyLib.Tools.Logger.LogChannel.Error | HarmonyLib.Tools.Logger.LogChannel.Warn;
            HarmonyLib.Tools.Logger.MessageReceived += (s, e) => Console.WriteLine("HX " + e.LogChannel + ": " + e.Message);
            try
            {
                new Harmony("test.spawn").Patch(tJ.GetMethod("SpawnAll", S), null, null,
                    new HarmonyMethod(plug.GetMethod("KeepIL", S)), null, null);
                Console.WriteLine("SpawnAll ok");
            }
            catch (Exception e)
            {
                for (Exception x = e; x != null; x = x.InnerException) Console.WriteLine("EX " + x.GetType().Name + ": " + x.Message);
            }
            return 0;
        }

        new Harmony("test.other").Patch(tJ.GetMethod("Find", S), null,
            new HarmonyMethod(typeof(Harness).GetMethod("Post", S)), null, null, null);

        plug.GetMethod("RebuildAllReaders", S).Invoke(null, new object[] { new Harmony("test.cluster") });

        foreach (MethodBase m in Harmony.GetAllPatchedMethods())
        {
            Patches p = Harmony.GetPatchInfo(m);
            Console.WriteLine("GEPATCHT " + m.DeclaringType.FullName + "." + m.Name + "  Owner: " +
                              string.Join(",", new List<string>(p.Owners).ToArray()) +
                              "  Transpiler: " + p.Transpilers.Count + "  Postfix: " + p.Postfixes.Count);
        }
        return 0;
    }

    static void Post() { }
}

