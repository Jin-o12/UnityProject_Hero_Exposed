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
    #region Singleton & Objects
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

        // 모든 데이터 객체 초기화
        sessionData = new SessionData();
        saveData = new SaveData();
        staticData = new StaticData();

        // 정적 데이터 초기화
        staticData.LoadItemData();
        staticData.LoadMemoData();
        staticData.LoadMenualData();

        // OS별 저장 경로에 저장 파일 경로 설정
        saveFilePath = Path.Combine(Application.persistentDataPath, saveFileName);
    }

    #region Data Events
    private void OnEnable()
    {
        // 데이터 전달 이벤트
        DataConector.GetSessionDataRequested += GetSessionData; // 세션 데이터 요청 이벤트
        DataConector.GetStaticDataRequested += GetStaticData;   // 고정 데이터 요청 이벤트
        DataConector.GetSaveDataRequested += GetSaveData;       // 세이브 데이터 요청 이벤트
        DataConector.HasSaveDataRequested += HasSaveData;       // 세이브 데이터 존재 여부 요청 이벤트
        DataConector.OnResetGameRequested += StartNewGame;     // 게임 데이터 초기화 이벤트
        DataConector.OnRemoveSavedataRequested += ClearSaveFile; // 세이브 데이터 삭제 이벤트
        IPopupBase.OnResetGameRequested += StartNewGame;        // 팝업을 통한 게임 리셋 요청
    }

    private void OnDisable()
    {
        DataConector.GetSessionDataRequested -= GetSessionData;
        DataConector.GetStaticDataRequested -= GetStaticData;
        DataConector.GetSaveDataRequested -= GetSaveData;
        DataConector.HasSaveDataRequested -= HasSaveData;
        DataConector.OnResetGameRequested -= StartNewGame;
        IPopupBase.OnResetGameRequested -= StartNewGame;
    }
    
    private SessionData GetSessionData() { return sessionData; }
    private StaticData GetStaticData() { return staticData; }
    private SaveData GetSaveData() { return saveData; }
    #endregion

    /* 세이브 데이터 초기화*/
    private void ClearSaveData()
    {   
        // 생성과 함께 초기화 됨 (생성자)
        saveData = new SaveData();
    }

    /* 세션 데이터 초기화 */
    public void ClearSessionData()
    {
        // 생성과 함께 초기화 됨 (생성자)
        sessionData = new SessionData();
    }

    /* 세이브 파일 존재 여부 확인 */
    public bool HasSaveData()
    {
        return File.Exists(saveFilePath);
    }

    /* 저장 파일 삭제 */
    public void ClearSaveFile()
    {
        if (HasSaveData())
        {
            File.Delete(saveFilePath);
            //Debug.Log($"저장 파일이 삭제되었습니다. 저장 경로: {saveFilePath}");
        }
        else
        {
            //Debug.LogWarning($"삭제할 저장 파일이 존재하지 않습니다. 저장 경로: {saveFilePath}");
        }
    }

    /* 새로운 게임 시작: 저장 파일과 세이브 데이터 객체를 초기화 하고 새로운 세이브 데이터 생성 */
    public void StartNewGame()
    {
        ClearSaveFile();            // 저장 파일 삭제
        ClearSaveData();            // 메모리 상의 저장 데이터 초기화
        ClearSessionData();         // 메모리 상의 세션 데이터 초기화

        SaveData();                 // 초기화된 세이브 데이터를 파일로 저장
        //Debug.Log("새로운 게임이 시작되었습니다. 저장 데이터와 세션 데이터가 초기화되었습니다.");
    }

    /* 게임 데이터 저장: 현재 세션 데이터를 세움 데이터에 반영 후 파일로 저장 */
    public void SaveData()
    {
        // 저장 전에 최신 세션 데이터를 반영
        SyncSaveWithSession();

        string jsonData = JsonUtility.ToJson(saveData);
        File.WriteAllText(saveFilePath, jsonData);
    }

    /* 게임 데이터 로드: 파일에서 데이터를 읽어와 세션 데이터에 즉시 반영 */
    public bool LoadData()
    {
        if (HasSaveData())
        {
            // 저장 파일이 존재하면 json 데이터를 로드
            string jsonData = File.ReadAllText(saveFilePath);
            // json 데이터를 데이터 객체로 변환하여 저장
            saveData = JsonUtility.FromJson<SaveData>(jsonData);
            
            // 로드 직후 세션 데이터에 반영
            SyncSessionWithSave();
            return true;
        }
        else
        {
            Debug.LogWarning($"저장 파일이 존재하지 않습니다. 저장 경로: {saveFilePath}");
            return false;
        }
    }

    /* 저장 데이터를 세션 데이터로 동기화 */
    private void SyncSessionWithSave()
    {
        // 어트리뷰트 기반 매핑 자동화
        AutoSyncData(saveData, sessionData, false);

        // 아이템 이름을 통해 ScriptableObject 다시 매핑
        for (int i = 0; i < saveData.playerItemNames.Count; i++)
        {
            if (i < sessionData.maxInventorySize)
            {
                ItemData item = staticData.GetItemDataByName(saveData.playerItemNames[i]);
                sessionData.playerItems[i] = item;
            }
        }
        //Debug.Log("Save -> Session 데이터 동기화 완료");
    }

    /* 세션 데이터를 저장 데이터로 동기화 */
    private void SyncSaveWithSession()
    {
        // 어트리뷰트 기반 매핑 자동화
        AutoSyncData(sessionData, saveData, true);

        // 아이템 이름을 리스트로 변환하여 저장
        saveData.playerItemNames.Clear();
        foreach (var item in sessionData.playerItems)
        {
            if (item != null)
                saveData.playerItemNames.Add(item.name);
        }
        //Debug.Log("Session -> Save 데이터 동기화 완료");
    }

    /* DataSyncAttribute가 부여된 필드들을 자동으로 동기화하는 헬퍼 함수 */
    private void AutoSyncData<T1, T2>(T1 source, T2 target, bool isSaving)
    {
        var sessionType = isSaving ? typeof(T1) : typeof(T2);
        var saveType = isSaving ? typeof(T2) : typeof(T1);

        foreach (var sessionField in sessionType.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
        {
            var attribute = (DataSyncAttribute)System.Attribute.GetCustomAttribute(sessionField, typeof(DataSyncAttribute));
            if (attribute != null)
            {
                var saveField = saveType.GetField(attribute.TargetFieldName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (saveField != null)
                {
                    if (isSaving) // Session -> Save
                    {
                        var sessionValue = sessionField.GetValue(source);
                        if (attribute.AccumulateOnSave && saveField.FieldType == typeof(int) && sessionField.FieldType == typeof(int))
                        {
                            // 저장 시 누적이 필요한 정수형 필드인 경우, 기존 저장 데이터의 값에 세션 데이터의 값을 더해서 저장
                            // 예시: 일차는 세션에서 1씩 증가하지만, 저장할 때는 기존 저장 데이터의 일차에 세션 데이터의 일차를 더해서 저장
                            // 단, 누적이 필요한 필드라도 LoadToSession이 true인 경우에는 세션 데이터의 값으로 저장 데이터가 덮어써지도록 처리
                            if (attribute.LoadToSession)
                            {
                                saveField.SetValue(target, (int)sessionValue);
                            }
                            else
                            {
                                int saveValue = (int)saveField.GetValue(target);
                                saveField.SetValue(target, saveValue + (int)sessionValue);
                            }
                        }
                        else
                        {
                            saveField.SetValue(target, sessionValue);
                        }
                    }
                    else // Save -> Session
                    {
                        if (attribute.LoadToSession)
                            sessionField.SetValue(target, saveField.GetValue(source));
                    }
                }
            }
        }
    }
}
