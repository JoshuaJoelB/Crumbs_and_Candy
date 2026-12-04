using UnityEngine;

/// <summary>
/// Automatically wipes all saved player data the first time a new build runs
/// so every new build starts with default stats (Health 100, Mana 0/5, Coins 0).
/// </summary>
public static class BuildDataReset
{
    private const string BuildGuidKey = "last_build_guid";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetOnNewBuild()
    {
        if (Application.isEditor) return;

        string currentBuildGuid = Application.buildGUID;
        if (string.IsNullOrEmpty(currentBuildGuid)) return;

        string savedBuildGuid = PlayerPrefs.GetString(BuildGuidKey, "");
        if (savedBuildGuid == currentBuildGuid) return;

        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetString(BuildGuidKey, currentBuildGuid);
        PlayerPrefs.Save();

        PlayerProfile.ResetData();
        PlayerCardData.ResetData();

        BattleTransfer.defeated.Clear();
        BattleTransfer.enemyId = "ScarecrowEnemy001";
        BattleTransfer.enemyKey = "";
        BattleTransfer.explorationScene = "ExplorationScene";
        BattleTransfer.playerReturnPosition = Vector3.zero;
        BattleTransfer.hasReturnPosition = false;

        NPCBattleTrigger.ResetBattleLoading();
        ShopDatabase.ResetStock();

        Debug.Log("[BuildDataReset] New build detected; all player data reset.");
    }
}
