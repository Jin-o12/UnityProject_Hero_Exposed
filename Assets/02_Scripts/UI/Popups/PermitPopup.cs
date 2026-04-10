/// <summary>
/// 출입 허가증 팝업을 관리하는 스크립트입니다.
/// 출입 허가증 팝업의 UI 요소들을 관리하고 창 닫기 기능을 구현합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PermitPopup : DataConector, IPopupBase
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;        // 창 닫기 버튼

    [Header("Components")]
    [SerializeField] private GameObject idCardDisplayPos; // NPC ID 카드 디스플레이 오브젝트 위치
    [SerializeField] private GameObject idCardDisplay; // NPC ID 카드 디스플레이
    //[SerializeField] private Image npcIdCardImage;      // NPC ID 카드 이미지
    //[SerializeField] private Text npcNameText;         // NPC 이름 텍스트
    //[SerializeField] private Text npcRaceText;         // NPC 종족 텍스트
    //[SerializeField] private TMP_Text npcPositionText;     // NPC 직책 텍스트
    [SerializeField] private TMP_Text npcPurposeText;      // NPC 출입 목적 텍스트

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }

    void OnEnable()
    {
        // 팝업이 열릴 때마다 NPC 정보를 업데이트합니다.
        UpdateNPCInfo();
    }

    private void UpdateNPCInfo()
    {
        // NPC 정보를 가져와서 UI 요소에 반영합니다.
        var npcInfo = GetSessionData().nowNpcInfo;
        if (npcInfo != null)
        {
            // ID card 인스턴스 생성
            var idCardInstance = Instantiate(idCardDisplay, idCardDisplayPos.transform);


            //npcIdCardImage.sprite = npcInfo.idCardImage;
            //npcNameText.text = $"Name: {npcInfo.name}";
            //npcRaceText.text = $"Race: {npcInfo.race}";
            //npcPositionText.text = $"Position: {npcInfo.position}"; 
            npcPurposeText.text = $"출입 목적: {npcInfo.purpose}";
        }
    }
}
