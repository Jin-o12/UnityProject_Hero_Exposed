/// <summary>
/// 팝업의 공통 기능을 관리하는 부모 스크립트입니다.
/// </summary>
using System;

public interface IPopupBase
{
    /// Event ///
    public static event Action OnClosePopupRequested;               // 팝업 종료

    /* 팝업 닫기 */
    public void ClosePopup()
    {
        OnClosePopupRequested?.Invoke();
    }
}