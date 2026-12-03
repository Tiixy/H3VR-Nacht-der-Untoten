using System;
using System.Reflection;
using UnityEditor;

// Keep this file inside NachtDesktopTest/Editor.
// MeatKit's PlayHelper otherwise disables our camera after Awake and creates
// a fixed EditorVRCamera. The desktop preview already supplies its own camera.
[InitializeOnLoad]
public static class NachtDesktopCameraFix
{
    private const string PreviewKey = "Ticksy.NachtDesktopTest.PreviewScene";

    static NachtDesktopCameraFix()
    {
        // Runs after the play-mode domain reload and before runtime startup.
        // Apply only while our isolated preview is pending/active.
        if (string.IsNullOrEmpty(EditorPrefs.GetString(PreviewKey, ""))) return;
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type helper = assembly.GetType("PlayHelper", false);
            if (helper == null) continue;
            FieldInfo enabled = helper.GetField("Enabled", BindingFlags.Public | BindingFlags.Static);
            if (enabled != null && enabled.FieldType == typeof(bool))
            {
                enabled.SetValue(null, false);
                UnityEngine.Debug.Log("Nacht desktop test: MeatKit VR preview disabled for this session.");
            }
            else
            {
                UnityEngine.Debug.LogWarning("Nacht desktop test: this MeatKit PlayHelper has no public Enabled toggle.");
            }
            break;
        }
    }
}
