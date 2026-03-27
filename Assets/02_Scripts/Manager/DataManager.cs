/// <summary>
/// 게임 내 모든 데이터를 저장 및 관리하는 스크립트 입니다
/// 게임의 정적 데이터, 저장 데이터, 세션 데이터들을 관리하는 스크립트들을 총괄합니다
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    /* 인스턴스화 */
    private static DataManager _instance;
    public static DataManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DataManager>();
            }
            return _instance;
        }
    }

    private SessionData sessionData;     // 세션 데이터

    void Awake()
    {
        // 인스턴스 생성
        if(_instance==null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void InitializeSessionData()
    {
        sessionData = new SessionData();

        // 에러 수정
        // sessionData.nowNpcIdx = 0;                              // 현재 NPC 인덱스
        // sessionData.nowNpcData = null;                          // 현재 npc 정보
        // sessionData.npcChatHistory = new List<string>();        // NPC와의 대화 기록
    }
}
