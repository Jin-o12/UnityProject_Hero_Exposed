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
    [SerializeField] private NPCWindow npcWindow;
    
    [Header("Scenes Load")]
    [SerializeField] private string gameScene;

    [Header("Game Data")]
    private SessionData sessionData;    // 세션 데이터 주소 참조
    public GameState currentGameState;   // 현재 게임 상태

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
    }

    private void OnEnable()
    {
        // 유니티 내장 씬 로드 이벤트
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == gameScene)
        {
            // Time.timeScale 원상복구
            Time.timeScale = 1f;

            // 씬이 로드될 때마다 필요한 컴포넌트들을 찾아 초기화
            npcChatManager = FindFirstObjectByType<NPCChatManager>();
            npcWindow = FindFirstObjectByType<NPCWindow>();

            // 세션 데이터 주소 참조
            sessionData = FindFirstObjectByType<DataManager>().sessionData;

            // 씬 로드시 이벤트 다시 연결
            // 게임 UI의 결과 선택(Pass, Eject) 이벤트
            GameUIController.OnDecideResult -= DecisionResult;
            GameUIController.OnDecideResult += DecisionResult;
        }
    }

    private void Start()
    {
        // 게임 모드 설정 및 초기화 작업 시작
        currentGameState = GameState.Intro;
        initializeStage();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /* 스테이지 시작 시 초기화 작업 */
    public void initializeStage()
    {
        //Debug.Log("Stage Initialization Started");

        // 세션 데이터 초기화: 기존 데이터 초기화 후 새로 할당 
        DataManager.instance.ClearSessionData();
        Debug.Log("Session Data의 npc 목록 초기화 여부: " + (DataManager.instance.sessionData.npcList.Count == 0 ? "성공" : "실패"));
        // 세션 데이터 주소 참조
        sessionData = DataManager.instance.sessionData;

        // 이번 스테이지의 등장 NPC 수만큼 미리 생성
        for (int i = 0; i < sessionData.maxNpcNum; i++)
        {
            sessionData.npcList.Add(LoadCharacterData.instance.GenerateRandomCharacter());
        }

        // 현재 NPC 할당 정보
        sessionData.nowNpcIdx = 0;
        sessionData.nowNpcInfo = sessionData.npcList[0];

        // 인트로 모드로 기본 설정
        currentGameState = GameState.Intro;
        // 게임 시작: 인트로 대사 코루틴 단 1회 실행
        UIManager.instance.SetSuperiorDialogue();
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

    /* 게임 진행 상태를 계속 관리 및 체크: 현재 대화하고 있는 NPC가 없고 대기중인 인원이 있다면 다음 NPC와의 대화 시작 */
    private void CheckNPCHere()
    {
        // 현재 대화하고 있는 NPC가 존재하지 않고, 대기중인 인원이 있다면 다음 NPC와의 대화 시작
        if(sessionData.nowNpcInfo == null && sessionData.nowNpcIdx < sessionData.npcList.Count)
        {
            sessionData.nowNpcInfo = sessionData.npcList[sessionData.nowNpcIdx];
            // NPC UI 정보 업데이트
            UIManager.instance.UpdateNPCUI();
            // NPC 채팅 프롬프트 전송 및 대화 시작
            npcChatManager.SendPrompt();
        }
        AddNPCToQueue();
    }

    /* NPC 추가 */
    private void AddNPCToQueue()
    {
        // 현재 대화하고 있는 NPC가 존재하지 않고, 목표 인원 수가 대기열 최대 인원 수보다 적다면 새로운 NPC 추가
        if(sessionData.nowNpcInfo == null && sessionData.npcList.Count < sessionData.maxNpcNum)
        {
            CharacterData newChar = LoadCharacterData.instance.GenerateRandomCharacter();
            sessionData.npcList.Add(newChar);
            Debug.Log($"{newChar.name}의 데이터가 등록되었습니다.");
        }
    }

    /* UI 팝업 키 입력 처리 */
    private void OnPressUIPopupKey()
    {
        if (Input.GetKeyDown(openSettingKey))
        {
            UIManager.instance.ShowPopup(UIType.Settings);
        }
    }

    /* 결과 선택에 대해 pass는 true, eject는 false로 받아 정답 유무를 계산 */
    public void DecisionResult(bool _answer)
    {
        int _addMoney = DataManager.instance.staticData.addMoney; // 정답 시 추가되는 점수
        if(currentGameState != GameState.Playing) return;

        CharacterData nowChar = sessionData.npcList[sessionData.nowNpcIdx];
        if((_answer && !nowChar.isFake)||(!_answer && nowChar.isFake))
        {
            sessionData.playerMoney += _addMoney;
            Debug.Log($"Add {_addMoney} Money, Now Money is {sessionData.playerMoney}");
        }
        else
        {
            sessionData.playerMoney -= _addMoney;
            Debug.Log($"Subtract {_addMoney} Money, Now Money is {sessionData.playerMoney}");
        }

        sessionData.nowNpcInfo = null;
        sessionData.nowNpcIdx++;

        // 게임 종료 시 (모든 NPC 검사 완료)
        if (sessionData.nowNpcIdx >= sessionData.maxNpcNum)
        {
            Debug.Log($"The Game is Over -> Outro 대사 시작");
            currentGameState = GameState.Outro;
            UIManager.instance.SetSuperiorDialogue();
            return;
        }
    }

    /* 게임 종료시 정산 */
    public void CalculateResult()
    {
        SceneController.instance.SettlementSceneLoad();
    }

    public void ChangeGameState(GameState newState)
    {
        currentGameState = newState;
    }
}
