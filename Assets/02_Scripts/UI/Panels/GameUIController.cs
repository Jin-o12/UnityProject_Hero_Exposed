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
using UnityEngine.EventSystems;

public class GameUIController : DataConector, IPanelBase
{
    [Header("Components")]
    [SerializeField] private MenualPopup menualPopup;
    [ SerializeField] private IDCardDisplay idCardDisplay;

    [Header("Buttons")]
    [SerializeField] private Button permitButton; // 출입 증명서 버튼
    [SerializeField] private Button manualButton; // 메뉴얼 버튼
    [SerializeField] private Button passButton;   // Pass 버튼
    [SerializeField] private Button ejectButton;  // Eject 버튼
    [SerializeField] private Button pauseButton;   // 일시정지 버튼
    [SerializeField] private Button tutorialButton;  // 튜토리얼 버튼

    private bool isInputBlocked = false;        // 입력 차단 여부

    // 리스너 참조 저장 (제거/추가를 위해) - UnityAction 타입 사용
    private UnityEngine.Events.UnityAction permitListener;
    private UnityEngine.Events.UnityAction manualListener;
    private UnityEngine.Events.UnityAction passListener;
    private UnityEngine.Events.UnityAction ejectListener;

    [Header("Content")]
    [SerializeField] public RectTransform npcWindow;   // NPC 스프라이트 이미지
    
    /// Event ///
    public static Action<bool> OnDecideResult; // 감정 표현 변경 이벤트

    public void Awake()
    {
        menualPopup = FindObjectOfType<MenualPopup>();
        idCardDisplay = FindObjectOfType<IDCardDisplay>();
        InitPanel();
    }

    public void Start()
    {
        
    }

    /* 인게임 UI 패널 초기화 */
    public void InitPanel()
    {
        idCardDisplay.UpdateNPCInfo(); // NPC 정보 업데이트
        
        // 버튼 이벤트 연결 (리스너를 필드에 저장하고 등록)
        permitListener = () => {
            ((IPanelBase)this).OnPermitButton();
            DeselectButton();
        };
        manualListener = () => {
            ((IPanelBase)this).OnManualButton();
            DeselectButton();
        };
        passListener = () => {
            OnPassButton();
            DeselectButton();
        };
        ejectListener = () => {
            OnEjectButton();
            DeselectButton();
        };

        permitButton.onClick.AddListener(permitListener);
        manualButton.onClick.AddListener(manualListener);
        passButton.onClick.AddListener(passListener);
        ejectButton.onClick.AddListener(ejectListener);
        pauseButton.onClick.AddListener(() => {
            ((IPanelBase)this).OnPauseButton();
            DeselectButton();
        });
        tutorialButton.onClick.AddListener(() => {
            ((IPanelBase)this).OnTutorialButton();
            DeselectButton();
        });
    }

    /* Pass 버튼을 눌렀을 시 */
    public void OnPassButton()
    {
        if(isInputBlocked) return; // 입력이 차단된 경우 동작하지 않음
        OnDecideResult?.Invoke(true);
    }

    /* Eject 버튼을 눌렀을 시 */
    public void OnEjectButton()
    {   
        if(isInputBlocked) return; // 입력이 차단된 경우 동작하지 않음
        OnDecideResult?.Invoke(false);
    }

    /// 클릭 후 버튼의 포커스를 해제합니다.
    private void DeselectButton()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void BlockInput(bool isBlocked)
    {
        isInputBlocked = isBlocked;

        // InitPanel이 호출되지 않았으면 리스너가 null이므로 체크
        if (permitListener == null || manualListener == null || passListener == null || ejectListener == null)
        {
            Debug.LogWarning("리스너가 초기화되지 않았습니다. InitPanel이 호출되었는지 확인하세요.");
            return;
        }

        if (isBlocked)
        {
            // 리스너 제거 (버튼은 보이지만 이벤트만 못 듣게 함)
            permitButton.onClick.RemoveListener(permitListener);
            manualButton.onClick.RemoveListener(manualListener);
            passButton.onClick.RemoveListener(passListener);
            ejectButton.onClick.RemoveListener(ejectListener);
        }
        else
        {
            // 리스너 다시 추가
            permitButton.onClick.AddListener(permitListener);
            manualButton.onClick.AddListener(manualListener);
            passButton.onClick.AddListener(passListener);
            ejectButton.onClick.AddListener(ejectListener);
        }
    }
}
