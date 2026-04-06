using System;

public interface IPanelBase
{
    public static Action<UIType> permitButton;
    public static Action<UIType> manualButton;
    public static Action<UIType> settingButton;

    /* 출입 증명서 창 열기 */
    public void OnPermitButton()
    {
        permitButton?.Invoke(UIType.Permit);
    }

    /* 메뉴얼 창 열기 */
    public void OnManualButton()
    {
        manualButton?.Invoke(UIType.Manual);
    }

    /* 환경 설정 창 열기 */
    public void OnSettingButton()
    {
        settingButton?.Invoke(UIType.Settings);
    }
}
