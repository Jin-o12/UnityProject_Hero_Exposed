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
            DataManager.instance.ClearSessionData();
            if (DataManager.instance.HasSaveData())
                DataManager.instance.LoadData();

            // NPC 목록 초기화
            SessionData session = DataManager.instance.sessionData;
            LoadCharacterData.instance.InitializeNpcList(session, session.DayState);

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
        GameUIController.OnDecideResult -= DecisionResult;
        GameUIController.OnDecideResult += DecisionResult;

        // SessionData 주소 참조
        sessionData = DataManager.instance.sessionData;
        staticData = DataManager.instance.staticData;

        // 현재 NPC 할당 정보 초기화 (null로 갱쳐두어야 Playing 전환 후 CheckNPCHere가 첫 NPC를 정상 등장시킴)
        sessionData.nowNpcIdx = 0;
        sessionData.nowNpcInfo = null;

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


        // 특정 게임 모드에서 입력 모두 차단
        if(gameUIController && (currentGameState == GameState.Intro || currentGameState == GameState.Outro || currentGameState == GameState.Finishing))
            gameUIController.BlockInput(true);
    }

    /* 게임 진행 상태를 계속 관리 및 체크: 현재 대화하고 있는 NPC가 없고 대기중인 인원이 있다면 다음 NPC와의 대화 시작 */
    private void CheckNPCHere()
    {
        // 현재 대화하고 있는 NPC가 존재하지 않고, 대기중인 인원이 있다면 다음 NPC와의 대화 시작
        if(sessionData.nowNpcInfo == null && sessionData.nowNpcIdx < sessionData.npcList.Count)
        {
            sessionData.nowNpcInfo = sessionData.npcList[sessionData.nowNpcIdx];
            Debug.Log($"NPC type? : {sessionData.nowNpcInfo.npcType}");
            // NPC UI 정보 업데이트
            UIManager.instance.UpdateNPCUI();
            // 다음 NPC 입장 연출
            StartCoroutine(NpcWalkInAnimation());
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
        DecisionResultProcess(_answer);
    }

    /* 결과 처리 전체 흐름을 순서대로 실행하는 코루틴 */
    private void DecisionResultProcess(bool _answer)
    {
        // 모든 연출 완료 후 처리하는 코루틴 시작
        StartCoroutine(WaitForAllAnimationsAndProcess(_answer));
    }

    /* 모든 연출이 완료될 때까지 대기한 후 데이터 처리 */
    private IEnumerator WaitForAllAnimationsAndProcess(bool _answer)
    {
        // StampAnimation과 NpcReplaceAnimation이 모두 완료될 때까지 대기
        yield return StartCoroutine(StampAnimation(_answer));
        yield return StartCoroutine(NpcReplaceAnimation());
        
        // 모든 연출 완료 후 버튼 입력 허용
        gameUIController.BlockInput(false);
        
        // 데이터 처리
        CalculateTrustPoint(_answer);
        // 다음 NPC로 이동 준비
        ReadyNextNPC();
    }

    /* 다음 NPC로 이동 준비 및 게임 상태 복구 */
    private void ReadyNextNPC()
    {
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
        int _addMoney = staticData.addMoney;                                // 일반적인 정답 시 추가되는 금액
        int _addTrustPoint = staticData.addTrustPoint;                      // 일반적인 정답 시 추가되는 신뢰 점수
        int _addMoney_Inspector = staticData.addMoney_Inspector;            // 검사관 NPC에 대한 금전적 보상/패널티
        int _addTrustPoint_Inspector = staticData.addTrustPoint_Inspector;  // 검사관 NPC에 대한 신뢰 점수
        int _addMoney_Smuggler = staticData.addMoney_Smuggler;              // 밀수꾼 NPC에 대한 금전적 보상/패널티
        int _addTrustPoint_Smuggler = staticData.addTrustPoint_Smuggler;    // 밀수꾼 NPC에 대한 신뢰 점수

        CharacterData nowChar = sessionData.npcList[sessionData.nowNpcIdx]; // 현재 NPC 데이터 참조

        switch (nowChar.npcType)
        {
            case IdentityTypes.T_DEMON:
                // Pass를 선택했을 시 보상, 그렇지 않으면 패널티
                sessionData.playerMoney += _answer ? _addMoney : (-1*_addMoney);
                sessionData.correctCounts += _answer ? 1 : 0;
                sessionData.trustPoint += _answer ? _addTrustPoint : -_addTrustPoint;
                break;
            case IdentityTypes.T_HUMAN:
                // Eject를 선택했을 시 보상, 그렇지 않으면 패널티
                sessionData.playerMoney += _answer ? (-1*_addMoney) : _addMoney;
                sessionData.correctCounts += _answer ? 0 : 1;
                sessionData.trustPoint += _answer ? -_addTrustPoint : _addTrustPoint;
                break;
            case IdentityTypes.T_INSPECTOR:
                // Pass를 선택했을 시 큰 패널티, Eject를 선택했을 시 큰 이득
                sessionData.playerMoney += _answer ? (-1 * _addMoney_Inspector): _addMoney_Inspector;
                sessionData.passInspector += _answer ? 1 : 0;
                sessionData.trustPoint += _answer ? -_addTrustPoint_Inspector: _addTrustPoint_Inspector;
                break;
            case IdentityTypes.T_SMUGGLER:
                // Eject를 선택했을 시 보상, Pass를 선택했을 시 큰 금전적 보상과 큰 신뢰도 하락
                sessionData.playerMoney += _answer ? _addMoney_Smuggler : _addMoney;
                sessionData.slushFund += _answer ? _addMoney_Smuggler : 0;
                sessionData.trustPoint += _answer ? -_addTrustPoint_Smuggler : _addTrustPoint_Smuggler;
                break;
            default:
                Debug.LogWarning("알 수 없는 NPC 유형입니다.");
                break;
        }

        Debug.Log($"nowChar.isPass: {nowChar.isPass}, 선택한 정답: {_answer}");
        Debug.Log($"현재 자금: {sessionData.playerMoney}, 신뢰 점수: {sessionData.trustPoint}");
    }

    /* 스트레스 지수가 120에 도달 했을 시 NPC가 자발적으로 퇴장 */
    public void TriggerAngryMovement()
    {
        // NPC가 화났을 때 연출 재생 및 완료까지 대기
        StartCoroutine(PlayAngryAnimationAndReady());

        // 이번 NPC에 대해 Eject를 선택한 결과와 동일하게 처리
        CalculateTrustPoint(false);
    }

    /* NPC 화난 연출 완료 후 다음 NPC로 이동 준비 */
    private IEnumerator PlayAngryAnimationAndReady()
    {
        yield return StartCoroutine(PlayAngryAnimation());
        // 연출이 끝난 후 다음 NPC로 이동 준비
        ReadyNextNPC();
    }

    #region 애니메이션 연출
    /* NPC가 화가 나서 퇴장하는 애니메이션 코루틴 */
    public IEnumerator PlayAngryAnimation()
    {
        // NPC 퇴장 연출 동안 버튼 입력 차단
        gameUIController.BlockInput(true);
        VFXEvents.OnShakeScreen?.Invoke(0.3f, 40f);
        yield return new WaitForSeconds(1.0f);
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, 1.0f, -1.0f);
        yield return new WaitForSeconds(3.0f);
    }

    /* 결과 선택 시 도장 애니메이션 코루틴 */
    private IEnumerator StampAnimation(bool _answer)
    {
        // NPC 입장 연출 동안 버튼 입력 차단
        gameUIController.BlockInput(true);
        // UI를 더미 상태로 띄움
        UIManager.instance.ShowPopup(UIType.Permit);
        yield return new WaitForSeconds(1.0f);
        // 도장을 찍음
        VFXEvents.OnPlayStamp?.Invoke(_answer);
        yield return new WaitForSeconds(1.0f);
        // 팝업을 닫음
        UIManager.instance.ClosePopup();
        yield return new WaitForSeconds(0.5f);
        // 정답이 틀렸다면 화면 흔들기와 벌크헤드 효과 재생
        if(!_answer)
        {
            VFXEvents.OnShakeScreen?.Invoke(0.3f, 40f);
            VFXEvents.OnPlayBulkhead?.Invoke();
            yield return new WaitForSeconds(1.0f);
        }
        // NPC 퇴장 연출
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, 1.0f, 1f);
        yield return new WaitForSeconds(1.0f);
    }

    /* NPC 입장 애니메이션 */
    public IEnumerator NpcWalkInAnimation()
    {
        // NPC 입장 연출 동안 버튼 입력 차단
        gameUIController.BlockInput(true);
        // NPC 입장 연출 (화면 밖에서 들어오기 때문에 위치를 -600으로 시작)
        VFXEvents.OnNpcWalkOut?.Invoke(gameUIController.npcWindow, -600.0f, 1f);
        yield return new WaitForSeconds(2.0f);
        //Debug.Log("NPC 입장 애니메이션 완료");
        // NPC 입장 연출 후 버튼 입력 허용
        gameUIController.BlockInput(false);
    }

    /* NPC 교체 애니메이션: 기존 NPC 퇴장 + 새 NPC 입장 */
    private IEnumerator NpcReplaceAnimation()
    {
        yield return new WaitForSeconds(2.0f);
    }

    #endregion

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
        SceneController.instance.SettlementSceneLoad();
    }

    /* 게임 상태 변경 */
    public void ChangeGameState(GameState newState)
    {
        currentGameState = newState;
    }
}
