/// <summary>
/// 출입 허가증 팝업을 관리하는 스크립트입니다.
/// 출입 허가증 팝업의 UI 요소들을 관리하고 창 닫기 기능을 구현합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PermitPopup : DataConector, IPopupBase
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }
}
