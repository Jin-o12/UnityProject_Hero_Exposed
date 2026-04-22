/// <summary>
/// 튜토리얼 팝업을 관리하는 스크립트입니다.
/// 튜토리얼 팝업의 창 닫기 기능을 구현합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TutorialPopup : DataConector, IPopupBase
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼

    void OnEnable()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }

    void OnDisable()
    {
        closeButton.onClick.RemoveListener(OnClickClose);
    }

    void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }
}
