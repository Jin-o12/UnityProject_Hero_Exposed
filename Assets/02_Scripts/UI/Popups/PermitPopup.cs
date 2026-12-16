/// <summary>
/// 출입 허가증 팝업을 관리하는 스크립트입니다.
/// 출입 허가증 팝업의 UI 요소들을 관리하고 창 닫기 기능을 구현합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using TMPro;

public class PermitPopup : DataConector, IPopupBase
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼

    [Header("Components")]
    [SerializeField] private GameObject idCardDisplayPos; // NPC ID 카드 디스플레이 오브젝트 위치
    [SerializeField] private GameObject idCardDisplay; // NPC ID 카드 디스플레이
    [SerializeField] private TMP_Text npcPurposeText;      // NPC 출입 목적 텍스트

    void OnEnable()
    {
        // 팝업이 열릴 때마다 NPC 정보를 업데이트합니다.
        UpdateNPCInfo();
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;

        // Finishing 상태(도장 연출 중)이면 닫기 버튼을 비활성화
        // → 플레이어가 연출 중 실수로 팝업을 닫지 않도록 방지
        GameState gameState = GetGameState();
        bool isAnimationMode = (gameState == GameState.Finishing);

        closeButton.gameObject.SetActive(!isAnimationMode);

        if (!isAnimationMode)
            closeButton.onClick.AddListener(OnClickClose);
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        // 팝업이 닫힐 때 리스너를 제거해 중복 등록 방지
        closeButton.onClick.RemoveListener(OnClickClose);
    }

    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }

    private void UpdateNPCInfo()
    {
        // NPC 정보를 가져와서 UI 요소에 반영합니다.
        var npcInfo = GetSessionData()?.nowNpcInfo;
        if (npcInfo != null)
        {
            // ID card 인스턴스 생성
            Instantiate(idCardDisplay, idCardDisplayPos.transform);
            // 출입 목적 출력
            npcPurposeText.text = npcInfo.DisplayPurpose;
        }
    }

    private void OnLocaleChanged(Locale locale)
    {
        var npcInfo = GetSessionData()?.nowNpcInfo;
        if (npcInfo != null)
            npcPurposeText.text = npcInfo.DisplayPurpose;
    }
}

