/// <summary>
/// UI 상태와 흐름을 총괄하는 코드입니다.
/// UI의 활성화 여부 및 순서를 관리합니다. 
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    /* 인스턴스화 */
    private static UIManager _instance;
    public static UIManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<UIManager>();
            }
            return _instance;
        }
    }

    [Header("Components")]
    [SerializeField] private MenualPopup menualPopup;         // 메뉴얼 팝업 레퍼런스

    /* 각 UI를 Enum으로 구분하고 생성, 생성된 UI들을 Dictionary로 찾아 Stack에 기록하여 UI 흐름을 관리함 */
    [Header("UI Popups Setup")]
    // 모든 UI 팝업 프리팹 및 타입 저장
    [SerializeField] private List<UIPopupData> popupData;
    // 생성된 팝업들을 캐싱할 Dictionary
    private Dictionary<UIType, GameObject> UIDictionary = new Dictionary<UIType, GameObject>();
    // UI 흐름을 실질적으로 관리할 Stack
    public Stack<GameObject> UIflowStack = new Stack<GameObject>();


    private void Awake()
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
    }

    private void OnEnable()
    {
        // 유니티 내장 씬 로드 이벤트
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;

        // 메인 화면 UI 이벤트
        MainUIController.OnSettingRequested += ShowPopup;

        // 팝업 닫기 이벤트
        IPopupBase.OnClosePopupRequested += ClosePopup;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        
        MainUIController.OnSettingRequested -= ShowPopup;

        IPopupBase.OnClosePopupRequested -= ClosePopup;
    }

    private void Start()
    {
        MenualPopup menualPopup = FindObjectOfType<MenualPopup>();
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // 씬이 다시 로드될 때 파괴된 팝업 오브젝트들에 대한 레퍼런스 초기화
        UIDictionary.Clear();
        UIflowStack.Clear();
    }

    private void IntroGameUILoad()
    {
        if (menualPopup != null)
            menualPopup.InitPagesText(DataManager.instance.staticData.menualData);
    }

    /* 팝업 출력 */
    public void ShowPopup(UIType _type)
    {
        // 이미 존재하는(생성된) UI면 해당 UI를 활성화하고 Stack에 적재
        if(UIDictionary.TryGetValue(_type, out GameObject targetUI))
        {
            // 스택에 없다면 다시 활성화하고 스택에 추가
            if (!UIflowStack.Contains(targetUI))
            {
                targetUI.SetActive(true);
                UIflowStack.Push(targetUI);
            }
            return;
        }

        // 캐싱된 오브젝트가 없을 경우에는 새로 생성
        UIPopupData data = popupData.Find(p => p.uiType == _type);
        if(data.uiObject!=null)
        {
            GameObject newPopup = Instantiate(data.uiObject);
            UIDictionary.Add(_type, newPopup);
            UIflowStack.Push(newPopup);
        }
        else
        {
            Debug.Log($"{data.uiType} 타입의 UI가 현재 UI 목록에 없습니다..");
        }
    }

    /* UI 스택에 실행 시킨 UI 추가 */
    public void RegisterPopupToStack(GameObject _popup)
    {
        UIflowStack.Push(_popup);
    }

    /* UI 스텍 가장 위의 값을 제거하고 이전 UI 존재 시 활성화 */
    public void ClosePopup()
    {
        if (UIflowStack.Count > 0)
        {
            GameObject currentPopup = UIflowStack.Pop();
            currentPopup.SetActive(false);
            if (UIflowStack.Count > 0)
                UIflowStack.Peek().SetActive(true);
        }
    }
}