using System;

public interface IPanelBase
{
    public static Action<UIType> OnPopupRequested;

    /* 출입 증명서 창 열기 */
    public void OnPermitButton()
    {
        OnPopupRequested?.Invoke(UIType.Permit);
    }

    /* 메뉴얼 창 열기 */
    public void OnManualButton()
    {
        OnPopupRequested?.Invoke(UIType.Manual);
    }

    /* 환경 설정 창 열기 */
    public void OnSettingButton()
    {
        OnPopupRequested?.Invoke(UIType.Settings);
    }

    /* 아이템 상점 창 열기 */
    public void OnShopButton()
    {
        OnPopupRequested?.Invoke(UIType.Shop);
    }

    /* 크레딧 창 열기 */
    public void OnCreditButton()
    {
        OnPopupRequested?.Invoke(UIType.Credit);
    }

    /* 게임 종료 확인 창 열기 */
    public void OnQuitButton()
    {
        OnPopupRequested?.Invoke(UIType.NoticeQuit);
    }

    /* 새 게임 시작 확인 창 열기 */
    public void OnNoticeNewGameButton()
    {
        OnPopupRequested?.Invoke(UIType.NoticeNewGame);
    }

    /* 일시 정지 창 열기 */
    public void OnPauseButton()
    {
        OnPopupRequested?.Invoke(UIType.Pause);
    }

    /* 튜토리얼 창 열기 */
    public void OnTutorialButton()
    {
        OnPopupRequested?.Invoke(UIType.Tutorial);
    }
}
