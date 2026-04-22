/// <summary>
/// UI 팝업의 정보를 저장
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* UI 팝업의 정보를 저장 */
[System.Serializable]
public class UIPopupData
{
    public UIType uiType;
    public GameObject uiObject;
}

/* UI 타입을 지정하고 분류 */
public enum UIType
{
    Permit,         // 출입 허가증
    Manual,         // 종족별 메뉴얼
    Settings,       // 환경 설정
    Shop,           // 상점
    Credit,         // 크레딧
    NoticeNewGame,  // 새 게임 확인
    NoticeQuit,     // 게임 종료 확인
    NoticeMainMenu, // 메인 메뉴로 돌아가기 확인
    Pause,          // 일시 정지
    Tutorial,        // 튜토리얼
    Block            // 화면 전체의 상호작용을 차단하는 블록 팝업
}

/* 현재 게임 상태를 지정 */
public enum GameState
{
    Intro,          // 도입부 대사
    Playing,        // 게임 진행 중
    GameOver,       // 게임 오버
    Outro,          // 게임 종료 대사
    Finishing       // 대화 종료, 결과 출력 중
}