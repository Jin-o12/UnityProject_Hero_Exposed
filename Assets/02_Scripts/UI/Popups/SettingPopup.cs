using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPopup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼
    
    // 볼륨 조절, 전체화면 버튼 추가 예정

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        UIManager.instance.ClosePopup();
    }
}
