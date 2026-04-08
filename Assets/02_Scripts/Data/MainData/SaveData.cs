/// <summary>
/// 게임의 저장 데이터를 담는 클래스
/// 이후 세이브 데이터 기능을 추가 할 경우 추가적인 구현 작업을 할 예정
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int DayState;                // 현재 일자

    // 누적 데이터
    public int TotalMoney;              // 자금
    public int trustPoint;              // 신뢰 포인트
    public int TotalBribe;              // 비자금
    public int TotalHeroCaught;         // 영웅 검거 수
    public int TotalWrongDecision;      // 오판 수
    public int GameClearCount;          // 게임 클리어 수

    // [추가] 플레이어 보유 데이터 (이름 형식으로 저장)
    public List<string> playerItemNames; // 보유 아이템 이름 리스트

    // 세이브 기능이 없기 때문에 실행시 초기화 하는 것으로 임시 설정
    public SaveData()
    {
        DayState = 1;
        TotalMoney = 0;
        trustPoint = 0;
        TotalBribe = 0;
        TotalHeroCaught = 0;
        TotalWrongDecision = 0;
        GameClearCount = 0;

        playerItemNames = new List<string>();
    }
}
