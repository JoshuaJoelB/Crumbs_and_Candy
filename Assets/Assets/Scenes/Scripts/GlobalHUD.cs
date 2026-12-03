using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GlobalHUD : MonoBehaviour
{

    public static GlobalHUD Instance;

    [Header("Settings")]
    public string[] hiddenScenes = { "MainMenu", "ScarecrowBattleScene", "WillOWispBattleScene", "PorcelainDollBattleScene", "WerewolfBattleScene", "WitchBattleScene" };

    [Header("UI References")]
    public TMP_Text coinsText;
    public Slider hpSlider;
    public TMP_Text hpText;
    public Slider manaSlider;
    public TMP_Text manaText;

    private int lastCoins = int.MinValue;
    private int lastHp = int.MinValue;
    private int lastMaxHp = int.MinValue;
    private int lastMana = int.MinValue;
    private int lastMaxMana = int.MinValue;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ResolveUIReferences();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        ResolveUIReferences();
        UpdateVisibility(SceneManager.GetActiveScene().name);
        RefreshHUD(force: true);
    }

    void Update()
    {
        if (Application.isPlaying)
        {
            RefreshHUD(force: false);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateVisibility(scene.name);
        RefreshHUD(force: true);
    }

    private void UpdateVisibility(string sceneName)
    {
        if (transform.childCount == 0) return;

        bool shouldHide = false;
        foreach (string hiddenScene in hiddenScenes)
        {
            if (sceneName == hiddenScene)
            {
                shouldHide = true;
                break;
            }
        }

        transform.GetChild(0).gameObject.SetActive(!shouldHide);
    }

    private void ResolveUIReferences()
    {
        if (transform.childCount == 0) return;
        Transform hudRoot = transform.GetChild(0);

        if (coinsText == null)
        {
            Transform balanceCoins = hudRoot.Find("BalanceCoins/Text (TMP)");
            if (balanceCoins != null) coinsText = balanceCoins.GetComponent<TMP_Text>();
        }

        if (hpSlider == null)
        {
            Transform hpObj = hudRoot.Find("hpSlider");
            if (hpObj != null) hpSlider = hpObj.GetComponent<Slider>();
        }

        if (hpText == null && hpSlider != null)
        {
            Transform hpLabel = hpSlider.transform.Find("Text (TMP) (1)");
            if (hpLabel == null) hpLabel = hpSlider.transform.Find("Text (TMP)");
            if (hpLabel != null) hpText = hpLabel.GetComponent<TMP_Text>();
        }

        if (manaSlider == null)
        {
            Transform manaObj = hudRoot.Find("manaSlider");
            if (manaObj != null) manaSlider = manaObj.GetComponent<Slider>();
        }

        if (manaText == null && manaSlider != null)
        {
            Transform manaLabel = manaSlider.transform.Find("Text (TMP)");
            if (manaLabel != null) manaText = manaLabel.GetComponent<TMP_Text>();
        }
    }

    public void RefreshHUD(bool force = false)
    {
        int coins = PlayerProfile.coins;
        int hp;
        int maxHp;
        int mana;
        int maxMana;

        if (GameStatsManager.Instance != null)
        {
            StatBlock stats = GameStatsManager.Instance.playerStats;
            maxHp = Mathf.Max(1, stats.maxHp);
            hp = Mathf.Clamp(stats.hp, 0, maxHp);
            maxMana = Mathf.Max(1, stats.maxStamina);
            mana = Mathf.Clamp(stats.stamina, 0, maxMana);
        }
        else if (PlayerPrefs.HasKey("save_exists"))
        {
            maxHp = Mathf.Max(1, PlayerPrefs.GetInt("p_maxHp", PlayerProfile.MaxHp));
            hp = Mathf.Clamp(PlayerPrefs.GetInt("p_hp", maxHp), 0, maxHp);
            maxMana = Mathf.Max(1, PlayerPrefs.GetInt("p_maxStamina", 5));
            mana = Mathf.Clamp(PlayerPrefs.GetInt("p_stamina", maxMana), 0, maxMana);
        }
        else
        {
            maxHp = Mathf.Max(1, PlayerProfile.MaxHp);
            hp = maxHp;
            maxMana = 5;
            mana = 5;
        }

        if (force || coins != lastCoins)
        {
            lastCoins = coins;
            if (coinsText != null)
                coinsText.text = $"{coins} Coins";
        }

        if (force || hp != lastHp || maxHp != lastMaxHp)
        {
            lastHp = hp;
            lastMaxHp = maxHp;
            if (hpSlider != null)
            {
                hpSlider.wholeNumbers = true;
                hpSlider.minValue = 0;
                hpSlider.maxValue = maxHp;
                hpSlider.value = hp;
            }
            if (hpText != null)
                hpText.text = $"{hp}/{maxHp}";
        }

        if (force || mana != lastMana || maxMana != lastMaxMana)
        {
            lastMana = mana;
            lastMaxMana = maxMana;
            if (manaSlider != null)
            {
                manaSlider.wholeNumbers = true;
                manaSlider.minValue = 0;
                manaSlider.maxValue = maxMana;
                manaSlider.value = mana;
            }
            if (manaText != null)
                manaText.text = $"{mana}/{maxMana}";
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}