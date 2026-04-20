/// <summary>
/// 한 세션에 필요한 모든 데이터를 담는 클래스입니다.
/// 세션 데이터 내 모든 데이터는 게임이 실행되는 동안만 유지되며, 한 세션을 기준으로 소멸됩니다.
/// 세션 데이터는 소멸되기 전 저장 데이터로 저장되며 게임을 다시 불러올 때 세션 데이터로 불러와집니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SessionData
{
    [Header("NPC SO List")]
    // 현재 게임에 존재하는 npc 목록
    [SerializeField] public List<CharacterData> npcList = new List<CharacterData>();
    [SerializeField] public int maxNpcNum;                 // 스테이지 당 게임 내 등장하는 인물 수

    [Header("현재 NPC에 대한 정보")]
    [SerializeField] public int nowNpcIdx;                  // 현재 NPC 순번
    [SerializeField] public CharacterData nowNpcInfo;       // 현재 NPC에 대한 정보
    [SerializeField] public List<Message> chatHistory;      // NPC와의 대화 기록: 게임 내에서 보여지는 대화 기록

    /// <summary>
    /// > DataSync 어트리뷰트 설명
    /// accumulateOnSave: true -> 저장 시 누적
    /// accumulateOnSave: false -> 저장 시 초기화
    /// loadToSession: true -> 로드 시 세션 데이터로 불러옴
    /// loadToSession: false -> 로드 시 세션 데이터에 반영하지 않음
    /// </summary>
    [Header("게임 진행에 필요한 정보: 한 세션에서만 사용 되는 데이터")]
    [SerializeField] [DataSync("DayState", accumulateOnSave: false, loadToSession: true)] public int DayState;                  // 현재 스테이지
    [SerializeField] [DataSync("TotalHeroCaught", accumulateOnSave: true, loadToSession: false)] public int heroCaught;         // 영웅 검거 수
    [SerializeField] [DataSync("TotalWrongDecision", accumulateOnSave: true, loadToSession: false)] public int wrongDecision;   // 오판 수
    [SerializeField] [DataSync("TotalPassInspector", accumulateOnSave: true, loadToSession: false)] public int passInspector;   // 감사관을 보내 준(오판한) 수

    [Header("플레이어 데이터: 게임 전체에 걸쳐 유지되는 데이터")]
    [SerializeField] public ItemData[] playerItems;             // 플레이어가 보유한 아이템 리스트
    [SerializeField] public readonly int maxInventorySize;      // 인벤토리 최대 크기
    [SerializeField] [DataSync("TotalMoney", accumulateOnSave: true, loadToSession: true)] public int playerMoney;              // 보유 자금
    [SerializeField] [DataSync("trustPoint", accumulateOnSave: true, loadToSession: true)] public int trustPoint;               // 현재 신뢰 포인트
    [SerializeField] [DataSync("TotalBribe", accumulateOnSave: true, loadToSession: false)] public int slushFund;                // 현재 비자금
    
    public SessionData()
    {
        DayState = 1;

        npcList = new List<CharacterData>();            // 현재 게임에 존재하는 npc 목록 초기화
        maxNpcNum = 5;                                  // 스테이지 당 게임 내 등장하는 인물 수

        nowNpcIdx = 0;                                  // 현재 NPC 인덱스
        nowNpcInfo = null;                              // 현재 NPC 정보
        chatHistory = new List<Message>();              // NPC와의 대화 기록

        playerMoney = 0;                                // 세션 자금
        trustPoint = 0;                                 // 세션 신뢰 포인트
        slushFund = 0;                                  // 세션 비자금
        heroCaught = 0;                                 // 세션 영웅 검거 수
        passInspector = 0;                              // 세션 감사관을 보내 준 수
        wrongDecision = 0;                              // 세션 오판 수

        maxInventorySize = 3;                           // 인벤토리 최대 크기 설정
        playerItems = new ItemData[maxInventorySize];   // 플레이어가 보유한 아이템 리스트 초기화
    
        for(int i=0; i<playerItems.Length; i++)
        {
            playerItems[i] = null; // 아이템 슬롯 초기화
        }
    }

    /* 인벤토리의 가득 참 여부 확인 */
    public bool IsInventoryFull()
    {
        for(int i=0; i<playerItems.Length; i++)
        {
            if(playerItems[i] == null)
                return false; 
        }
        Debug.Log("인벤토리가 가득 찼습니다.");
        return true; 
    }
}

public class Message
{
    public string Role;     // 게임 상에서 보여질 역할
    public string Content;  // 메시지 내용
}
