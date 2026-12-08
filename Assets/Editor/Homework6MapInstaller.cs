#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Builds distinct authored layouts in existing campaign scenes. Re-running is safe.</summary>
public static class Homework6MapInstaller
{
    private const string RootName = "HW6_MapGeometry";
    private const string SceneFolder = "Assets/Scenes/";
    private const string BackupFolder = "Assets/HW6_MapBackups";
    private static readonly Color EasyColor = new Color(.35f, .85f, .8f);
    private static readonly Color MediumColor = new Color(.55f, .65f, 1f);
    private static readonly Color HardColor = new Color(.95f, .4f, .55f);

    [MenuItem("Homework 6/Upgrade three level maps")]
    public static void Install()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Sprite stone = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/StoneTile.png");
        Sprite crystal = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Crystal.png");
        if (stone == null || crystal == null) { Debug.LogError("HW6: Missing artwork."); return; }
        for (int stage = 1; stage <= 3; stage++)
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "ShadowStage" + stage + ".unity") == null)
            { Debug.LogError("HW6: Missing campaign stage " + stage); return; }
        if (!AssetDatabase.IsValidFolder(BackupFolder)) AssetDatabase.CreateFolder("Assets", "HW6_MapBackups");
        for (int stage = 1; stage <= 3; stage++)
        {
            string filename = "ShadowStage" + stage + ".unity";
            string path = SceneFolder + filename;
            string backup = BackupFolder + "/" + filename;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(backup) == null && !AssetDatabase.CopyAsset(path, backup))
            { Debug.LogError("HW6: Backup failed: " + path); return; }
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            GameObject second = GameObject.Find("Campaign_SecondCrystal");
            if (stage > 1 && second == null) { Debug.LogError("HW6: Missing second crystal in " + filename); return; }
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;
            if (stage == 1)
            {
                // Wide optional practice step; the original bridge remains unchanged.
                Platform(root, stone, "Practice step", new Vector2(-7.7f, -2.7f), new Vector2(1.6f, .35f), EasyColor);
                Beacon(root, crystal, new Vector2(-4.9f, -1.4f), EasyColor);
            }
            else if (stage == 2)
            {
                // Raised archive shelf: the second required crystal is above ground level.
                Platform(root, stone, "Archive lower step", new Vector2(3.5f, -2.15f), new Vector2(1.45f, .35f), MediumColor);
                Platform(root, stone, "Archive upper shelf", new Vector2(5.35f, -1.25f), new Vector2(1.65f, .35f), MediumColor);
                second.transform.position = new Vector3(5.35f, -.65f, 0f);
                Beacon(root, crystal, new Vector2(5.35f, .15f), MediumColor);
            }
            else
            {
                // Narrower ascending ledges after the existing moving sentinel.
                Platform(root, stone, "Warden first ledge", new Vector2(3.25f, -2.15f), new Vector2(.95f, .35f), HardColor);
                Platform(root, stone, "Warden second ledge", new Vector2(4.85f, -1.25f), new Vector2(.85f, .35f), HardColor);
                Platform(root, stone, "Warden upper ledge", new Vector2(6.45f, -.35f), new Vector2(.8f, .35f), HardColor);
                second.transform.position = new Vector3(6.45f, .25f, 0f);
                Beacon(root, crystal, new Vector2(6.45f, 1.05f), HardColor);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) { Debug.LogError("HW6: Save failed: " + path); return; }
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(SceneFolder + "MainMenu.unity", OpenSceneMode.Single);
        Debug.Log("HW6: Three level maps upgraded. Original scenes backed up in " + BackupFolder);
    }

    private static void Platform(Transform root, Sprite sprite, string name, Vector2 position, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.transform.position = position;
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;
        renderer.color = color;
        renderer.sortingOrder = 8;
        BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
        collider.size = size;
    }

    private static void Beacon(Transform root, Sprite sprite, Vector2 position, Color color)
    {
        GameObject go = new GameObject("Animated decorative beacon");
        go.transform.SetParent(root, false);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * .28f;
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = 19;
        go.AddComponent<ShadowMapPulse>();
    }
}
#endif
