/// <summary>
/// NPC와의 상호작용 로직 및 NPC의 행동 패턴을 제어하는 스크립트입니다.
/// 초기 프롬프트를 설정하고 OpenAIClient로 부터 NPC의 응답을 받아 대화 기록에 추가 및 관리합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;        
using UnityEngine;
using System.Text;
using UnityEngine.SceneManagement;

public class NPCChatManager : MonoBehaviour
{
    /* 인스턴스화 */
    private static NPCChatManager _instance;
    public static NPCChatManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<NPCChatManager>();
            }
            return _instance;
        }
    }

    [Header("Components")]
    [SerializeField] private OpenAIClient openAIClient;
    [SerializeField] private ChatUIManager chatUIManager;
    [SerializeField] private NPCWindow npcWindow;

    [Header("Prompt Data")]
    [SerializeField] private CommonPrompt commonPrompt;
    [SerializeField] private List<NpcTypePrompt> npcTypePrompts = new List<NpcTypePrompt>();
    [SerializeField] private List<RacePrompt> racePrompts = new List<RacePrompt>();
    [SerializeField] private List<DailyMemoPrompt> dailyMemoPrompts = new List<DailyMemoPrompt>();

    [Header("프롬프트 파일 경로")]
    [SerializeField] private string commonPromptFilePath;
    [SerializeField] private string npcTypePromptFilePath;
    [SerializeField] private string racePromptFilePath;
    [SerializeField] private string dailyMemoPromptPath;

    public CharacterData profile;                   // 인물 정보
    NPCEmotionState currentEmotion;                 // 현재 감정 상태
    private bool isUseTruthItem = false;             // 진실 요구 아이템 사용 여부
    private const int MAX_STRESS = 200;                   // 최대 스트레스 수치 (예시값, 필요에 따라 조정)
    private const int STRESS_PER_TURN = 5;                 // 매 대화 턴마다 시스템이 강제 부여하는 스트레스 증가량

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

        // 문자열 공백 제거 및 파일 확장자(.asset) 제거 처리
        commonPromptFilePath = commonPromptFilePath?.Trim().Replace(".asset", "");
        npcTypePromptFilePath = npcTypePromptFilePath?.Trim();
        racePromptFilePath = racePromptFilePath?.Trim();
        dailyMemoPromptPath = dailyMemoPromptPath?.Trim();

        // 프롬프트 로드
        commonPrompt = Resources.Load<CommonPrompt>(commonPromptFilePath);
        npcTypePrompts = Resources.LoadAll<NpcTypePrompt>(npcTypePromptFilePath).ToList();
        racePrompts = Resources.LoadAll<RacePrompt>(racePromptFilePath).ToList();
        dailyMemoPrompts = Resources.LoadAll<DailyMemoPrompt>(dailyMemoPromptPath).ToList();

        //Debug.Log($"[NPCChatManager] 프롬프트 로드 완료: Common({commonPrompt != null}), Type({npcTypePrompts.Count}), Race({racePrompts.Count})");
    }

    private void OnEnable()
    {
        if (_instance != this) return; // 파괴될 예정인 중복 인스턴스면 이벤트 등록 금지
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (_instance != this) return; // 방어 코드

        if(scene.name == "GameScene")
        {
            // 컴포넌트 참조 초기화
            AddComponentReferences();

            // 플레이어 메세지 전송 이벤트 구독
            ChatUIManager.OnChatUpdated -= SendPlayerMessage;
            ChatUIManager.OnChatUpdated += SendPlayerMessage;
        }
    }

    private void OnDisable()
    {
        if (_instance != this) return; 
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        ChatUIManager.OnChatUpdated -= SendPlayerMessage;
    }

    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        ChatUIManager.OnChatUpdated -= SendPlayerMessage;
    }

    private void AddComponentReferences()
    {
        if (openAIClient == null) openAIClient = FindFirstObjectByType<OpenAIClient>();
        if (chatUIManager == null) chatUIManager = FindFirstObjectByType<ChatUIManager>();
        if (npcWindow == null) npcWindow = FindFirstObjectByType<NPCWindow>();
    }

    /* 첫 프롬프트 생성 및 전송 */
    public async void SendPrompt()
    {
        // 씬 전환 시 참조가 깨질 수 있으므로 다시 확인
        AddComponentReferences();

        // 현재 NPC 데이터 업데이트
        profile = DataManager.instance.sessionData.nowNpcInfo;
        int nowNpcIdx = DataManager.instance.sessionData.nowNpcIdx;

        if (profile == null) return;

        // 대화 내역 초기화
        if(DataManager.instance.sessionData.chatHistory != null)
            DataManager.instance.sessionData.chatHistory.Clear();

        openAIClient.ClearChatMessage(); 

        // 감정 수치 초기화
        currentEmotion = new NPCEmotionState { stressThreshold = 0 };

        // AI의 응답을 받아 대화 기록에 추가
        var task = openAIClient.SetSystemPrompt(MakePrompt());
        
        // 응답 대기 중임을 표시 (애니메이션 등)
        chatUIManager.SetIsWaiting(true);

        // 응답이 도착할 때까지 매 프레임 대기
        StartCoroutine(WaitForResponseCoroutine(task, (response) => 
        {
            // 응답을 기다리는 동안 NPC가 변경되었다면 무시
            if (nowNpcIdx != DataManager.instance.sessionData.nowNpcIdx)
            {
                Debug.LogWarning("[NPCInteraction] 활성화된 NPC가 변경되어 AI 응답을 무시합니다.");
                return;
            }

            if (response != null)
            {
                // 스트레스 변화 수치 반영
                currentEmotion.stressThreshold += response.stress_change;
                currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, MAX_STRESS);
                
                // 감정 상태 즉시 업데이트
                UpdateEmotionType();

                // 대화 기록에 추가
                DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response.answer });
                
                // UI 업데이트
                npcWindow.ChangeExpression(EmotionType.Normal);
                npcWindow.TriggerTalkReaction();
                chatUIManager.UpdateChat();

                // 진실을 말하는 아이템 효과를 한 번만 적용하기 위해 리셋
                isUseTruthItem = false;
                
            }
            else
            {
                chatUIManager.SetIsWaiting(false);
            }
        }));
    }

    /* AI의 응답값(Task)을 코루틴으로 기다리는 메서드 */
    private IEnumerator WaitForResponseCoroutine(System.Threading.Tasks.Task<AIResponseData> responseTask, System.Action<AIResponseData> onResponseReceived)
    {
        // Task가 완료될 때까지 매 프레임 대기
        yield return new WaitUntil(() => responseTask.IsCompleted);

        // 에러 없이 성공적으로 완료되었다면
        if (responseTask.Exception == null)
            // 결과 반환으로 전달
            onResponseReceived?.Invoke(responseTask.Result);
        else
            Debug.LogError($"[NPCInteraction] AI 응답 중 오류 발생: {responseTask.Exception.InnerException}");
    }

    /* 플레이어의 채팅 내용을 받아 AI에게 전송 */
    public async void SendPlayerMessage(string message)
    {
        // 초기화 및 필수 레퍼런스들 Null 검사
        AddComponentReferences();

        if (openAIClient == null)
        {
            Debug.LogError("[NPCChatManager] openAIClient가 null입니다.");
            return;
        }

        if (DataManager.instance == null || DataManager.instance.sessionData == null)
        {
            Debug.LogError("[NPCChatManager] DataManager or sessionData가 null입니다.");
            return;
        }
        // 대화 기록이 null인 경우 초기화
        if (DataManager.instance.sessionData.chatHistory == null)
            DataManager.instance.sessionData.chatHistory = new List<Message>();

        // 이전 AI 요청이 아직 완료되지 않았다면 무시
        if (openAIClient.IsProcessing)
        {
            Debug.LogWarning("[NPCChatManager] AI가 이미 응답 중입니다. 대화가 완료된 후 다시 시도해주세요.");
            return;
        }

        try
        {
            await openAIClient.SetSystemPrompt(MakePrompt());

            // 세션 데이터에 플레이어의 채팅 내용 추가
            DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "user", Content = message });

            // AI에게 플레이어의 채팅 내용 전송 및 응답 받기
            var task = openAIClient.SendMessage(message);

            if (task == null)
            {
                Debug.LogError("[NPCChatManager] openAIClient.SendMessage returned null task. Aborting.");
                return;
            }

            StartCoroutine(WaitForResponseCoroutine(task, (response) =>
            {
                // 응답을 기다리는 동안 NPC가 다른 사람으로 바뀌었거나 상태가 바뀌었다면 무시
                if (profile != DataManager.instance.sessionData.nowNpcInfo)
                {
                    Debug.LogWarning("[NPCInteraction] 게임 상태나 NPC가 변경되어, 이전 대화 상태의 응답을 무시합니다.");
                    return;
                }

                if (response != null)
                {
                    // 스트레스 변화 수치 반영: AI 반환값 + 시스템 강제 증가(매 턴 +5)
                    int aiStress = response.stress_change;
                    int totalChange = aiStress + STRESS_PER_TURN;
                    currentEmotion.stressThreshold += totalChange;
                    currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, MAX_STRESS);
                    Debug.Log($"[NPCChatManager] 스트레스 변화: AI({aiStress}) + 시스템(+{STRESS_PER_TURN}) = +{totalChange}, 현재 스트레스: {currentEmotion.stressThreshold}");

                    // 감정 상태 즉시 업데이트
                    UpdateEmotionType();

                    // AI의 응답(텍스트)을 받아 대화 기록에 추가
                    DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response.answer });

                     // 대화가 업데이트 되었기 때문에 이벤트 호출
                    npcWindow?.ChangeExpression(currentEmotion.EmotionType);
                    npcWindow?.TriggerTalkReaction();
                    chatUIManager?.UpdateChat();

                    // 진실을 말하는 아이템 효과를 한 번만 적용하기 위해 리셋
                    isUseTruthItem = false;
                }
            }));
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NPCChatManager] 예외 발생: {ex}");
        }
    }

    #region 프롬프트 생성 메서드
    /* 프롬프트를 추합하여 하나의 프롬프트 생성 */
    private string MakePrompt()
    {
        if (commonPrompt == null)
        {
            Debug.LogError("[NPCChatManager] CommonPrompt가 로드되지 않았습니다!");
            return string.Empty;
        }

        // 프롬프트 생성 (범용 규칙-> 기본 정보 -> 타입 정보 -> 종족 정보 -> 오늘의 정보 -> 감정 상태 정보 순)
        string informationPrompt = MakeInfomationPrompt();      // 범용 정보 (Common)
        string basicInfoPrompt = MakeBasicInfoPrompt();         // NPC 기본 텍스트 정보
        string npcTypeInfoPrompt = MakeNpcTypePrompt();         // NPC 타입 정보
        string raceInfoPrompt = MakeRaceInfoPrompt();           // 종족 규칙 및 정보
        string dailyInfoPrompt = MakeDailyInfoPrompt();         // 오늘의 정보 (Daily Rule)
        string emotionPrompt = MakeEmotionPrompt();             // 감정 상태에 따른 정보 (Intelligence + Stress)

        //Debug.Log($"[NPCChatManager] NPC 정보 프롬프트: {basicInfoPrompt}");

        // 
        string finalPrompt = informationPrompt + "\n" + 
                        basicInfoPrompt + "\n" + 
                        npcTypeInfoPrompt + "\n" + 
                        raceInfoPrompt + "\n" + 
                        dailyInfoPrompt + "\n" + 
                        emotionPrompt;
        // 진실을 말하는 아이템 효과가 발동된 경우, 프롬프트 최 하단에 반드시 진실을 말하라는 문구 추가
        finalPrompt += isUseTruthItem ? MakeTruthPrompt() : string.Empty;

        Debug.Log($"[NPCChatManager] <생성된 NPC 프롬프트>\n" +
                  $"NPC 기본 정보: {basicInfoPrompt}\n" + 
                  $"오늘의 정보: {dailyInfoPrompt}\n" +
                  $"확정 진실 발언: {isUseTruthItem}\n" +
                  $"--- 최종 통합 프롬프트 ---\n{finalPrompt}");

#if UNITY_EDITOR
        // 유니티 콘솔에서 텍스트가 잘리는 현상을 방지하기 위해 텍스트 파일로 전체 프롬프트 저장
        try
        {
            string logPath = UnityEngine.Application.dataPath + "/PromptDebugLog.txt";
            System.IO.File.WriteAllText(logPath, finalPrompt);
            Debug.Log($"[NPCChatManager] 전체 프롬프트가 파일로 저장되었습니다: {logPath} (Assets 폴더 내)");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[NPCChatManager] 프롬프트 파일 저장 실패: {e.Message}");
        }
#endif

        return finalPrompt;
    }

    /* 공통 규칙과 타입 정보에 관한 프롬프트 생성 */
    private string MakeInfomationPrompt()
    {
        StringBuilder sb = new StringBuilder();
        
        // 1. 공통 규칙 추가
        sb.AppendLine(commonPrompt.chatRulePrompt);
        sb.AppendLine(commonPrompt.responseRulePrompt);

        return sb.ToString();
    }

    /* NPC 타입 정보에 따른 프롬프트 생성 */
    private string MakeNpcTypePrompt()
    {
        StringBuilder sb = new StringBuilder();

        // NPC 타입 정보 추가
        NpcTypePrompt typePrompt = npcTypePrompts.FirstOrDefault(x => x.promptType == profile.npcType);
        if (typePrompt != null)
        {
            sb.AppendLine(ProcessTags(typePrompt.specialGuardrails));
        }
        else
        {
            Debug.LogWarning($"[NPCChatManager] {profile.npcType} 타입에 해당하는 NpcTypePrompt를 찾지 못했습니다.");
        }
        return sb.ToString();
    }

    /* NPC의 기본적인 정보를 정의하는 프롬프트 생성 */
    private string MakeBasicInfoPrompt()
    {
        // 기본 정보 부재 유형일 경우 정보를 아예 제거 (단, 스트레스 지수는 유지)
        if (profile.knowledgeType == KnowledgeType.MissingBasicInfo || 
            profile.knowledgeType == KnowledgeType.CompleteFake)
        {
            StringBuilder emptySb = new StringBuilder();
            emptySb.AppendLine("<NPC 기본 정보>");
            emptySb.AppendLine("현재 자신의 기본적인 신상 정보(이름, 직책 등)가 기억나지 않는 상태입니다.");
            emptySb.AppendLine("⚠️주의: 부족한 신상 정보(이름, 목적 등)를 지어낼 때 [오늘의 특이사항(가짜 공지)]의 내용은 절대로 사용하지 마십시오.");
            emptySb.AppendLine("대신 **마왕물산 사업 영역 (Business Scope)**의 **주요 부서 및 업무** 부문을 인용하여 세계관에 맞게 직접 이름과 출입 목적(업무)을 창조하여 답변하십시오.");
            emptySb.AppendLine($"현재 스트레스 지수: {currentEmotion.stressThreshold}");
            string emptyMode = GetStressModeTag(currentEmotion.stressThreshold);
            emptySb.AppendLine($"▶ 현재 활성 모드: [{emptyMode}]");
            emptySb.AppendLine($"⚠️ [STRESS LEVEL ENGINE]의 [{emptyMode}] 모드에 정의된 발화 패턴을 반드시 따르십시오. 이전 모드의 발화 패턴은 즉시 폐기합니다.");
            return emptySb.ToString();
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<NPC 기본 정보>");
        sb.AppendLine($"이름: {profile.DisplayName}");
        sb.AppendLine($"종족: {profile.DisplayRace}");
        sb.AppendLine($"직책/지위: {profile.DisplayPosition}");
        sb.AppendLine($"출입 목적: {profile.DisplayPurpose}");
        sb.AppendLine($"현재 스트레스 지수: {currentEmotion.stressThreshold}");
        string mode = GetStressModeTag(currentEmotion.stressThreshold);
        sb.AppendLine($"▶ 현재 활성 모드: [{mode}]");
        sb.AppendLine($"⚠️ [STRESS LEVEL ENGINE]의 [{mode}] 모드에 정의된 발화 패턴을 반드시 따르십시오. 이전 모드의 발화 패턴은 즉시 폐기합니다.");
        
        return sb.ToString();
    }

    /* 종족별 특징 및 정보에 관한 프롬프트 생성 */
    private string MakeRaceInfoPrompt()
    {
        StringBuilder sb = new StringBuilder();
        
        RacePrompt racePrompt = racePrompts.FirstOrDefault(x => x.raceType == profile.raceType);
        if (racePrompt != null)
        {
            sb.AppendLine(ProcessTags(racePrompt.generalInfoFormat));
            string raceInfo = profile.isPass ? racePrompt.npcInfoFormat : racePrompt.fakeNpcInfoFormat;
            sb.AppendLine(ProcessTags(raceInfo));
        }
        else
        {
            Debug.LogWarning($"[NPCChatManager] {profile.raceType} 종족에 해당하는 RacePrompt를 찾지 못했습니다.");
        }

        return sb.ToString();
    }

    /* 태그 치환 처리 */
    private string ProcessTags(string template)
    {
        if (string.IsNullOrEmpty(template)) return string.Empty;

        return template
            .Replace("{Name}", profile.DisplayName)
            .Replace("{Race}", profile.DisplayRace)
            .Replace("{Position}", profile.DisplayPosition)
            .Replace("{Purpose}", profile.DisplayPurpose)
            .Replace("{IsFake}", profile.isPass ? "True" : "False")
            .Replace("{Stress}", currentEmotion.stressThreshold.ToString());
    }

    /* 일차마다 바뀌는 정보에 대한 프롬프트 생성 */
    private string MakeDailyInfoPrompt()
    {
        // 오늘 일자
        int todayDate = DataManager.instance.sessionData.DayState;

        // 오늘 일자에 맞는 DailyMemoPrompt 로드
        string memoName = $"{todayDate:D2}_Memo";
        DailyMemoPrompt dailyMemoPrompt = Resources.Load<DailyMemoPrompt>($"Data/Prompt/Memo/{memoName}");

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(commonPrompt.dailyInfoNoticePrompt);

        if (dailyMemoPrompt != null)
        {
            sb.AppendLine(dailyMemoPrompt.memoDescription);
            
            // 지식 유형에 따라 실제 정보와 가짜 정보를 선택
            bool useRealInfo = (profile.knowledgeType == KnowledgeType.PerfectTruth || 
                               profile.knowledgeType == KnowledgeType.MissingBasicInfo);
                               
            string memoContent = useRealInfo ? dailyMemoPrompt.realMemoContent : dailyMemoPrompt.fakeMemoContent;
            sb.AppendLine(memoContent);
        }
        else
        {
            Debug.LogWarning($"[NPCChatManager] Data/Prompt/Memo/{memoName} 경로의 메모 프롬프트를 찾을 수 없습니다.");
        }

        return sb.ToString();
    }

    /* 감정 상태에 관한 프롬프트 생성  */
    private string MakeEmotionPrompt()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<능력치>");

        #region 지능 상태
        string intelligenceText = "지능 상태를 알 수 없음."; 
        foreach (var stat in commonPrompt.intelligencePrompts)
        {
            if (profile.intelligence == stat.level)
            {
                intelligenceText = stat.promptText;
                break; 
            }
        }
        sb.AppendLine($"지능:{intelligenceText}");
        #endregion

        #region 압박감 상태
        // 절대값 기준 스트레스 수치 사용 (비율이 아닌 실제 값으로 비교)
        float stressValue = currentEmotion.stressThreshold;

        string stressText = "압박감 상태를 알 수 없음."; 
        foreach (var stat in commonPrompt.stressPrompts)
        {
            if (stressValue >= stat.threshold)
            {
                stressText = stat.promptText;
                break; 
            }
        }
        sb.AppendLine($"압박감:{stressText}");
        #endregion

        return sb.ToString();
    }

    /* 아이템 효과에 의해 진실 출력을 요구하는 프롬프트 생성 */
    private string MakeTruthPrompt()
    {
        if (commonPrompt == null)
        {
            Debug.LogWarning("[NPCChatManager] CommonPrompt가 로드되지 않아 진실을 말하는 아이템 효과를 적용할 수 없습니다.");
            return string.Empty;
        }

        string truthPrompt = "\n[TruthItem] On";
        
        return truthPrompt;
    }

    // 진실을 말하는 아이템 효과 발동 후, 규칙이 포함 된 프롬프트 추가
    public void SetNextResponseMustBeTruth()
    {
        //Debug.Log($"[NPCChatManager] 진실을 말하는 아이템 효과가 발동되어, 다음 응답은 반드시 진실을 말해야 합니다.");
        isUseTruthItem = true;
    }
    
    // 현재 NPC의 스트레스 수치를 변화 시키는 메소드
    public void IncreaseStressThreshold(int amount)
    {
        // currentEmotion이 초기화 되지 않은 경우에 대한 방어코드
        if (currentEmotion == null)
            currentEmotion = new NPCEmotionState { stressThreshold = 0 };

        currentEmotion.stressThreshold += amount;

        // 0~MAX_STRESS 범위로 값을 제한
        currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, MAX_STRESS);

        // 감정 상태 업데이트 및 이벤트 호출
        UpdateEmotionType();
    }
    #endregion

    /// <summary>
    /// 현재 스트레스 수치에 따른 발화 엔진 모드 이름을 반환합니다.
    /// 종족 프롬프트의 [STRESS LEVEL ENGINE] 섹션에서 정의된 모드명과 1:1 매칭됩니다.
    /// </summary>
    private string GetStressModeTag(int stress)
    {
        if (stress >= 90) return "CRITICAL";
        if (stress >= 70) return "ANGRY";
        if (stress >= 50) return "FLUSTERED";
        return "NORMAL";
    }

    /* 감정 상태를 갱신하는 메서드 */
    private void UpdateEmotionType()
    {
        if (profile == null || commonPrompt == null || currentEmotion == null) return;

        // 절대값 기준 스트레스 수치 사용: commonPrompt의 threshold는 이제 절대값으로 해석됩니다.
        float stressValue = currentEmotion.stressThreshold;

        foreach (var stat in commonPrompt.stressPrompts)
        {
            if (stressValue >= stat.threshold)
            {
                currentEmotion.EmotionType = stat.emotionType;
                break;
            }
        }

        // 감정 변화 이벤트 호출
        currentEmotion.OnEmotionChanged?.Invoke();

        if (currentEmotion.stressThreshold >= 100)
            GameManager.instance?.TriggerAngryMovement();

    }
}

// 게임 내에서 변하는 값들에 대한 구조체
[System.Serializable]
public class NPCEmotionState
{
    [Range(0, 120)] public int stressThreshold;     // 스트레스 수치
    public EmotionType EmotionType;                 // 감정 상태

    // 값이 변할 때마다 호출할 이벤트
    public System.Action OnEmotionChanged;
}
