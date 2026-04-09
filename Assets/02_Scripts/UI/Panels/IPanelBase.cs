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
}
