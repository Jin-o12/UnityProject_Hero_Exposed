/// <summary>
/// 게임 시스템을 총괄하는 스크립트입니다.
/// 스테이지에서의 게임 플레이를 진행시키고 이에 요구되는 단발성 데이터들을 관리합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

public enum GameState
{
    Intro,
    Playing,
    GameOver,
    Outro
}

public class GameManager : MonoBehaviour
{
    /* 인스턴스화 */
    private static GameManager _instance;
    public static GameManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
    }

    [Header("Components")]
    [SerializeField] private NPCChatManager npcChatManager;
    [SerializeField] private ChatUIManager chatUIManager;
    [SerializeField] private GameUIController gameUIController;
    [SerializeField] private ItemTableUI itemTableUI;
    [SerializeField] private NPCWindow npcWindow;
    
    [Header("Scenes Load")]
    [SerializeField] private string gameScene;

    [Header("Game Data")]
    private SessionData sessionData;    // 세션 데이터
    public GameState currentGameState;   // 현재 게임 상태

    private int addMoney;               // 정답 시 추가되는 점수 임의값

    private KeyCode openShopKey = KeyCode.Tab;        // 상점 UI를 열기 위한 키
    private KeyCode openSettingKey = KeyCode.Escape;   // 설정 UI를 열기 위한 키

    private void Awake()
    {
        // 인스턴스 생성
        if(_instance==null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        sessionData = FindFirstObjectByType<DataManager>().sessionData;
    }

    private void OnEnable()
    {
        // 유니티 내장 씬 로드 이벤트
        SceneManager.sceneLoaded += OnSceneLoaded;
        // 게임 UI의 결과 선택(Pass, Eject) 이벤트
        GameUIController.OnDecideResult += DecisionResult;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameUIController.OnDecideResult -= DecisionResult;
    }

    private void Start()
    {
        if(sessionData==null)
            this.sessionData = DataManager.instance.sessionData;
        addMoney = 10; // 정답 시 추가되는 점수 임의값
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == gameScene)
        {
            // Time.timeScale 원상복구 (게임오버 시 0으로 설정되었을 수 있음)
            Time.timeScale = 1f;

            // 씬이 로드될 때마다 필요한 컴포넌트들을 찾아 초기화
            npcChatManager = FindFirstObjectByType<NPCChatManager>();
            chatUIManager = FindFirstObjectByType<ChatUIManager>();
            gameUIController = FindFirstObjectByType<GameUIController>();
            itemTableUI = FindFirstObjectByType<ItemTableUI>();
            npcWindow = FindFirstObjectByType<NPCWindow>();

            // 씬 로드시 이벤트 다시 연결
            GameUIController.OnDecideResult -= DecisionResult;
            GameUIController.OnDecideResult += DecisionResult;

            currentGameState = GameState.Intro;
            initializeStage();
        }
    }

    /* 스테이지 시작 시 초기화 작업 */
    public void initializeStage()
    {
        // 세션 데이터 초기화: 기존 데이터 초기화 후 새로 할당 
        DataManager.instance.ClearSessionData();
        // 세션 데이터 주소 참조
        sessionData = DataManager.instance.sessionData;

        for(int i=0 ; i<sessionData.maxNpcNum ; i++)
        {
            sessionData.npcList.Add(LoadCharacterData.instance.GenerateRandomCharacter());
        }

        // 채팅 UI 초기화 및 AI 대기 상태 초기화
        chatUIManager.InitAIChat(sessionData);
        // 아이템 테이블 UI 초기화
        itemTableUI.Initialize(sessionData.playerItems);

        // 게임 시작: 인트로 대사 코루틴 단 1회 실행
        SetSuperiorDialogue();
    }

    public void Update()
    {
        // Playing 상태일 때만 NPC 등장 체크 및 상호작용 실행
        if(currentGameState == GameState.Playing)
        {
            CheckNPCHere();
            OnPressUIPopupKey();
        }
    }

    /* 상관 대사 출력 */
    public void SetSuperiorDialogue()
    {
        chatUIManager.SetIsWaiting(true); // 대사 출력 시작 시 입력 대기 상태로 전환
        chatUIManager.IsChatDisable(true);  // 채팅창 비활성화

        int today = DataManager.instance.saveData.DayState;
        // Intro면 시작 대사, Outro면 종료 대사
        int log = currentGameState == GameState.Intro ? 1 : 2;
        
        // LoadSuperiorLog가 아닌 StaticData에서 대사 가져오기
        SuperiorLogData superiorLogs = LoadSuperiorLog.instance.GetSuperiorLog(today, log);

        if(superiorLogs != null)
        {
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
            ChangeGameState(GameState.Playing);
        }
    }

    IEnumerator ShowDialogueWithDelay(SuperiorLogData logs)
    {
        Debug.Log($"상관 대사 출력 시작, 총 {logs.Dialogue.Count}개의 대사가 있습니다.");
        // 대사가 있는 상황에서만 대사 출력 로직 실행
        if(logs.Dialogue != null && logs.Dialogue.Count != 0)
        {
            foreach (var log in logs.Dialogue)
            {
                // 대사 출력 로직 구현
                chatUIManager.UpdateChatMessage("상관", log);

                // 무한 루프(while)로 인한 유니티 프리징 방지! 마우스 클릭 이벤트를 yield return으로 대기
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return));
                
                // 한 번 클릭에 여러 대사가 넘어가는 것을 막기 위해 한 프레임 쉼
                yield return null;
            }
        }
        

        // 모든 대사 출력이 끝나면 게임 상태를 변경
        if (currentGameState == GameState.Intro)
        {
            Debug.Log("Intro 대사 종료 -> 게임 시작 (Playing State)");
            chatUIManager.SetIsWaiting(false); // 대사 출력이 끝났으므로 입력 대기 상태 해제
            chatUIManager.IsChatDisable(false);  // 채팅창 활성화
            ChangeGameState(GameState.Playing);
        }
        else if (currentGameState == GameState.Outro)
        {
            Debug.Log("Outro 대사 종료 -> 정산 화면으로 이동");
            CalculateResult();
        }
    }

    /* 게임 진행 상태를 계속 관리 및 체크: 현재 대화하고 있는 NPC가 없고 대기중인 인원이 있다면 다음 NPC와의 대화 시작 */
    private void CheckNPCHere()
    {
        // 현재 대화하고 있는 NPC가 존재하지 않고, 대기중인 인원이 있다면 다음 NPC와의 대화 시작
        if(sessionData.nowNpcInfo == null && sessionData.nowNpcIdx < sessionData.npcList.Count)
        {
            sessionData.nowNpcInfo = sessionData.npcList[sessionData.nowNpcIdx];
            // NPC 정보 업데이트
            gameUIController.UpdateNPCInfo();
            // NPC 이미지 업데이트
            npcWindow.SetNPCImage();
            // AI 채팅 초기화 및 대화 시작
            chatUIManager.InitAIChat(sessionData);
            // NPC 채팅 프롬프트 전송
            npcChatManager.SendPrompt();
        }

        // 현재 대화하고 있는 NPC가 존재하지 않고, 목표 인원 수가 대기열 최대 인원 수보다 적다면 새로운 NPC 추가
        if(sessionData.nowNpcInfo == null && sessionData.npcList.Count < sessionData.maxNpcNum)
        {
            CharacterData newChar = LoadCharacterData.instance.GenerateRandomCharacter();
            sessionData.npcList.Add(newChar);
            Debug.Log($"{newChar.idCard.name}의 데이터가 등록되었습니다.");
        }
    }

    /* UI 팝업 키 입력 처리 */
    private void OnPressUIPopupKey()
    {
        if (Input.GetKeyDown(openSettingKey))
        {
            UIManager.instance.ShowPopup(UIType.Settings);
        }
        if (Input.GetKeyDown(openShopKey))
        {
            UIManager.instance.ShowPopup(UIType.Shop);
        }
    }

    /* 결과 선택에 대해 pass는 true, eject는 false로 받아 정답 유무를 계산 */
    public void DecisionResult(bool _answer)
    {
        if(currentGameState != GameState.Playing) return;

        CharacterData nowChar = sessionData.npcList[sessionData.nowNpcIdx];
        if((_answer && !nowChar.isFake)||(!_answer && nowChar.isFake))
        {
            sessionData.playerMoney += addMoney;
            Debug.Log($"Add {addMoney} Money, Now Money is {sessionData.playerMoney}");
        }
        else
        {
            sessionData.playerMoney -= addMoney;
            Debug.Log($"Subtract {addMoney} Money, Now Money is {sessionData.playerMoney}");
        }

        sessionData.nowNpcInfo = null;
        sessionData.nowNpcIdx++;

        // 게임 종료 시 (모든 NPC 검사 완료)
        if (sessionData.nowNpcIdx >= sessionData.maxNpcNum)
        {
            Debug.Log($"The Game is Over -> Outro 대사 시작");
            currentGameState = GameState.Outro;
            SetSuperiorDialogue();
            return;
        }
    }

    /* 게임 종료시 정산 */
    private void CalculateResult()
    {
        SceneController.instance.SettlementSceneLoad();
    }

    public void ChangeGameState(GameState newState)
    {
        currentGameState = newState;
    }
}
