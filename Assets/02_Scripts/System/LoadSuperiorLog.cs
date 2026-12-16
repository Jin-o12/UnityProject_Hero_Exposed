using System.Collections.Generic;
using UnityEngine;

public class LoadSuperiorLog : MonoBehaviour
{
    public const string EnglishLocaleCode = "en-US";
    private const string ResourcePath = "Data/Json/SuperiorScript";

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
    private List<SuperiorLogData> englishSuperiorLogs;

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
        superiorLogs = LoadData(ResourcePath);
        englishSuperiorLogs = LoadData($"{ResourcePath}_{EnglishLocaleCode}");
    }

    private static List<SuperiorLogData> LoadData(string resourcePath)
    {
        var logs = new List<SuperiorLogData>();
        TextAsset jsonData = Resources.Load<TextAsset>(resourcePath);
        if (jsonData == null)
        {
            Debug.LogWarning($"상관 로그 데이터를 불러오지 못했습니다: {resourcePath}");
            return logs;
        }

        var logList = JsonUtility.FromJson<SuperiorLogList>(jsonData.text);
        if (logList?.Scripts != null)
        {
            foreach (var log in logList.Scripts)
            {
                logs.Add(new SuperiorLogData(log.Day, log.Log, log.Dialogue));
            }
        }

        return logs;
    }

    /* 특정 날짜(Day)와 로그(Log)에 해당하는 상관 로그를 반환 */
    public SuperiorLogData GetSuperiorLog(int day, int log, string localeCode = "ko")
    {
        var logs = localeCode == EnglishLocaleCode ? englishSuperiorLogs : superiorLogs;
        return logs.Find(entry => entry.Day == day && entry.Log == log);
    }
}
