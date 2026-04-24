/// <summary>
/// 게임의 저장 데이터를 담는 클래스
/// 게임이 실행 되는 동안 세이브 데이터를 직접적으로 저장하고 게임이 종료되거나 특정 조건에서 세이브 데이터를 파일로 저장함
/// </summary>
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public int DayState;                // 현재 일자

    // 누적 데이터
    public int TotalMoney;              // 자금
    public int trustPoint;              // 신뢰 포인트
    public int TotalBribe;              // 비자금
    public int TotalCorrectCounts;      // 정답 횟수
    public int TotalWrongDecision;      // 오판 수

    // 플레이어 보유 아이템 이름 리스트
    public List<string> playerItemNames;

    // 플레이어의 환경 설정 데이터
    public PlayerSettings playerSettings;

    // 세이브 기능이 없기 때문에 실행시 초기화 하는 것으로 임시 설정
    public SaveData()
    {
        DayState = 1;
        TotalMoney = 0;
        trustPoint = 0;
        TotalBribe = 0;
        TotalCorrectCounts = 0;
        TotalWrongDecision = 0;

        playerItemNames = new List<string>();
    }
}

public class PlayerSettings
{
    public float musicVolume;          // 음악 볼륨
    public float sfxVolume;            // 효과음 볼륨
    public bool isFullScreen;          // 전체 화면 여부
    //public int resolutionIndex;        // 해상도 인덱스

    public PlayerSettings()
    {
        musicVolume = 1.0f;            // 기본 음악 볼륨
        sfxVolume = 1.0f;              // 기본 효과음 볼륨
        isFullScreen = true;           // 기본 전체 화면 설정
        //resolutionIndex = 0;           // 기본 해상도 인덱스 (예: 1920x1080)
    }
}