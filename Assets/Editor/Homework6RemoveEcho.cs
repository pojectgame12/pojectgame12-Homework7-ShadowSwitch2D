#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Homework6RemoveEcho
{
    [MenuItem("Homework 6/Remove EchoShift from project")]
    public static void Remove()
    {
        if (EditorApplication.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!EditorUtility.DisplayDialog("Remove EchoShift", "Remove EchoShift assets from this Homework6 copy? Keep your Homework5 backup for the standalone game.", "Remove", "Cancel")) return;
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(s => s.path != "Assets/Scenes/EchoShift.unity").ToArray();
        string[] paths = { "Assets/Scenes/EchoShift.unity", "Assets/EchoShift", "Assets/Scripts/EchoShift", "Assets/StreamingAssets/echo-liveops.json", "Assets/Editor/Homework4EchoShiftBuilder.cs", "Assets/Editor/Homework4AllGamesBuildExporter.cs" };
        bool ok = true;
        foreach (string path in paths)
            if (System.IO.File.Exists(path) || System.IO.Directory.Exists(path))
                if (!AssetDatabase.DeleteAsset(path)) { Debug.LogError("Could not remove " + path); ok = false; }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (ok) Debug.Log("EchoShift removed from Homework6. Shadow Switch scenes preserved.");
    }
}
#endif
