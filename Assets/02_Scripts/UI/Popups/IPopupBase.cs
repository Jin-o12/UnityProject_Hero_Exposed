/// <summary>
/// 팝업의 공통 기능을 관리하는 부모 스크립트입니다.
/// </summary>
using System;

public interface IPopupBase
{
    /// Event ///
    public static event Action OnClosePopupRequested;               // 팝업 종료
    public static event Action OnResetGameRequested;                // 게임 데이터 초기화 요청
    public static Action<UIType> OnPopupRequested;

    public static void RequestResetGame() => OnResetGameRequested?.Invoke();

    /* 팝업 닫기 */
    public void ClosePopup()
    {
        OnClosePopupRequested?.Invoke();
    }

    /* 환경 설정 창 열기 */
    public void OnSettingButton()
    {
        OnPopupRequested?.Invoke(UIType.Settings);
    }
}