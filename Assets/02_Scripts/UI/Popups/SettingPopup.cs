/// <summary>
/// 환경 설정 팝업을 관리하는 스크립트입니다.
/// 환경 설정 팝업의 UI 요소들을 관리하고 창 닫기 기능을 구현합니다.
/// 현재는 창 닫기 기능만 구현되어 있으며, 이후 볼륨 조절, 전체화면 버튼 등의 기능이 추가될 예정입니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPopup : DataConector, IPopupBase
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
        ((IPopupBase)this).ClosePopup();
    }
}
