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

    // 세션 데이터
    private SessionData _sessionData;
    public SessionData sessionData 
    { 
        get
        {
            if (_sessionData == null)
            {
                _sessionData = new SessionData();
                Debug.Log("DataManager: SessionData가 생성되었습니다.");
            }
            return _sessionData;
        }
        private set
        {
            _sessionData = value;
        }
    }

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

    /* 세션 데이터 초기화 */
    public void InitializeSessionData() 
    {
        sessionData.nowNpcIdx = 0;                              // 현재 NPC 인덱스
        sessionData.nowNpcInfo = null;                          // 현재 NPC 정보
        sessionData.chatHistory = new List<Message>();          // NPC와의 대화 기록
    }
}
