using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataConector : MonoBehaviour
{
    public static event Func<SessionData> GetSessionDataRequested;  // 세션 데이터 요청
    public static event Func<StaticData> GetStaticDataRequested;    // 고정 데이터 요청
    public static event Func<SaveData> GetSaveDataRequested;        // 세이브 데이터 요청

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
}
