/// <summary>
/// 메인 화면의 UI를 관리하는 스크립트 입니다.
/// 메인 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainUIController : DataConector, IPanelBase
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button creditButton;
    [SerializeField] private Button quitButton;

    public void Start()
    {
        // 세이브 데이터가 없으면 이어하기 버튼 비활성화
        if (loadButton != null)
        {
            loadButton.interactable = IsSaveDataExisting();
        }

        // 게임 시작 버튼: 저장 데이터가 있으면 확인 팝업, 없으면 바로 시작
        startButton.onClick.AddListener(() => 
        {
            if (IsSaveDataExisting())
                IPanelBase.OnPopupRequested?.Invoke(UIType.NoticeNewGame);
            else
            {
                IPopupBase.RequestResetGame(); // 데이터 초기화 요청
                DataConector.RequestStartGame();
            }
        });
        loadButton.onClick.AddListener(() => DataConector.RequestLoadGame());
        settingButton.onClick.AddListener(() => IPanelBase.OnPopupRequested?.Invoke(UIType.Settings));
        creditButton.onClick.AddListener(() => IPanelBase.OnPopupRequested?.Invoke(UIType.Credit));
        quitButton.onClick.AddListener(() => IPanelBase.OnPopupRequested?.Invoke(UIType.NoticeQuit));
    }
}