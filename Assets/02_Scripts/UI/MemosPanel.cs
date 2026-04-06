using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MemosPanel : MonoBehaviour
{   
    [Header("UI 요소")]
    [SerializeField] private GameObject memoPanel; // 메모 패널
    [SerializeField] private GameObject[] memoObjects; // 메모 패널의 콘텐츠 영역

    void Awake()
    {
        // 메모 패널의 콘텐츠 영역을 찾아 배열에 저장
        memoObjects = new GameObject[memoPanel.transform.childCount];
        for (int i = 0; i < memoPanel.transform.childCount; i++)
        {
            memoObjects[i] = memoPanel.transform.GetChild(i).gameObject;
        }
    }

    void Start()
    {
        InitMemoPanel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /* 씬이 로드될 때마다 메모 패널 초기화 */
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitMemoPanel();
    }

    private void InitMemoPanel()
    {
        // 메모 패널 초기화 (필요한 경우)
        if(memoObjects != null)
        {
            foreach(var memo in memoObjects)
            {
                memo.SetActive(false);
            }
        }
        SetMemoContent();
    }

    /* 일자에 따라 메모지 내용을 가져옴 */
    private void SetMemoContent()
    {
        // 일차에 따라 메모지 내용 가져옴
        List<MemoData> memoDataList = DataManager.instance.staticData.memoDataList;
        // 오늘 일자
        int todayDate = DataManager.instance.sessionData.DayState;

        Debug.Log($"메모 데이터 {memoDataList.Count}개, 오늘 일자: {todayDate}");
        // 가져온 메모지 내용을 메모 패널의 콘텐츠 영역에 띄움
        for (int i = 0; i < memoDataList.Count; i++)
        {
            
            // 메모 데이터가 null이 아니면서 해당 일차에 도달했을 때
            if(memoDataList[i] != null && todayDate == memoDataList[i].dayObtained) 
            {
                // 메모 내용을 UI에 설정
                GameObject memoInstance = Instantiate(memoDataList[i].memoPrefab, memoObjects[i].transform); // 메모 프리팹을 콘텐츠 영역에 인스턴스화
                memoInstance.GetComponentInChildren<TMP_Text>().text = memoDataList[i].memoContent; // 텍스트 설정
                memoObjects[i].SetActive(true);
            }
        }

        // 띄울 메모 패널 활성화
    }
}
