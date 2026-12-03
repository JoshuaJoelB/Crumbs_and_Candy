using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class VictoryRewardUI : MonoBehaviour
{
    [Header("Main UI")]
    public GameObject victoryPanel;
    public RectTransform panelToBounce; 
    public TMP_Text rewardText;

    [Header("Card Reward")]
    public Transform cardContainer; 
    public CardUI cardPrefab;       

    [Header("Buttons")]
    public Button continueButton;

    private BattleManager battleManager;
    private string currentRewardCardId;
    private CardUI spawnedCard;

    void Awake()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        battleManager = BattleManager.Instance != null ? BattleManager.Instance : FindAnyObjectByType<BattleManager>();
        BindContinueButton();
    }

    private void BindContinueButton()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(OnContinueClicked);
            continueButton.interactable = true;
        }
        else
        {
            Debug.LogError("Continue Button slot is EMPTY in the Inspector!");
        }
    }

    public void ShowVictory(int xp, int coins, string rewardCardId)
    {
        currentRewardCardId = rewardCardId;
        CardData data = !string.IsNullOrEmpty(rewardCardId) ? CardDatabase.Get(rewardCardId) : null;

        if (rewardText != null)
            rewardText.text = $"+{xp} XP   +{coins} Coins";
        
        if (spawnedCard != null) Destroy(spawnedCard.gameObject);

        if (data != null && cardPrefab != null && cardContainer != null)
        {
            CardUI prefabToUse = cardPrefab;
            if (CardPrefabManager.Instance != null)
                prefabToUse = CardPrefabManager.Instance.GetPrefab(data.cardClass, data.id) ?? cardPrefab;
                
            spawnedCard = Instantiate(prefabToUse, cardContainer);
            spawnedCard.Setup(new CardInstance(data), (c) => {});
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        BindContinueButton();

        if (victoryPanel != null) 
        {
            victoryPanel.SetActive(true);
            victoryPanel.transform.SetAsLastSibling();
            if (continueButton != null)
                continueButton.transform.SetAsLastSibling();
            if (panelToBounce != null)
                StartCoroutine(BounceEffect());
        }
    }

    IEnumerator BounceEffect()
    {
        Vector3 originalScale = Vector3.one;
        panelToBounce.localScale = Vector3.zero;

        float timer = 0f;
        float duration = 0.4f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime; // FIXED: Unscaled time so it works even if paused
            float progress = timer / duration;
            float scale = Mathf.Sin(progress * Mathf.PI * 1.5f) * 1.1f;
            panelToBounce.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }

        timer = 0f;
        duration = 0.1f;
        Vector3 overshootScale = panelToBounce.localScale;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float progress = timer / duration;
            panelToBounce.localScale = Vector3.Lerp(overshootScale, originalScale, progress);
            yield return null;
        }
        
        panelToBounce.localScale = originalScale; // Ensure it's exactly 1, 1, 1 at the end
    }

    public void OnContinueClicked()
    {
        Debug.Log("Continue Button was clicked successfully!");

        if (continueButton != null)
            continueButton.interactable = false;

        if (!string.IsNullOrEmpty(currentRewardCardId))
            CardCollection.AddCard(currentRewardCardId);

        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (battleManager == null)
            battleManager = BattleManager.Instance != null ? BattleManager.Instance : FindAnyObjectByType<BattleManager>();

        if (battleManager != null)
        {
            battleManager.StartCoroutine(battleManager.ReturnToExploration());
        }
        else
        {
            Debug.LogWarning("BattleManager not found! Loading return scene directly.");
            Time.timeScale = 1f;
            NPCBattleTrigger.ResetBattleLoading();
            SceneManager.LoadScene(BattleManager.ResolveReturnScene());
        }
    }
}