using UnityEngine;

public class HUDVisibilityController : MonoBehaviour
{
    [Header("HUD to Hide when Paused")]
    public GameObject hudToHide; 

    void Update()
    {
        if (PauseMenu.Instance == null || hudToHide == null) return;

        if (PauseMenu.Instance.IsPaused)
        {
            if (hudToHide.activeSelf)
                hudToHide.SetActive(false);
        }
        else
        {
            if (!hudToHide.activeSelf)
                hudToHide.SetActive(true);
        }
    }
}