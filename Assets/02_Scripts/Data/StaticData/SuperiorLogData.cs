using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperiorLogData
{
    public int Day;                        // 날짜
    public int Log;                        // 로그 번호
    public List<string> Dialogue;          // 일 시작 대사 리스트

    /* 생성자 */
    public SuperiorLogData(int day, int log, List<string> dialogue)
    {
        Day = day;
        Log = log;
        Dialogue = dialogue;
    }
}

[System.Serializable]
public class SuperiorLog
{
    public int Day;
    public int Log;
    public List<string> Dialogue;
}

[System.Serializable]
public class SuperiorLogList
{
    public List<SuperiorLog> Scripts;
}

