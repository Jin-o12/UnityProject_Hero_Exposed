/// <summary>
/// 게임 내 모든 데이터를 저장 및 관리하는 스크립트 입니다
/// 게임의 정적 데이터, 저장 데이터, 세션 데이터들을 관리하는 스크립트들을 총괄합니다
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DataManager : MonoBehaviour
{
    #region Singleton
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
            }
            return _sessionData;
        }
        private set
        {
            _sessionData = value;
        }
    }

    // 저장 데이터
    private SaveData _saveData;
    public SaveData saveData
    {
        get
        {
            if (_saveData == null)
            {
                _saveData = new SaveData();
            }
            return _saveData;
        }
        private set { _saveData = value; }
    }

    // 정적 데이터
    private StaticData _staticData;
    public StaticData staticData
    {
        get
        {
            if (_staticData == null)
            {
                _staticData = new StaticData();
            }
            return _staticData;
        }
        private set
        {
            _staticData = value;
        }
    }
    #endregion

    // 저장 파일 이름과 경로 설정
    [Header("저장 파일 이름과 경로 설정")]
    [SerializeField] private string saveFileName;
    [SerializeField] private string saveFilePath;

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

        sessionData = new SessionData();
        saveData = new SaveData();
        staticData = new StaticData();

        staticData.LoadItemData();
        staticData.LoadMemoData();
        staticData.LoadMenualData();

        // OS별 저장 경로에 저장 파일 경로 설정
        saveFilePath = Path.Combine(Application.persistentDataPath, saveFileName);
    }

    private void OnEnable()
    {
        // 데이터 전달 이벤트
        DataConector.GetSessionDataRequested += GetSessionData;
        DataConector.GetStaticDataRequested += GetStaticData;
        DataConector.GetSaveDataRequested += GetSaveData;
    }

    private void OnDisable()
    {
        DataConector.GetSessionDataRequested -= GetSessionData;
        DataConector.GetStaticDataRequested -= GetStaticData;
        DataConector.GetSaveDataRequested -= GetSaveData;
    }

    private SessionData GetSessionData() { return sessionData; }
    private StaticData GetStaticData() { return staticData; }
    private SaveData GetSaveData() { return saveData; }

    public void ClearSessionData()
    {
        sessionData = new SessionData();
        //Debug.Log("세션 데이터가 초기화되었습니다.");
    }

    /* 게임 데이터 저장 */
    public void SaveGame()
    {
        string jsonData = JsonUtility.ToJson(saveData);
        File.WriteAllText(saveFilePath, jsonData);
        Debug.Log($"게임이 저장되었습니다. 저장 경로: {saveFilePath}");
    }

    /* 게임 데이터 로드 */
    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            // 저장 파일이 존재하면 json 데이터를 로드
            string jsonData = File.ReadAllText(saveFilePath);
            // json 데이터를 세션 데이터로 변환하여 저장
            saveData = JsonUtility.FromJson<SaveData>(jsonData);
            Debug.Log($"게임이 로드되었습니다. 저장 경로: {saveFilePath}");
        }
        else
        {
            Debug.LogWarning($"저장 파일이 존재하지 않습니다. 저장 경로: {saveFilePath}");
        }
    }


}
