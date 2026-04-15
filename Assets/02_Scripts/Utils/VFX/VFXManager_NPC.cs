using UnityEngine;

public class VFXManager_NPC : MonoBehaviour
{
    public static VFXManager_NPC Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    
}
