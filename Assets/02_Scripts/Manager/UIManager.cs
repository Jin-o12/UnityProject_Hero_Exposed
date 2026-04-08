/// <summary>
/// UI 상태와 흐름을 총괄하는 코드입니다.
/// UI의 활성화 여부 및 순서를 관리합니다. 
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.U2D;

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
    [SerializeField] private ChatUIManager chatUIManager;
    [SerializeField] private GameUIController gameUIController;
    [SerializeField] private ItemTableUI itemTableUI;
    [SerializeField] private NPCWindow npcWindow;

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
        
    }

    

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == "GameScene")
        {
            chatUIManager = FindFirstObjectByType<ChatUIManager>();
            gameUIController = FindFirstObjectByType<GameUIController>();
            itemTableUI = FindFirstObjectByType<ItemTableUI>();
            npcWindow = FindFirstObjectByType<NPCWindow>();
        }

        // 씬이 다시 로드될 때 파괴된 팝업 오브젝트들에 대한 레퍼런스 초기화
        UIDictionary.Clear();
        UIflowStack.Clear();

        if (scene.name == "MainScene")
        {
            // 게임 씬 로드 시 UI 이벤트 초기화
            // 메인 화면 UI 이벤트
            MainUIController.OnSettingRequested -= ShowPopup;
            MainUIController.OnSettingRequested += ShowPopup;
        }

        // 팝업 닫기 이벤트
        IPopupBase.OnClosePopupRequested -= ClosePopup;
        IPopupBase.OnClosePopupRequested += ClosePopup;

        // 게임 씬 로드 시 UI 초기화
        InitUIManager();
    }

    private void Start()
    {
        
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /* 씬 로드 시 UI 초기화 */
    public void InitUIManager()
    {
        if(SceneManager.GetActiveScene().name == "MainScene")
        {
            // 메인 화면 UI 초기화
            MainUIController mainUI = FindObjectOfType<MainUIController>();
        }
        else if (SceneManager.GetActiveScene().name == "GameScene")
        {
            // 채팅 UI 초기화 및 AI 대기 상태 초기화
            chatUIManager.InitAIChat(DataManager.instance.sessionData);
            // 아이템 테이블 UI 초기화
            itemTableUI.Initialize(DataManager.instance.sessionData.playerItems);
        }
    }

    /* 상관 대사 출력 */
    public void SetSuperiorDialogue()
    {
        chatUIManager.SetIsWaiting(true);   // 대사 출력 시작 시 입력 대기 상태로 전환
        chatUIManager.IsChatDisable(true);  // 채팅창 비활성화

        // 오늘 날짜 가져오기
        int today = DataManager.instance.saveData.DayState;
        // Intro면 시작 대사, Outro면 종료 대사
        int log = GameManager.instance.currentGameState == GameState.Intro ? 1 : 2;
        
        // StaticData에서 대사 가져오기 상관 대사 로그 가져오기
        SuperiorLogData superiorLogs = LoadSuperiorLog.instance.GetSuperiorLog(today, log);

        if(superiorLogs != null)
        {
            // 상관 스텐딩 일러스트 가져와서 출력
            SpriteAtlas superiorImage = Resources.Load<SpriteAtlas>($"Data/Character/Superior");
            npcWindow.SetNPCImage(superiorImage);

            // 상관 대사 리스트를 코루틴으로 넘겨줌
            StartCoroutine(ShowDialogueWithDelay(superiorLogs));
        }
        else
        {
            Debug.Log("Intro 대사 없음 -> 게임 시작 (Playing State)");
            chatUIManager.SetIsWaiting(false); // 대사 출력이 끝났으므로 입력 대기 상태 해제
            chatUIManager.IsChatDisable(false);  // 채팅창 활성화
            GameManager.instance.ChangeGameState(GameState.Playing);
        }
    }

    /* 상관 대사 출력 코루틴 */
    IEnumerator ShowDialogueWithDelay(SuperiorLogData logs)
    {
        //Debug.Log($"상관 대사 출력 시작, 총 {logs.Dialogue.Count}개의 대사가 있습니다.");
        // 대사가 있는 상황에서만 대사 출력 로직 실행
        if(logs.Dialogue != null && logs.Dialogue.Count != 0)
        {
            foreach (var log in logs.Dialogue)
            {
                // 대사 출력 로직 구현
                Debug.Log($"상관 대사 출력: {log}");
                chatUIManager.UpdateChatMessage("상관", log);

                // 무한 루프(while)로 인한 유니티 프리징 방지! 마우스 클릭 이벤트를 yield return으로 대기
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return));
                
                // 한 번 클릭에 여러 대사가 넘어가는 것을 막기 위해 한 프레임 쉼
                yield return null;
            }
        }
        
        // 모든 대사 출력이 끝나면 게임 상태를 변경
        if (GameManager.instance.currentGameState == GameState.Intro)
        {
            Debug.Log("Intro 대사 종료 -> 게임 시작 (Playing State)");
            chatUIManager.SetIsWaiting(false); // 대사 출력이 끝났으므로 입력 대기 상태 해제
            chatUIManager.IsChatDisable(false);  // 채팅창 활성화
            GameManager.instance.ChangeGameState(GameState.Playing);

            // 상급자 대사 종료 직후, 첫 번째 대기 중인 NPC의 일러스트 및 프롬프트를 띄우기 위해 명시적으로 호출
            UpdateNPCUI();
        }
        else if (GameManager.instance.currentGameState == GameState.Outro)
        {
            Debug.Log("Outro 대사 종료 -> 정산 화면으로 이동");
            GameManager.instance.CalculateResult();
        }
    }

    public void UpdateNPCUI()
    {
        // 현재 대화하고 있는 NPC의 일러스트 업데이트
        npcWindow.SetNPCImage();
        // NPC UI 정보 업데이트
        gameUIController.UpdateNPCInfo();
        // 게임 NPC UI 초기화  
        gameUIController.InitPanel();           
        // NPC 채팅 프롬프트 전송 및 대화 시작
        NPCChatManager.Instance.SendPrompt();            
        // NPC 채팅 정보 업데이트 후 입력 대기 상태로 전환
        chatUIManager.InitAIChat(DataManager.instance.sessionData);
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