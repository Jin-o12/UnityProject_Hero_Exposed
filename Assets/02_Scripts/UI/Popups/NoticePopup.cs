using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 확인, 취소 등의 단순 안내 및 선택 팝업을 관리하는 스크립트입니다.
/// </summary>
public class NoticePopup : DataConector, IPopupBase
{
    [Header("Popup Type")]
    [SerializeField] private UIType popupType;

    [Header("Text")]
    [SerializeField] private TMP_Text noticeText;

    [Header("Buttons")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    private void OnEnable()
    {
        confirmButton.onClick.AddListener(OnConfirmButtonClicked);
        cancelButton.onClick.AddListener(OnCancelButtonClicked);
    }

    public void InitNoticeText(UIType _popupType)
    {
        popupType = _popupType;
        // 팝업 종류에 따라 안내 텍스트를 미리 설정해둡니다.
        switch (popupType)
        {
            case UIType.NoticeNewGame:
                NewGameNoticeText();
                break;
            case UIType.NoticeQuit:
                QuitNoticeText();
                break;
            case UIType.NoticeMainMenu:
                MainMenuNoticeText();
                break;
        }
    }

    /* 확인 버튼 클릭 시 동작 */
    private void OnConfirmButtonClicked()
    {
        switch (popupType)
        {
            case UIType.NoticeNewGame:
                // 버튼을 눌렀을 때 실행될 진짜 동작 (새 게임 시작)
                IPopupBase.RequestResetGame();
                DataConector.RequestStartGame();
                break;

            case UIType.NoticeQuit:
                // 버튼 클릭 시 게임 종료 동작
                DataConector.RequestQuit();
                break;

            case UIType.NoticeMainMenu:
                // 버튼 클릭 시 메인 메뉴로 돌아가는 동작
                DataConector.RequestReturnToMainMenu();
                break;
        }

        // 동작 후 팝업 닫기
        ((IPopupBase)this).ClosePopup();
    }

    private void OnDisable()
    {
        // 리스너 해제 (메모리 누수 방지)
        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveListener(OnConfirmButtonClicked);
        }
        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveListener(OnCancelButtonClicked);
        }
    }

    /* 취소 버튼 클릭 시 동작 */
    private void OnCancelButtonClicked()
    {
        ((IPopupBase)this).ClosePopup();
    }

    private void NewGameNoticeText()
    {
        if (noticeText != null)
        {
            noticeText.text = "새 게임을 시작하시겠습니까?\n(기존 세이브 데이터는 삭제됩니다)";
        }
    }

    private void QuitNoticeText()
    {
        if (noticeText != null)
        {
            noticeText.text = "게임을 종료하시겠습니까?";
        }
    }

    private void MainMenuNoticeText()
    {
        Debug.Log("메인 메뉴로 돌아가기 안내 텍스트 설정");
        if (noticeText != null)
        {
            noticeText.text = "메인 메뉴로 돌아가시겠습니까?\n(마지막 저장 지점 이후의 데이터는 삭제됩니다.)";
        }
    }
}
