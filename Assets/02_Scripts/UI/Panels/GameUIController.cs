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
    [Header("Components")]
    [SerializeField] private MenualPopup menualPopup;
    [ SerializeField] private IDCardDisplay idCardDisplay;

    [Header("Buttons")]
    [SerializeField] private Button permitButton; // 출입 증명서 버튼
    [SerializeField] private Button manualButton; // 메뉴얼 버튼
    [SerializeField] private Button pauseButton;   // Pass 버튼
    [SerializeField] private Button tutorialButton;  // Eject 버튼

    [Header("Content")]
    [SerializeField] public RectTransform npcWindow;   // NPC 스프라이트 이미지
    
    /// Event ///
    public static Action<bool> OnDecideResult; // 감정 표현 변경 이벤트

    public void Awake()
    {
        menualPopup = FindObjectOfType<MenualPopup>();
        idCardDisplay = FindObjectOfType<IDCardDisplay>();
    }

    public void Start()
    {
        
    }

    /* 인게임 UI 패널 초기화 */
    public void InitPanel()
    {
        idCardDisplay.UpdateNPCInfo(); // NPC 정보 업데이트
        
        // 버튼 이벤트 연결 (유니티 이벤트 리플렉션 호출 우회를 위한 람다식 사용)
        permitButton.onClick.AddListener(() => ((IPanelBase)this).OnPermitButton());
        manualButton.onClick.AddListener(() => ((IPanelBase)this).OnManualButton());
        pauseButton.onClick.AddListener(() => ((IPanelBase)this).OnPauseButton());
        tutorialButton.onClick.AddListener(() => ((IPanelBase)this).OnTutorialButton());
    }

    /* Pass 버튼을 눌렀을 시 */
    public void OnPassButton()
    {
        OnDecideResult?.Invoke(true);
    }

    /* Eject 버튼을 눌렀을 시 */
    public void OnEjectButton()
    {
        OnDecideResult?.Invoke(false);
    }
}
