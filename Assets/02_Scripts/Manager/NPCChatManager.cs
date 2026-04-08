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
    // 프롬프트 SO 딕셔너리: PromptType을 키로, PromptText를 값으로 저장하여 필요할 때마다 유형에 맞는 프롬프트 텍스트를 쉽게 가져올 수 있도록 함
    [SerializeField] private Dictionary<PromptText, PromptType> promptSO = new Dictionary<PromptText, PromptType>();      

    public CharacterData profile;                   // 인물 정보
    public PromptType currentPromptType;            // 현재 프롬프트 유형
    NPCEmotionState currentEmotion;                 // 현재 감정 상태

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

        var promptList = Resources.LoadAll<PromptText>("Data/Prompt"); // Resources 폴더에서 PromptText SO 로드\
        //Debug.Log($"[NPCInteraction] Awake: {promptList.Length}개의 PromptText SO가 로드되었습니다.");
        for(int i=0 ; i<promptList.Length; i++)
        {
            promptSO.Add(promptList[i], promptList[i].promptType);
        }
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == "GameScene")
        {
            // 컴포넌트 참조 초기화
            openAIClient = FindFirstObjectByType<OpenAIClient>();
            chatUIManager = FindFirstObjectByType<ChatUIManager>();
            npcWindow = FindFirstObjectByType<NPCWindow>();

            // 플레이어 메세지 전송 이벤트 구독
            ChatUIManager.OnChatUpdated -= SendPlayerMessage;
            ChatUIManager.OnChatUpdated += SendPlayerMessage;
        }
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /* 첫 프롬프트 생성 및 전송 */
    public async void SendPrompt()
    {
        // 현재 NPC 데이터 업데이트
        profile = DataManager.instance.sessionData.nowNpcInfo;
        int nowNpcIdx = DataManager.instance.sessionData.nowNpcIdx;

        // 대화 내역 초기화
        if(DataManager.instance.sessionData.chatHistory != null)
            DataManager.instance.sessionData.chatHistory.Clear();

        openAIClient.ClearChatMessage(); // OpenAIClient의 대화 기록도 초기화

        // 감정 수치 초기화
        currentEmotion = new NPCEmotionState { stressThreshold = 0 };

        // AI의 응답을 받아 대화 기록에 추가
        var task = openAIClient.SetSystemPrompt(MakePrompt());
        Debug.Log($"[NPCInteraction] 프롬프트 전송: {MakePrompt()}");
        // 응답이 도착할 때까지 매 프레임 대기, 도착 후 콜백 로직을 실행
        StartCoroutine(WaitForResponseCoroutine(task, (response) => 
        {
            // 응답을 기다리는 동안 NPC가 다른 사람으로 바뀌었거나, 상태가 변경되었다면 해당 응답은 무시
            if (nowNpcIdx != DataManager.instance.sessionData.nowNpcIdx)
            {
                Debug.LogWarning("[NPCInteraction] 활성화된 NPC가 변경되어, 이전 NPC의 초기화 AI 응답을 무시합니다.");
                return;
            }

            if (response != null)
            {
                // 스트레스 변화 수치 반영
                currentEmotion.stressThreshold += response.stress_change;
                currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, 100);

                // 도착한 응답 텍스트를 대화 형식에 맞추어 세션 데이터에 추가
                DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response.answer });
                
                // 대화가 업데이트 되었기 때문에 이벤트 호출 (초기 상태엔 Normal)
                npcWindow.ChangeExpression(EmotionType.Normal);
                chatUIManager.UpdateChat(EmotionType.Normal);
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
        await openAIClient.SetSystemPrompt(MakePrompt());

        // 세션 데이터에 플레이어의 채팅 내용 추가
        DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "user", Content = message });

        // AI에게 플레이어의 채팅 내용 전송 및 응답 받기
        var task = openAIClient.SendMessage(message);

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
                // 스트레스 변화 수치 반영
                currentEmotion.stressThreshold += response.stress_change;
                currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, 100);

                // AI의 응답(텍스트)을 받아 대화 기록에 추가
                DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response.answer });

                // 대화가 업데이트 되었기 때문에 이벤트 호출
                npcWindow.ChangeExpression(currentEmotion.EmotionType);
                chatUIManager.UpdateChat(EmotionType.Normal);
            }
        }));
    }

    /* 프롬프트를 추합하여 하나의 프롬프트 생성 */
    private string MakePrompt()
    {
        // 현재 인물의 유형
        PromptType promptType = profile.isFake ? PromptType.Human : PromptType.Demon;
        // 해당 유형에 맞는 프롬프트 SO 가져오기
        PromptText prompt = promptSO.FirstOrDefault(x => x.Value == promptType).Key;
        
        // 프롬프트 생성
        string informationPrompt = MakeInfomationPrompt(prompt);      // 범용 정보
        string dailyInfoPrompt = MakeDailyInfoPrompt(prompt);         // 오늘의 정보
        string emotionPrompt = MakeEmotionPrompt(prompt);             // 감정 상태에 따른 정보

        return informationPrompt + "\n" + dailyInfoPrompt + "\n" + emotionPrompt;
    }

    /* 인물 정보에 관한 프롬프트 생성  */
    private string MakeInfomationPrompt(PromptText prompt)
    {
        if (prompt == null)
        {
            Debug.LogError("PromptText 데이터가 연결되지 않았습니다!");
            return string.Empty;
        }

        StringBuilder sb = new StringBuilder();
        // 고정 대화 규칙 프롬프트
        sb.AppendLine(prompt.chatRulePrompt);
        // 고정 대화 규칙 프롬프트
        sb.AppendLine(prompt.responseRulePrompt);

        // NPC 정보 양식 템플릿 텍스트 가져오기
        string rawTemplate = prompt.npcInfoFormat;

        // Replace()를 사용해 템플릿 안의 {태그}들을 실제 프로필 값으로 치환
        string processedInfo = rawTemplate
            .Replace("{Name}", profile.name)
            .Replace("{Race}", profile.race)
            .Replace("{Position}", profile.position)
            .Replace("{Purpose}", profile.purpose)
            .Replace("{IsFake}", profile.isFake ? "True" : "False");

        // 치환이 완료된 완성본 텍스트를 추가
        sb.AppendLine(processedInfo);

        return sb.ToString();
    }

    /* 일차마다 바뀌는 정보에 대한 프롬프트 생성 */
    private string MakeDailyInfoPrompt(PromptText prompt)
    {
        if (prompt == null)
        {
            Debug.LogError("PromptText 데이터가 연결되지 않았습니다!");
            return string.Empty;
        }

        // 일차에 따라 메모지 내용 가져옴
        List<MemoData> memoDataList = DataManager.instance.staticData.memoDataList;
        // 오늘 일자
        int todayDate = DataManager.instance.sessionData.DayState;

        // 가져온 메모지 내용을 프롬프트에 추가
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"{prompt.dailyInfoNoticePrompt}");

        int i = 1;
        // 오늘 일자에 해당하는 메모지 내용 추가
        foreach (var memo in memoDataList)
        {
            if (memo.dayObtained == todayDate && memo.isPrompt)
            {
                sb.AppendLine($"{i}. {memo.memoContent}");
                i++;
            }
        }
        return sb.ToString();
    }

    /* 감정 상태에 관한 프롬프트 생성  */
    private string MakeEmotionPrompt(PromptText prompt)
    {
        if (prompt == null)
        {
            Debug.LogError("PromptText 데이터가 연결되지 않았습니다!");
            return string.Empty;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<능력치>");

        #region 지능 상태
        // 지능 수치(Enum)에 일치하는 prompt 적용 
        string intelligenceText = "지능 상태를 알 수 없음."; // 기본값
        foreach (var stat in prompt.intelligencePrompts)
        {
            // Enum 값이 일치하는 항목을 찾음
            if (profile.intelligence == stat.level)
            {
                intelligenceText = stat.promptText;
                break; // 조건을 만족하는 항목을 찾으면 반복문 종료
            }
        }
        sb.AppendLine($"지능:{intelligenceText}");
        #endregion

        #region 압박감 상태
        float stressRatio = 0f; // 비율을 저장할 float 변수 초기화
        // 나누는 값이 0이 아닌지 확인
        if (currentEmotion.stressThreshold > 0)
            // 정수 값을 float으로 형변환하여 소수점 계산 수행
            stressRatio = (currentEmotion.stressThreshold / (float)profile.maxStress) * 100; // 비율을 백분율로 변환

        Debug.Log($"[NPCInteraction] 현재 스트레스 수치: {profile.maxStress}, 스트레스 임계값: {currentEmotion.stressThreshold}, 스트레스 비율: {stressRatio}%");
        
        // 압박감 비율에 따른 prompt 적용 (높은 비율부터 검사)
        string stressText = "압박감 상태를 알 수 없음."; // 기본값
        foreach (var stat in prompt.stressPrompts)
        {
            if (stressRatio >= stat.threshold)
            {
                stressText = stat.promptText;
                currentEmotion.EmotionType = stat.emotionType;
                break; // 조건을 만족하는 가장 높은 비율을 찾으면 반복문 종료
            }
        }
        sb.AppendLine($"압박감:{stressText}");
        #endregion

        return sb.ToString();
    }

    // 현재 NPC의 스트레스 수치를 변화 시키는 메소드
    public void IncreaseStressThreshold(int amount)
    {
        // currentEmotion이 초기화 되지 않은 경우에 대한 방어코드
        if (currentEmotion == null)
            currentEmotion = new NPCEmotionState { stressThreshold = 0 };

        currentEmotion.stressThreshold += amount;

        // 0~100 범위로 값을 제한
        currentEmotion.stressThreshold = Mathf.Clamp(currentEmotion.stressThreshold, 0, 100);

        // 감정 변화 이벤트도 호출
        currentEmotion.OnEmotionChanged?.Invoke();
    }
}

// 게임 내에서 변하는 값들에 대한 구조체
[System.Serializable]
public class NPCEmotionState
{
    [Range(0, 100)] public int stressThreshold;     // 스트레스 수치
    public EmotionType EmotionType;                 // 감정 상태

    // 값이 변할 때마다 호출할 이벤트
    public System.Action OnEmotionChanged;
}