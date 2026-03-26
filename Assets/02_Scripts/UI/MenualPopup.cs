using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenualPopup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        UIManager.instance.ClosePopup();
    }
}
