/// <summary>
/// 게임 시스템을 총괄하는 스크립트입니다.
/// 스테이지에서의 게임 플레이를 진행시키고 이에 요구되는 단발성 데이터들을 관리합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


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
    
    [Header("Scenes Load")]
    [SerializeField] private string gameScene;

    [Header("Game Data")]
    private SessionData sessionData;    // 세션 데이터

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

            initializeStage();
        }
    }

    /* 스테이지 시작 시 초기화 작업 */
    public void initializeStage()
    {
        this.sessionData = DataManager.instance.sessionData;

        // 인물 리스트 초기화
        sessionData.npcList.Clear();

        // 파라미터 초기화
        sessionData.nowNpcIdx = 0;              // 현재 NPC 인덱스
        sessionData.playerMoney = 1000;         // 현재 자금

        // 임의로 전체 인원 지정 (추후 변경)
        sessionData.maxNpcNum = 5;

        for(int i=0 ; i<sessionData.maxNpcNum ; i++)
        {
            sessionData.npcList.Add(LoadCharacterData.instance.GenerateRandomCharacter());
            //Debug.Log($"{sessionData.npcList[i].idCard.name}의 데이터가 등록되었습니다.");
        }

        // 채팅 UI 초기화 및 AI 대기 상태 초기화
        chatUIManager.InitAIChat(sessionData);
        // 아이템 테이블 UI 초기화
        itemTableUI.Initialize(sessionData.playerItems);

        CheckNPCHere();
    }

    public void Update()
    {
        CheckNPCHere();
        OnPressUIPopupKey();
    }

    /* 게임 진행 상태를 계속 관리 및 체크: 현재 대화하고 있는 NPC가 없고 대기중인 인원이 있다면 다음 NPC와의 대화 시작 */
    private void CheckNPCHere()
    {
        // 현재 대화하고 있는 NPC가 존재하지 않고, 대기중인 인원이 있다면 다음 NPC와의 대화 시작
        if(sessionData.nowNpcInfo == null && sessionData.nowNpcIdx < sessionData.npcList.Count)
        {
            sessionData.nowNpcInfo = sessionData.npcList[sessionData.nowNpcIdx];
            // Npc 정보 업데이트 이벤트가 있었던 자리 //
            gameUIController.UpdateNPCInfo();
            chatUIManager.InitAIChat(sessionData);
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
        CharacterData nowChar = sessionData.npcList[sessionData.nowNpcIdx];
        //Debug.Log($"your answer is {_answer}, he(her) was fake?: {nowChar.isFake}");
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

        // 게임 종료 시
        if(sessionData.nowNpcIdx>=sessionData.maxNpcNum)
        {
            Debug.Log($"The Game is Over");
            CalculateResult();
            return;
        }
    }

    /* 게임 종료시 정산 */
    private void CalculateResult()
    {
        SceneController.instance.SettlementSceneLoad();
    }
}
