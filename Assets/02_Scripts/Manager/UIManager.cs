/// <summary>
/// UI 상태와 흐름을 총괄하는 코드입니다.
/// UI의 활성화 여부 및 순서를 관리합니다. 
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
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
    [SerializeField] private MainUIController mainUIController;

    /* 각 UI를 Enum으로 구분하고 생성, 생성된 UI들을 Dictionary로 찾아 Stack에 기록하여 UI 흐름을 관리함 */
    [Header("UI Popups Setup")]
    // 모든 UI 팝업 프리팹 및 타입 저장
    [SerializeField] private List<UIPopupData> popupData;
    // 생성된 팝업들을 캐싱할 Dictionary
    private Dictionary<UIType, GameObject> UIDictionary = new Dictionary<UIType, GameObject>();
    // UI 흐름을 실질적으로 관리할 Stack
    public Stack<GameObject> UIflowStack = new Stack<GameObject>();
    
    // 연출이 진행 중인지 여부 (중복 조작 방지)
    private bool isAnimating = false;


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
        InitUIManager();
        // 메인 화면 UI 초기화

        if(scene.name == "MainScene")
        {
            InitMainUIManager();
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /* 씬 로드 시 UI 초기화 */
    public void InitUIManager()
    {
        // 씬이 다시 로드될 때 파괴된 팝업 오브젝트들에 대한 레퍼런스 초기화
        UIDictionary.Clear();
        UIflowStack.Clear();

        // 씬 로드 시 초기화
        isAnimating = false;

        // 씬 전환 시 EventSystem이 파괴된 UI 오브젝트를 선택 상태로 계속 보유하면 DoStateTransition 에러가 발생 → null로 초기화
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        // 패널 공통 팝업 이벤트 연결
        IPanelBase.OnPopupRequested -= ShowPopup;
        IPanelBase.OnPopupRequested += ShowPopup;

        // 팝업 닫기 이벤트
        IPopupBase.OnClosePopupRequested -= ClosePopup;
        IPopupBase.OnClosePopupRequested += ClosePopup;   
    }

    public void InitMainUIManager()
    {
        mainUIController = FindFirstObjectByType<MainUIController>();
    }

    public void InitGameUIManager()
    {
        // 씬 내 컴포넌트 재참조
        chatUIManager = FindFirstObjectByType<ChatUIManager>();
        npcWindow = FindFirstObjectByType<NPCWindow>();
        gameUIController = FindFirstObjectByType<GameUIController>();
        itemTableUI = FindFirstObjectByType<ItemTableUI>();

        // 채팅 UI 초기화 및 AI 대기 상태 초기화
        chatUIManager.InitAIChat(DataManager.instance.sessionData);
        // 아이템 테이블 UI 초기화
        itemTableUI.Initialize(DataManager.instance.sessionData.playerItems);
        // UIManager 초기화 후 상급자 대사 설정
        SetSuperiorDialogue();
    }

    /* 상급자 대사 출력 */
    public void SetSuperiorDialogue()
    {
        chatUIManager.SetIsWaiting(true);   // 대사 출력 시작 시 입력 대기 상태로 전환
        chatUIManager.IsChatDisable(true);  // 채팅창 비활성화

        // 오늘 날짜 가져오기
        int today = DataManager.instance.saveData.DayState;
        // Intro면 시작 대사, Outro면 종료 대사
        int log = GameManager.instance.currentGameState == GameState.Intro ? 1 : 2;
        // 상급자 대사 처리 시에는 말풍선 효과음 재생 안 하도록 설정
        if(GameManager.instance.currentGameState == GameState.Intro || GameManager.instance.currentGameState == GameState.Outro)
            chatUIManager.isPlayTalkSound = false;
        
        LoadSuperiorLog loader = LoadSuperiorLog.instance;
        List<string> dialogue = loader.GetSuperiorLog(today, log)?.Dialogue;

        if (dialogue?.Count > 0)
        {
            // 상관 스텐딩 일러스트 가져와서 출력
            SpriteAtlas superiorImage = Resources.Load<SpriteAtlas>($"Data/Character/Superior");
            npcWindow.SetNPCImage(superiorImage);
            // NPC 입장 연출
            StartCoroutine(GameManager.instance.NpcWalkInAnimation());

            // 상관 대사 리스트를 코루틴으로 넘겨줌
            List<string> englishDialogue = loader.GetSuperiorLog(today, log, LoadSuperiorLog.EnglishLocaleCode)?.Dialogue;
            StartCoroutine(ShowDialogueWithDelay(dialogue, englishDialogue));
        }
        else
        {
            StartNpcChat();
        }
    }

    /* 상급자 대사 종료 처리 공통 로직 */
    private void StartNpcChat()
    {
        chatUIManager.SetIsWaiting(false); 
        chatUIManager.IsChatDisable(false);  

        if (GameManager.instance.currentGameState == GameState.Intro)
        {
            GameManager.instance.ChangeGameState(GameState.Playing);
        }
        else if (GameManager.instance.currentGameState == GameState.Outro)
        {
            GameManager.instance.CalculateResult();
        }
        chatUIManager.isPlayTalkSound = false;
    }

    /* 상관 대사 출력 코루틴 */
    IEnumerator ShowDialogueWithDelay(List<string> dialogue, List<string> englishDialogue)
    {
        // "Enter로 넘기기" 안내 문구 활성화
        chatUIManager.SetSkipHintVisible(true);

        for (int i = 0; i < dialogue.Count; i++)
        {
            var selectedLocale = LocalizationSettings.SelectedLocaleAsync;
            if (!selectedLocale.IsDone)
                yield return selectedLocale;

            bool useEnglish = selectedLocale.Result?.Identifier.Code == LoadSuperiorLog.EnglishLocaleCode;
            string line = dialogue[i];
            if (useEnglish && englishDialogue != null && i < englishDialogue.Count &&
                !string.IsNullOrWhiteSpace(englishDialogue[i]))
            {
                line = englishDialogue[i];
            }

            chatUIManager.UpdateChatMessage(useEnglish ? "Supervisor" : "상관", line);

            // 마우스 클릭 또는 엔터 키 이벤트를 대기
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return));
            
            yield return null;
        }

        // 대화가 끝났으므로 안내 문구 비활성화
        chatUIManager.SetSkipHintVisible(false);

        // NPC 퇴장 연출
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, 1.0f, 1f);
        yield return new WaitForSeconds(3.0f);
        StartNpcChat();
    }

    public void UpdateNPCUI()
    {
        if (DataManager.instance.sessionData.nowNpcInfo == null) return;

        // 현재 대화하고 있는 NPC의 일러스트 업데이트
        npcWindow.SetNPCImage();
        // 게임 NPC UI 초기화
        gameUIController.InitPanel();           
        // NPC 채팅 UI 초기화 및 대화 시작 (이곳에서 SendPrompt 호출)
        chatUIManager.InitAIChat(DataManager.instance.sessionData);
        NPCChatManager.Instance.SendPrompt();            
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
                
                // [VFX 추가] 창이 열릴 때 뿅 하고 나타나는 연출 신호 발생
                TriggerPopUpVFX(targetUI);
            }
            if(_type == UIType.NoticeNewGame || _type == UIType.NoticeQuit || _type == UIType.NoticeMainMenu)
            {
                targetUI.GetComponent<NoticePopup>().InitNoticeText(_type);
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

            // [VFX 추가] 프리팹이 생성되어 띄워질 때 연출 신호 발생
            TriggerPopUpVFX(newPopup);

            if(_type == UIType.NoticeNewGame || _type == UIType.NoticeQuit || _type == UIType.NoticeMainMenu)
            {
                newPopup.GetComponent<NoticePopup>().InitNoticeText(_type);
            }
        }
        else
        {
            Debug.Log($"{data.uiType} 타입의 UI가 현재 UI 목록에 없습니다..");
        }
    }

    /* 전역 VFX 매니저에게 팝업 연출 신호를 보냄 */
    private void TriggerPopUpVFX(GameObject _popup)
    {
        CanvasGroup cg = _popup.GetComponent<CanvasGroup>();
        
        // [중요 수정] CanvasScaler가 붙은 최상위 Canvas 대신, 실제 UI 내용이 있는 패널을 타겟으로 잡습니다.
        // 첫 번째 자식이 Dim(배경 까만화면)일 수 있으므로 "Panel"이름이 들어간 자식을 우선 탐색합니다.
        RectTransform targetPanelRect = null;
        for (int i = 0; i < _popup.transform.childCount; i++)
        {
            Transform child = _popup.transform.GetChild(i);
            if (child.name.IndexOf("Panel", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                targetPanelRect = child.GetComponent<RectTransform>();
                break;
            }
        }

        // 패널을 못 찾았다면 화면 맨 앞에 렌더링되는 가장 마지막 자식을 타겟으로 시도
        if (targetPanelRect == null && _popup.transform.childCount > 0)
            targetPanelRect = _popup.transform.GetChild(_popup.transform.childCount - 1).GetComponent<RectTransform>();
        
        // 자식이 아예 없다면 자기 자신
        if (targetPanelRect == null)
            targetPanelRect = _popup.GetComponent<RectTransform>(); 
        
        // 이벤트를 받아줄 매니저가 있고, 연출 대상 UI가 정상적일 때만 플래그를 세웁니다.
        if (cg != null && targetPanelRect != null && VFXEvents.OnPlayPopUp != null)
        {
            isAnimating = true; // 연출 시작
            VFXEvents.OnPlayPopUp.Invoke(cg, targetPanelRect, () => isAnimating = false); // 연출 종료 시 해제
        }
        else
        {
            // 연출이 불가능한 상황이면 즉시 조작 가능 상태로 둡니다.
            isAnimating = false;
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
        if (isAnimating) return; // 연출 중이면 조작 무시

        if (UIflowStack.Count > 0)
        {
            GameObject currentPopup = UIflowStack.Pop();
            
            // [VFX 추가] 닫히는 연출 신호 발생
            CanvasGroup cg = currentPopup.GetComponent<CanvasGroup>();
            RectTransform targetPanelRect = null;
            
            for (int i = 0; i < currentPopup.transform.childCount; i++)
            {
                Transform child = currentPopup.transform.GetChild(i);
                if (child.name.IndexOf("Panel", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    targetPanelRect = child.GetComponent<RectTransform>();
                    break;
                }
            }

            if (targetPanelRect == null && currentPopup.transform.childCount > 0)
                targetPanelRect = currentPopup.transform.GetChild(currentPopup.transform.childCount - 1).GetComponent<RectTransform>();

            if (targetPanelRect == null)
                targetPanelRect = currentPopup.GetComponent<RectTransform>();

            if (cg != null && targetPanelRect != null && VFXEvents.OnPlayPopUpClose != null)
            {
                isAnimating = true; // 연출 시작
                // 연출이 끝난 후 비활성화 하도록 콜백 전달
                VFXEvents.OnPlayPopUpClose.Invoke(cg, targetPanelRect, () => 
                {
                    currentPopup.SetActive(false);
                    isAnimating = false; // 연출 종료 시 해제
                });
            }
            else
            {
                // 연출 요소가 없거나 매니저가 없으면 즉시 비활성화 및 플래그 해제
                currentPopup.SetActive(false);
                isAnimating = false;
            }

            // 다음 팝업이 있다면 즉시 활성화
            if (UIflowStack.Count > 0)
                UIflowStack.Peek().SetActive(true);
        }
    }
    /* 채팅창 초기화 */
    public void ClearChat()
    {
        if (chatUIManager != null)
            chatUIManager.ClearChat();
    }

    /* 연출 중 플래그 설정 */
    public void SetIsAnimating(bool _isAnimating)
    {
        if(isAnimating!= _isAnimating)
            isAnimating = _isAnimating;
    }
}
