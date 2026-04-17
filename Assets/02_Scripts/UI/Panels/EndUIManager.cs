/// <summary>
/// 게임 종료 화면의 UI를 관리하는 스크립트입니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndUIManager : DataConector, IPanelBase
{
    /// Event ///
    public static event Action OnMainMenuRequested;
    public static event Action OnQuitRequested;

    /* 게임 시작 버튼 */
    public void OnReStartButton()
    {
        RequestResetGame();     // 게임 초기화 이벤트 먼저 호출
        RequestStartGame();     // 새로운 게임 시작 이벤트 호출
    }

    /* 게임 시작 버튼 */
    public void OnMainMenuButton()
    {
        OnMainMenuRequested?.Invoke();
    }

    /* 게임 종료 버튼 */
    public void OnQuitButton()
    {
        OnQuitRequested?.Invoke();
    }
}
