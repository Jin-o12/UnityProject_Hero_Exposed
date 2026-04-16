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
    [SerializeField] private GameUIController gameUIController;
    
    [Header("Scenes Load")]
    [SerializeField] private string gameScene;

    [Header("Game Data")]
    private SessionData sessionData;    // 세션 데이터 주소 참조
    private StaticData staticData;      // 정적 데이터 주소 참조
    public GameState currentGameState;   // 현재 게임 상태

    private KeyCode openPauseKey = KeyCode.Escape;   // 설정 UI를 열기 위한 키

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
        DataConector.OnGameStateRequested += GetGameState;
    }

    private void OnDisable()
    {
        DataConector.OnGameStateRequested -= GetGameState;
    }

    private GameState GetGameState() { return currentGameState; }

    private void Start()
    {
#if UNITY_EDITOR
        // [에디터 전용] GameScene을 직접 실행했을 때 자체 초기화 수행
        // LoadingManager를 통한 정상 플로우가 완료된 경우에는 스킵
        if (SceneManager.GetActiveScene().name == "GameScene" && !LoadingManager.InitializedViaManager)
        {
            // GameScene이 직접 실행된 경우, 세션 데이터 초기화 및 스테이지 초기화 수행
            DataManager.instance.ClearSessionData();
            // 저장된 데이터가 있을 경우 저장된 데이터 불러오기
            if (DataManager.instance.HasSaveData())
                DataManager.instance.LoadData();

            // GameManager 초기화 및 UI 매니저 초기화
            initializeStage();
            UIManager.instance.InitGameUIManager();
        }
#endif
    }

    /* 스테이지 시작 시 초기화 작업 */
    public void initializeStage()
    {
        // 씬이 로드될 때마다 필요한 컴포넌트들을 찾아 초기화
        npcChatManager = FindFirstObjectByType<NPCChatManager>();
        gameUIController = FindFirstObjectByType<GameUIController>();

        // 씬 로드시 이벤트 다시 연결
        // 게임 UI의 결과 선택(Pass, Eject) 이벤트
        GameUIController.OnDecideResult -= DecisionResult;
        GameUIController.OnDecideResult += DecisionResult;

        // 세션 데이터 초기화: 기존 데이터 초기화 후 새로 할당 
        DataManager.instance.ClearSessionData();
        // 세션 데이터 초기화 직후 저장 데이터로부터 불러오기 (아이템, 자금 등 보존)
        if (DataManager.instance.HasSaveData())
            DataManager.instance.LoadData();
        // 세션 데이터 주소 참조
        sessionData = DataManager.instance.sessionData;
        staticData = DataManager.instance.staticData;

        // 이번 스테이지의 등장 NPC 수만큼 미리 생성
        for (int i = 0; i < sessionData.maxNpcNum; i++)
            sessionData.npcList.Add(LoadCharacterData.instance.GenerateRandomCharacter());

        // 현재 NPC 할당 정보
        sessionData.nowNpcIdx = 0;
        sessionData.nowNpcInfo = sessionData.npcList[0];

        // 인트로 모드로 기본 설정
        currentGameState = GameState.Intro;
    }

    public void Update()
    {
        // Playing 상태일 때만 NPC 등장 체크 및 상호작용 실행
        if(currentGameState == GameState.Playing)
            CheckNPCHere();
        
        // UI 팝업 키 입력은 연출 재생 시를 제외하면 언제나 체크 가능
        if(currentGameState != GameState.Finishing)
            OnPressUIPopupKey();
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
            // 다음 NPC 업데이트 연출
            StartCoroutine(NpcWalkInAnimation());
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
        }
    }

    /* UI 팝업 키 입력 처리 */
    private void OnPressUIPopupKey()
    {
        // 설정 팝업 (Esc)
        if (Input.GetKeyDown(openPauseKey))
        {
            UIManager.instance.ShowPopup(UIType.Pause);
        }
    }

    /* 결과 선택에 대해 pass는 true, eject는 false로 받아 정답 유무를 계산 */
    public void DecisionResult(bool _answer)
    {
        // 현재 게임 상태가 Playing이 아니면 (대화 중, 연출 중 등) 입력을 완전히 무시
        if (currentGameState != GameState.Playing) return;

        // 연출 중 중복 입력 방지
        currentGameState = GameState.Finishing;
        StartCoroutine(DecisionResultProcess(_answer));
    }

    /* 결과 처리 전체 흐름을 순서대로 실행하는 코루틴 */
    private IEnumerator DecisionResultProcess(bool _answer)
    {
        // 1. 도장 애니메이션 완료까지 대기
        yield return StartCoroutine(StampAnimation(_answer));

        // 2. 추가 연출 (필요 시 이 자리에 추가)
        yield return StartCoroutine(NpcReplaceAnimation());

        // 3. 모든 연출 완료 후 데이터 처리
        CalculateTrustPoint(_answer);

        // 다음 NPC로 이동 준비
        sessionData.nowNpcInfo = null;
        sessionData.nowNpcIdx++;

        // 게임 상태 복구 후 종료 여부 확인
        currentGameState = GameState.Playing;
        CheckNpcExist();
    }

    /* 정답 여부에 따라 신뢰도를 계산 */
    public void CalculateTrustPoint(bool _answer)
    {
        int _addMoney = staticData.addMoney;
        CharacterData nowChar = sessionData.npcList[sessionData.nowNpcIdx];

        // 정답 여부 판정
        bool isCorrect = (nowChar.isPass == _answer);
        // 돈 증감
        sessionData.playerMoney += isCorrect ? _addMoney : (-1*_addMoney);
        // 영웅 검거 수 증감
        sessionData.heroCaught += isCorrect ? 1 : 0;
        // 해당 NPC 직업에 대한 신뢰도 수치
        int trustPointChange;
        if(nowChar.npcType == IdentityTypes.T_INSPECTOR)
            trustPointChange = DataManager.instance.staticData.addTrustPoint_Inspector;
        else
            trustPointChange = DataManager.instance.staticData.addTrustPoint;
        // 정답 여부에 따라 신뢰도 증감
        sessionData.trustPoint += isCorrect ? trustPointChange : -trustPointChange;

        Debug.Log($"nowChar.isPass: {nowChar.isPass}, 정답 여부: {isCorrect}");
        Debug.Log($"현재 자금: {sessionData.playerMoney}, 신뢰 점수: {sessionData.trustPoint}");
    }

    /* 결과 선택 시 도장 애니메이션 코루틴 */
    private IEnumerator StampAnimation(bool _answer)
    {
        // UI를 더미 상태로 띄움
        UIManager.instance.ShowPopup(UIType.Permit);
        yield return new WaitForSeconds(1.0f);
        // 도장을 찍음
        VFXEvents.OnPlayStamp?.Invoke(_answer);
        yield return new WaitForSeconds(1.0f);
        // 팝업을 닫음
        UIManager.instance.ClosePopup();
        yield return new WaitForSeconds(0.5f);
        if(!_answer)
        {
            VFXEvents.OnShakeScreen?.Invoke(0.3f, 40f);
            VFXEvents.OnPlayBulkhead?.Invoke();
            yield return new WaitForSeconds(1.0f);
        }
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, 0.0f);
        yield return new WaitForSeconds(1.0f);
        
    }

    private IEnumerator NpcWalkInAnimation()
    {
        //Debug.Log("NpcWalkInAnimation");
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, -600.0f);
        yield return new WaitForSeconds(2.0f);
    }

    private IEnumerator NpcReplaceAnimation()
    {
        //Debug.Log("NpcReplaceAnimation");
        yield return new WaitForSeconds(2.0f);
    }

    /* 모든 NPC가 처리 되었는지 검사 */
    public void CheckNpcExist()
    {
        // 게임 종료 시 (모든 NPC 검사 완료)
        if (sessionData.nowNpcIdx >= sessionData.maxNpcNum)
        {
            // 아웃트로 상태로 변경
            currentGameState = GameState.Outro;
            
            // 마지막 NPC 대화 종료 후 채팅창 초기화
            UIManager.instance.ClearChat();
            UIManager.instance.SetSuperiorDialogue();
            return;
        }
    }

    /* 게임 종료시 정산 */
    public void CalculateResult()
    {
        DataManager.instance.SaveData();
        SceneController.instance.SettlementSceneLoad();
    }

    public void ChangeGameState(GameState newState)
    {
        currentGameState = newState;
    }
}
