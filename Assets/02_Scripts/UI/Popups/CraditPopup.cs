using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraditPopup : MonoBehaviour
{    
    [Header("UI Elements")]
    [SerializeField] private Button closeButton;          // 닫기 버튼

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }
    
    private void OnClickClose()
    {
        UIManager.instance.ClosePopup();
    }
}
