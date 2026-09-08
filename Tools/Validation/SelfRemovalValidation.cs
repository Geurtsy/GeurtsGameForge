// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Isolated-project observer. Remove other validation scripts that directly reference God before running.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

[InitializeOnLoad]
public static class SelfRemovalValidation
{
    private const string Key = "GeurtsGodSelfRemovalStage";
    private static string Root => Path.GetDirectoryName(Application.dataPath);
    private static string Evidence => Path.GetFullPath(Path.Combine(Root, "../Evidence/self-removal.txt"));
    private static double _next;
    static SelfRemovalValidation() { EditorApplication.update += Tick; }
    public static void Run()
    {
        if (!File.Exists(Path.Combine(Root, "GeurtsGodValidation.marker"))) throw new InvalidOperationException("Isolated validation project required.");
        File.WriteAllText(Evidence, "Unity " + Application.unityVersion + " actual God self-removal\n");
        SessionState.SetInt(Key, 1); _next = EditorApplication.timeSinceStartup + 3;
    }
    private static void Tick()
    {
        int stage = SessionState.GetInt(Key, 0);
        if (stage == 0 || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.timeSinceStartup < _next) return;
        try
        {
            var installed = PackageInfo.GetAllRegisteredPackages();
            string diagnostic = "com.geurts.gameforge.diagnostics", god = "com.geurts.gameforge.god";
            if (stage == 1)
            {
                if (installed.Any(item => item.name == diagnostic)) { Remove(diagnostic); SessionState.SetInt(Key, 2); return; }
                SessionState.SetInt(Key, 2);
            }
            if (stage == 2)
            {
                if (installed.Any(item => item.name == diagnostic)) return;
                string settings = Path.Combine(Root, "ProjectSettings/GeurtsGameForge");
                Directory.CreateDirectory(settings);
                File.WriteAllText(Path.Combine(settings, god + ".json"), "{\"enabled\":true}");
                SessionState.SetInt(Key, 3); Remove(god); return;
            }
            if (stage == 3)
            {
                if (installed.Any(item => item.name == god)) return;
                if (File.Exists(Path.Combine(Root, "ProjectSettings/GeurtsGameForge/" + god + ".json"))) throw new Exception("God settings were not deleted.");
                if (!installed.Any(item => item.name == "com.geurts.gameforge.documentation")) throw new Exception("Documentation was incorrectly removed.");
                if (!AppDomain.CurrentDomain.GetAssemblies().Any(item => item.GetName().Name == "QFSW.QC")) throw new Exception("Quantum Console was incorrectly removed.");
                if (!AppDomain.CurrentDomain.GetAssemblies().Any(item => item.GetName().Name == "Sirenix.OdinInspector.Editor")) throw new Exception("Odin was incorrectly removed.");
                string record = File.ReadAllText(Path.Combine(Root, "Library/GeurtsGameForge/operations.json"));
                if (JsonUtility.FromJson<Status>(record).state != 2) throw new Exception("Self-removal outcome was not recorded as success: " + record);
                File.AppendAllText(Evidence, "PASS Actual God package removed, its settings deleted, successful outcome persisted across code removal, Documentation/Odin/Quantum Console retained.\n" + record);
                SessionState.SetInt(Key, 0); EditorApplication.Exit(0);
            }
        }
        catch (Exception error) { File.AppendAllText(Evidence, "FAIL " + error); SessionState.SetInt(Key, 0); Debug.LogException(error); EditorApplication.Exit(1); }
    }
    [Serializable] private sealed class Status { public int state = 0; }
    private static void Remove(string id)
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies().Single(item => item.GetName().Name == "Geurts.GameForge.God.Editor");
        var operationsType = assembly.GetType("Geurts.GameForge.God.Editor.PackageOperations");
        var operations = operationsType.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
        var jobType = assembly.GetType("Geurts.GameForge.God.Editor.PackageJob");
        var job = Activator.CreateInstance(jobType);
        jobType.GetField("id").SetValue(job, id);
        jobType.GetField("name").SetValue(job, id);
        jobType.GetField("remove").SetValue(job, true);
        var jobs = Array.CreateInstance(jobType, 1); jobs.SetValue(job, 0);
        if (!(bool)operationsType.GetMethod("Begin").Invoke(operations, new object[] { jobs, true })) throw new Exception("Removal did not start.");
        _next = EditorApplication.timeSinceStartup + 5;
        File.AppendAllText(Evidence, "Started confirmed removal: " + id + "\n");
    }
}
