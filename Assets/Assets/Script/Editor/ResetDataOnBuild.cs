using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Clears Editor PlayerPrefs whenever a new build is started.
/// </summary>
public class ResetDataOnBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[ResetDataOnBuild] Cleared Editor PlayerPrefs before building.");
    }
}
