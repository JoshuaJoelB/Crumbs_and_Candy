using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneUIController : MonoBehaviour
{
    [Header("UI to Hide/Show")]
    public GameObject hudPanel;

    [Header("Scenes where UI is HIDDEN")]
    public string[] hiddenScenes = { "MainMenu", "BattleScene", "WitchBattleScene", "ScarecrowBattleScene" }; 

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool shouldHide = false;
        foreach (string hiddenScene in hiddenScenes)
        {
            if (scene.name == hiddenScene)
            {
                shouldHide = true;
                break;
            }
        }

        if (hudPanel != null)
        {
            hudPanel.SetActive(!shouldHide);
        }
    }
}