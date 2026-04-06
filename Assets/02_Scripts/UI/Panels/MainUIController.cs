/// <summary>
/// 메인 화면의 UI를 관리하는 스크립트 입니다.
/// 메인 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainUIController : DataConector, IPanelBase
{
    public static event Action OnStartGameRequested;
    public static event Action<UIType> OnSettingRequested;
    public static event Action<UIType> OnCreditRequested;
    public static event Action OnQuitRequested;

    /* 게임 시작 버튼 */
    public void OnStartButton()
    {
        OnStartGameRequested?.Invoke();
    }

    /* 환경 설정 팝업 버튼 */
    public void OnSettingButton()
    {
        OnSettingRequested?.Invoke(UIType.Settings);
    }

    /* 크레딧 팝업 버튼 */
    public void OnCreditButton()
    {
        OnCreditRequested?.Invoke(UIType.Credit);
    }

    /* 게임 종료 버튼 */
    public void OnQuitButton()
    {
        OnQuitRequested?.Invoke();
    }
}