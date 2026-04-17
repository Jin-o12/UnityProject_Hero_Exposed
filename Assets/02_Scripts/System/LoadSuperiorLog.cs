using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadSuperiorLog : MonoBehaviour
{
    public static LoadSuperiorLog _instance;
    public static LoadSuperiorLog instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LoadSuperiorLog>();
            }
            return _instance;
        }
    }

    public List<SuperiorLogData> superiorLogs;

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
        LoadData();
    }

    private List<SuperiorLogData> LoadData()
    {
        TextAsset jsonData = Resources.Load<TextAsset>("Data/Json/SuperiorScript");
        if (jsonData != null)
        {
            SuperiorLogList logList = JsonUtility.FromJson<SuperiorLogList>(jsonData.text);
            
            superiorLogs = new List<SuperiorLogData>();
            foreach (var log in logList.Scripts)
            {
                superiorLogs.Add(new SuperiorLogData(log.Day, log.Log, log.Dialogue));
            }
            return superiorLogs;
        }
        else
        {
            Debug.LogError("상관 로그 데이터를 불러오지 못했습니다.");
            return null;
        }
        Debug.Log($"상관 로그 데이터 {superiorLogs.Count}개가 로드되었습니다.");
    }

    /* 특정 날짜(Day)와 로그(Log)에 해당하는 상관 로그를 반환 */
    public SuperiorLogData GetSuperiorLog(int day, int log)
    {
        foreach (var superiorLog in superiorLogs)
        {
            if (superiorLog.Day == day && superiorLog.Log == log)
            {
                return superiorLog;
            }
        }
        return null;
    }
}
