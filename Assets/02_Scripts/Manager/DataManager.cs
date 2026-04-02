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
                //Debug.Log("DataManager: SessionData가 생성되었습니다.");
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
                //Debug.Log("DataManager: SaveData가 생성되었습니다.");
            }
            return _saveData;
        }
        private set { _saveData = value; }
    }

    // 정적 데이터
    private StaticData _staticData;
    public StaticData StaticData
    {
        get
        {
            if (_staticData == null)
            {
                _staticData = new StaticData();
                //Debug.Log("DataManager: StaticData가 생성되었습니다.");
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

        // OS별 저장 경로에 저장 파일 경로 설정
        saveFilePath = Path.Combine(Application.persistentDataPath, saveFileName);
        LoadItemData();
        LoadMemoData();
        LoadMenualData();
    }

    public void InitializeSessionData()
    {
        sessionData = new SessionData();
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

    /* 아이템 데이터 로드 */
    private void LoadItemData()
    {
        StaticData.itemDataList.Clear();

        var itemData = Resources.LoadAll<ItemData>("Data/Item");

        if(itemData != null)
        {
            foreach (var item in itemData)
            {
                StaticData.itemDataList.Add(item);
                //Debug.Log($"아이템 데이터 {item.name}이(가) 로드되었습니다.");
            }
        }
        else
        {
            //Debug.LogError("아이템 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }

    /* 아이템 이름으로 검색 */
    public ItemData GetItemDataByName(string itemName)
    {
        return StaticData.itemDataList.Find(item => item.name == itemName);
    }

    /* 메모 데이터 로드 */
    private void LoadMemoData()
    {
        // 기존 데이터 초기화
        StaticData.memoDataList.Clear();
        // Resources 폴더에서 메모 데이터 로드
        var memoData = Resources.LoadAll<MemoData>("Data/Memo");

        if(memoData != null)
        {
            foreach (var memo in memoData)
            {
                StaticData.memoDataList.Add(memo);
                //Debug.Log($"메모 데이터 {memo.name}이(가) 로드되었습니다.");
            }
        }
        else
        {
            //Debug.LogError("메모 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }

    /* 메뉴얼 데이터 로드 */
    private void LoadMenualData()
    {
        // 기존 데이터 초기화
        StaticData.menualData = null;
        // Resources 폴더에서 메뉴얼 데이터 로드
        var menualData = Resources.Load<MenualData>("Data/Menual/00_Menual");

        if(menualData != null)
        {
            StaticData.menualData = menualData;
            //Debug.Log($"메뉴얼 데이터 {menualData.menualContent.Length}개가 로드되었습니다.");
        }
        else
        {
            //Debug.LogError("메뉴얼 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }
}
