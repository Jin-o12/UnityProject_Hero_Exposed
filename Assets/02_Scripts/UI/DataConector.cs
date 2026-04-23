using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataConector : MonoBehaviour
{
    public static event Func<SessionData> GetSessionDataRequested;  // 세션 데이터 요청
    public static event Func<StaticData> GetStaticDataRequested;    // 고정 데이터 요청
    public static event Func<SaveData> GetSaveDataRequested;        // 세이브 데이터 요청
    public static event Func<bool> HasSaveDataRequested;            // 세이브 데이터 존재 여부 요청
    public static event Func<GameState> OnGameStateRequested;       // 현재 게임 상태 정보 요청

    public static event Action OnResetGameRequested;                // 게임 초기화 이벤트    
    public static event Action OnStartGameRequested;                // 게임 시작 이벤트
    public static event Action OnLoadGameRequested;                 // 이어하기 이벤트
    public static event Action OnLoadEndRequested;                  // 엔딩 씬 로드 이벤트
    public static event Action OnQuitRequested;                     // 게임 종료 이벤트
    public static event Action OnReturnToMainMenuRequested;         // 메인 메뉴로 돌아가기 이벤트
    public static event Action OnRemoveSavedataRequested;           // 세이브 데이터 삭제 이벤트

    public static void RequestResetGame() => OnResetGameRequested?.Invoke();
    public static void RequestStartGame() => OnStartGameRequested?.Invoke();
    public static void RequestLoadGame() => OnLoadGameRequested?.Invoke();
    public static void RequestLoadEnd() => OnLoadEndRequested?.Invoke();
    public static void RequestQuit() => OnQuitRequested?.Invoke();
    public static void RequestReturnToMainMenu() => OnReturnToMainMenuRequested?.Invoke();
    public static void RequestRemoveSavedata() => OnRemoveSavedataRequested?.Invoke();


    /* 세션 데이터 가져오기 */
    public SessionData GetSessionData()
    {
        if (GetSessionDataRequested != null)
            return GetSessionDataRequested.Invoke();
        else
            return null;
    }

    /* 세이브 데이터 가져오기 */
    public SaveData GetSaveData()
    {
        if (GetSaveDataRequested != null)
            return GetSaveDataRequested.Invoke();
        else
            return null;    
    }

    /* 고정 데이터 가져오기 */
    public StaticData GetStaticData()
    {
        if (GetStaticDataRequested != null)
            return GetStaticDataRequested.Invoke();
        else
            return null;
    }

    /* 세이브 데이터 존재 여부 확인 */
    public bool IsSaveDataExisting()
    {
        if (HasSaveDataRequested != null)
            return HasSaveDataRequested.Invoke();
        else
            return false;
    }

    public GameState GetGameState()
    {
        if (OnGameStateRequested != null)
            return OnGameStateRequested.Invoke();
        else
            return GameState.Intro; // 기본값으로 Intro 상태 반환
    }
}
