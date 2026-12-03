using UnityEngine;

public class PersistentUI : MonoBehaviour
{
    public static PersistentUI Instance; 

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}