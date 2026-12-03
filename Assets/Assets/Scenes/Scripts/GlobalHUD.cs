using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalHUD : MonoBehaviour
{

    public static GlobalHUD Instance;

    [Header("Settings")]
    public string[] hiddenScenes = { "MainMenu", "ScarecrowBattleScene", "WillOWispBattleScene", "PorcelainDollBattleScene", "WerewolfBattleScene", "WitchBattleScene" };

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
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

        if (shouldHide)
            transform.GetChild(0).gameObject.SetActive(false);
        else
            transform.GetChild(0).gameObject.SetActive(true); 
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}