using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Main menu and classic/tutorial outcomes.</summary>
public sealed class GameMenuUI : MonoBehaviour
{
    public enum MenuType { Main, Victory, GameOver }
    public MenuType menuType;

    private void OnGUI()
    {
        float scale = Mathf.Min(Screen.width / ShadowGameTuning.ReferenceScreenWidth, Screen.height / ShadowGameTuning.ReferenceScreenHeight);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - ShadowGameTuning.ReferenceScreenWidth * scale) * .5f,
            (Screen.height - ShadowGameTuning.ReferenceScreenHeight * scale) * .5f, 0f), Quaternion.identity, new Vector3(scale, scale, 1f));
        GUI.Box(new Rect(270, 105, 740, 500), "");
        GUIStyle title = new GUIStyle(GUI.skin.label) { fontSize = 52, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        title.normal.textColor = new Color(.35f, .94f, .90f);
        GUIStyle body = new GUIStyle(GUI.skin.label) { fontSize = 23, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        body.normal.textColor = Color.white;
        GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 25, fontStyle = FontStyle.Bold };
        GameSession session = GameSession.Instance;

        if (menuType == MenuType.Main)
        {
            GUI.Label(new Rect(320, 125, 640, 76), "SHADOW SWITCH", title);
            GUI.Label(new Rect(330, 195, 620, 59), "Homework 7 | Choose any level", body);
            if (GUI.Button(new Rect(455, 259, 370, 57), "OPENING / TUTORIAL", button))
            {
                ShadowCampaignProgress.LeaveCampaign();
                OpenIfAvailable("ShadowTutorial");
            }
            if (GUI.Button(new Rect(455, 327, 370, 57), "EASY - FIRST BRIDGE", button))
                ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.FirstStage, ShadowCampaignProgress.Difficulty.Apprentice);
            if (GUI.Button(new Rect(455, 395, 370, 57), "MEDIUM - LOST ARCHIVE", button))
                ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.ArchiveStage, ShadowCampaignProgress.Difficulty.Explorer);
            if (GUI.Button(new Rect(455, 463, 370, 57), "HARD - GREY WARDEN", button))
                ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.FinalStage, ShadowCampaignProgress.Difficulty.Keeper);
            if (GUI.Button(new Rect(455, 535, 370, 40), "STORY CAMPAIGN", button))
                OpenIfAvailable("ShadowCampaignHub");
        }
        else if (menuType == MenuType.Victory)
        {
            GUI.Label(new Rect(320, 130, 640, 85), "LEVEL COMPLETE!", title);
            GUI.Label(new Rect(320, 225, 640, 110),
                "Crystals: " + session.crystalsCollected + "   Energy left: " +
                session.remainingEnergy.ToString("0") + "%\nTime: " +
                session.elapsedSeconds.ToString("0.0") + "s   Attempts: " + session.totalAttempts, body);
            if (GUI.Button(new Rect(470, 350, 340, 65), "PLAY AGAIN", button))
                OpenIfAvailable(session.LastPlayedScene);
            if (GUI.Button(new Rect(470, 442, 340, 65), "MAIN MENU", button))
                SceneManager.LoadScene("MainMenu");
        }
        else
        {
            GUI.Label(new Rect(320, 130, 640, 85), "GAME OVER", title);
            GUI.Label(new Rect(320, 225, 640, 110),
                "The player fell, or time ran out.\nAim the light before crossing the bridge!", body);
            if (GUI.Button(new Rect(470, 350, 340, 65), "RETRY", button))
                OpenIfAvailable(session.LastPlayedScene);
            if (GUI.Button(new Rect(470, 442, 340, 65), "MAIN MENU", button))
                SceneManager.LoadScene("MainMenu");
        }
        GUI.matrix = Matrix4x4.identity;
    }

    private static void OpenIfAvailable(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName)) SceneManager.LoadScene(sceneName);
        else Debug.LogWarning("Missing scene " + sceneName + ". Run Shadow Switch > Install Campaign if needed.");
    }
}
