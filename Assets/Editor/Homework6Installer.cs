#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates a separate tutorial from the classic level without modifying its source.</summary>
public static class Homework6Installer
{
    private const string Source = "Assets/Scenes/Level02.unity";
    private const string Target = "Assets/Scenes/ShadowTutorial.unity";
    [MenuItem("Homework 6/Install opening tutorial")]
    public static void Install()
    {
        if (EditorApplication.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Target) == null && !AssetDatabase.CopyAsset(Source, Target))
        { Debug.LogError("Cannot copy Level02 to ShadowTutorial."); return; }
        Scene scene = EditorSceneManager.OpenScene(Target, OpenSceneMode.Single);
        if (Object.FindFirstObjectByType<ShadowTutorial>() == null)
            new GameObject("Homework6_Tutorial").AddComponent<ShadowTutorial>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int index = scenes.FindIndex(s => s.path == Target);
        if (index < 0) scenes.Add(new EditorBuildSettingsScene(Target, true));
        else scenes[index] = new EditorBuildSettingsScene(Target, true);
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Homework 6 tutorial installed. Open MainMenu and press Play.");
    }
}
#endif
