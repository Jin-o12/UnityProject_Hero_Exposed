/// <summary>
/// 일시정지 팝업을 관리하는 스크립트 입니다.
/// 현재 게임 재게, 설정 팝업으로 이동, 게임 종료 안내 팝업으로 이동 기능이 구현되어 있습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PausePopup : MonoBehaviour, IPopupBase
{
    [Header("UI Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    void Start()
    {
        resumeButton.onClick.AddListener(OnResumeButtonClicked);
        settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        quitButton.onClick.AddListener(OnQuitButtonClicked);
    }

    private void OnResumeButtonClicked()
    {
        ((IPopupBase)this).ClosePopup();
    }

    private void OnSettingsButtonClicked()
    {
        IPanelBase.OnPopupRequested?.Invoke(UIType.Settings);
    }

    private void OnQuitButtonClicked()
    {
        IPanelBase.OnPopupRequested?.Invoke(UIType.NoticeMainMenu);
    }
}
