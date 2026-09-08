// IMPORTANT: This script must comply with GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeDocumentation/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
// Copy to the isolated validation project's Assets/Validation (not Editor).
using System;
using System.Collections;
using System.IO;
using Geurts.GameForge.God;
using QFSW.QC;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class GeurtsGodPlayerProbe : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(3);
        string output = Path.Combine(Application.dataPath, "../runtime-evidence.txt");
        bool ready = true;
        try
        {
            if (BrickHost.Current?.Find(BrickHost.GodId)?.Status != BRICK_STATUS.RUNNING) throw new Exception("God is not running in the player.");
            var console = FindAnyObjectByType<QuantumConsole>();
            if (!console) throw new Exception("The real Quantum Console prefab did not initialize.");
            const string marker = "Geurts player Quantum Console integration verified";
            GodLog.Info(marker);
        }
        catch (Exception error) { ready = false; File.WriteAllText(output, "FAIL " + error); Debug.LogException(error); Application.Quit(1); }
        if (!ready) yield break;
        yield return new WaitForSeconds(1);
        try
        {
            var console = FindAnyObjectByType<QuantumConsole>();
            if (!console.GetConsoleText().Contains("Geurts player Quantum Console integration verified")) throw new Exception("God's log did not reach Quantum Console.");
            string result = QuantumConsoleProcessor.InvokeCommand("GeurtsGameForge.ListBricks") as string;
            if (result == null || !result.Contains("Geurts Game Forge God")) throw new Exception("God's Quantum Console command failed.");
            const string id = "com.geurts.gameforge.diagnostics";
            if (BrickHost.Current.Find(id) == null) throw new Exception("Diagnostics was stripped or failed discovery.");
            BrickHost.Current.SetEnabled(id, false);
            if (BrickHost.Current.Find(id).Status != BRICK_STATUS.DISABLED) throw new Exception("Runtime disable failed.");
            BrickHost.Current.SetEnabled(id, true);
            if (BrickHost.Current.Find(id).Status != BRICK_STATUS.RUNNING) throw new Exception("Runtime enable failed.");
            string test = QuantumConsoleProcessor.InvokeCommand("GeurtsGameForge.Diagnostics.TestLog") as string;
            if (string.IsNullOrEmpty(test)) throw new Exception("Diagnostics test action failed.");
            var playerObject = new GameObject("Input focus validation");
            playerObject.SetActive(false);
            var input = playerObject.AddComponent<PlayerInput>();
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var gameplay = asset.AddActionMap("Gameplay");
            gameplay.AddAction("Move", binding: "<Keyboard>/w");
            input.actions = asset;
            input.defaultActionMap = "Gameplay";
            playerObject.SetActive(true);
            input.SwitchCurrentActionMap("Gameplay");
            var activeMap = input.currentActionMap;
            if (activeMap == null || !activeMap.enabled) throw new Exception("Gameplay input setup failed.");
            console.Activate();
            if (!console.IsActive) throw new Exception("Developer console activation failed.");
            if (activeMap.enabled) throw new Exception("Console did not pause gameplay input.");
            console.Deactivate();
            if (!activeMap.enabled) throw new Exception("Console did not restore gameplay input.");
            File.WriteAllText(output, "PASS God and Diagnostics discovery, runtime enable/disable, real Quantum Console log capture, both command invocations, console activation and PlayerInput pause/resume.\n" + result);
            Application.Quit(0);
        }
        catch (Exception error) { File.WriteAllText(output, "FAIL " + error); Debug.LogException(error); Application.Quit(1); }
    }
}
