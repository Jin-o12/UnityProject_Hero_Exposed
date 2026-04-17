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
        // 메모 패널의 내용물(이전 일차 메모들) 전부 초기화
        if (memoObjects != null)
        {
            foreach (var memo in memoObjects)
            {
                // 생성되었던 메모 프리팹 파괴
                foreach (Transform child in memo.transform)
                {
                    Destroy(child.gameObject);
                }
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
        int todayDate = GetSaveData().DayState;

        // UI 빈 공간(memoObjects) 슬롯의 인덱스를 관리할 변수
        int slotIndex = 0;

        // 가져온 메모지 내용을 메모 패널의 콘텐츠 영역에 차례대로 띄움
        for (int i = 0; i < memoDataList.Count; i++)
        {
            // 메모 데이터가 null이 아니면서, 그리고 현재 일차에 해당하는 메모일 때
            if (memoDataList[i] != null && todayDate == memoDataList[i].dayObtained)
            {
                // UI 슬롯 공간이 부족하면 멈춤
                if (slotIndex >= memoObjects.Length)
                {
                    Debug.LogWarning("[MemosPanel] 표시할 메모 개수가 UI 슬롯(memoObjects) 갯수를 초과했습니다!");
                    break;
                }

                // 메모 내용을 해당하는 UI 슬롯에 생성 및 할당
                GameObject memoInstance = Instantiate(memoDataList[i].memoPrefab, memoObjects[slotIndex].transform);
                
                // 텍스트 설정
                TMP_Text textComponent = memoInstance.GetComponentInChildren<TMP_Text>();
                if (textComponent != null) textComponent.text = memoDataList[i].memoContent;
                
                // 해당 슬롯 활성화
                memoObjects[slotIndex].SetActive(true);
                
                // 다음 메모는 다음 슬롯에 넣기 위해 인덱스 증가
                slotIndex++;
            }
        }
    }
}
