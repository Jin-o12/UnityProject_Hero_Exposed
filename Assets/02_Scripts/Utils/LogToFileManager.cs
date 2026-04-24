using System;
using System.IO;
using UnityEngine;

public class LogToFileManager : MonoBehaviour
{
    // --- 싱글톤 패턴을 위한 정적 변수 ---
    private static LogToFileManager instance;
    private string logFilePath;

    private void Awake()
    {
        // 1. 중복 생성 방지 및 씬 전환 시 파괴 방지 처리
        if (instance == null)
        {
            instance = this;
            // 이 오브젝트를 'DontDestroyOnLoad' 상태로 설정하여 씬이 바뀌어도 유지되게 함
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            // 이미 인스턴스가 존재한다면(씬 재진입 등), 새로 생긴 오브젝트는 파괴함
            Destroy(gameObject);
            return;
        }

        // 2. 로그 파일 경로 설정 (게임 시작 시 단 한 번만 실행됨)
        string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        logFilePath = Path.Combine(Application.persistentDataPath, $"GameLog_{timeStamp}.txt");

        // 유니티 로그 이벤트 구독
        Application.logMessageReceivedThreaded += HandleLog;

        //Debug.Log($"[System] 전역 로그 시스템 시작. 저장 위치: {logFilePath}");
    }

    private void OnDestroy()
    {
        // 현재 인스턴스가 파괴될 때(게임 종료 시)만 이벤트를 해제함
        if (instance == this)
        {
            Application.logMessageReceivedThreaded -= HandleLog;
        }
    }

    private void HandleLog(string logString, string stackTrace, LogType type)
    {
        // 로그 기록 로직
        string logEntry = $"[{DateTime.Now:HH:mm:ss}] [{type}] {logString}\n";

        if (type == LogType.Error || type == LogType.Exception)
        {
            logEntry += $"{stackTrace}\n";
        }

        // 텍스트 파일에 추가
        File.AppendAllText(logFilePath, logEntry);
    }
}