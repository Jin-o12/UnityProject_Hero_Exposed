/// <summary>
/// 크레딧 팝업을 관리하는 스크립트입니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraditPopup : DataConector, IPopupBase
{    
    [Header("UI Elements")]
    [SerializeField] private Button closeButton;          // 닫기 버튼

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }
    
    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }
}
