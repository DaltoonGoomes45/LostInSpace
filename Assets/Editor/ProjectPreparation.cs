using System;
using System.IO;
using UnityEditor;
using Unity.CodeEditor;
using UnityEngine;

// Editor-only setup for the academic project's first stage. No runtime behavior.
internal static class ProjectPreparation
{
    [MenuItem("Tools/Lost in Space/Apply Stage 01 Settings")]
    private static void Apply()
    {
        PlayerSettings.companyName = "Adalton Gomes Gerino";
        PlayerSettings.productName = "Lost in Space";
        PlayerSettings.bundleVersion = "1.0.0";
        AssetDatabase.SaveAssets();

        string editor = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
            "Programs", "Microsoft VS Code", "Code.exe");
        if (File.Exists(editor))
        {
            CodeEditor.SetExternalScriptEditor(editor);
            CodeEditor.CurrentEditor.SyncAll();
        }

        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/Stage01Preparation.txt",
            "Unity: " + Application.unityVersion + "\n" +
            "Assets: " + Application.dataPath + "\n" +
            "Company: " + PlayerSettings.companyName + "\n" +
            "Product: " + PlayerSettings.productName + "\n" +
            "Version: " + PlayerSettings.bundleVersion + "\n" +
            "External editor: " + EditorPrefs.GetString("kScriptsDefaultApp") + "\n" +
            "Compilation failed: " + EditorUtility.scriptCompilationFailed + "\n");
        Debug.Log("Stage 01 preparation applied. See Logs/Stage01Preparation.txt.");
    }
}
