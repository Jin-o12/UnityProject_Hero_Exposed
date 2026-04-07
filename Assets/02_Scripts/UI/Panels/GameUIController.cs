// /// <summary>
// /// 인게임 화면의 메인 UI를 관리하는 스크립트 입니다.
// /// 게임 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
// /// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.U2D;

public class GameUIController : DataConector, IPanelBase
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text npcNameInfo; // NPC 정보 표시하는 텍스트
    //[SerializeField] private Image npcStandingImage; // NPC 스텐딩 이미지

    [Header("Components")]
    [SerializeField] private MenualPopup menualPopup;

    [Header("Buttons")]
    [SerializeField] private Button permitButton; // 출입 증명서 버튼
    [SerializeField] private Button manualButton; // 메뉴얼 버튼
    
    /// Event ///
    public static Action<bool> OnDecideResult; // 감정 표현 변경 이벤트

    

    private void Start()
    {
        permitButton.onClick.AddListener(((IPanelBase)this).OnPermitButton);
        manualButton.onClick.AddListener(((IPanelBase)this).OnManualButton);
    }

    /* Pass 버튼을 눌렀을 시 */
    public void OnPassButton()
    {
        Debug.Log("Pass 버튼이 눌렸습니다.");
        OnDecideResult?.Invoke(true);
    }

    /* Eject 버튼을 눌렀을 시 */
    public void OnEjectButton()
    {
        OnDecideResult?.Invoke(false);
    }

    /* NPC 정보 업데이트 */
    public void UpdateNPCInfo()
    {
        CharacterData npcInfo = GetSessionData().nowNpcInfo; // 현재 NPC 정보 가져오기
        npcNameInfo.text = $"Name: {npcInfo.idCard.name}\nRace: {npcInfo.idCard.race}\nPosition: {npcInfo.idCard.position}";

        //loadedAtlas = Resources.Load<SpriteAtlas>(npcInfo.standingImage); // 스텐딩 이미지 업데이트

    
        // 출입 허가증 업데이트
    }
}
