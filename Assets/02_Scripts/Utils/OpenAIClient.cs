/// <summary>
/// OpenAI를 사용해 HelpyAI와의 API 연결을 지원하는 스크립트입니다. 
/// 프롬프트 설정이나 플레이어 입력과 같은 입력 정보를 전송하고 출력을 받아 데이터를 정제하는 과정을 수행합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OpenAI;
using System.Threading.Tasks;

// AI 응답에서 감정 수치 변화에 대한 정보를 추출
[System.Serializable]
public class AIResponseData
{
    public string answer;
    public int stress_change;
}

public class OpenAIClient : MonoBehaviour
{    
    private OpenAIApi openAI;               // open AI와 소통하기 위한 클래스
    private float currentTemp = 0.3f;       // AI 대답의 복잡도

    private const float RESPONSE_TIMEOUT_SEC = 8.0f;  // 응답 타임아웃 시간 (초)
    private const int MAX_RETRY_COUNT = 5;            // 최대 재시도 횟수

    /* 동시 요청 방지 플래그 */
    public bool IsProcessing { get; private set; } = false;

    /* 채팅 기록: ChatMessage 형식으로 저장된 채팅 기록 */
    [SerializeField] private List<ChatMessage> chatMessage = new List<ChatMessage>();

    private void Awake()
    {
        openAI = new OpenAIApi();   // 클래스 객체 선언
    }

    /// 외부에서 호출하여 API 소통 관련 처리를 수행 할 public 메소드들 ///
    /* 프롬프트 세팅 후 응답 리턴 */
    public async Task<AIResponseData> SetSystemPrompt(string prompt)
    {
        // 이미 요청 처리 중이라면 중단
        if (IsProcessing)
        {
            Debug.LogWarning("[OpenAIClient] 이미 AI 요청이 처리 중입니다. 중복 요청을 무시합니다.");
            return null;
        }

        if(chatMessage.Count == 0)
        {
            chatMessage.Add(new ChatMessage { Role = "system", Content = prompt });
            return await ProcessAIResponse();
        }
        else
        {
            chatMessage[0] = new ChatMessage { Role = "system", Content = prompt };
            return null;   // 프롬프트만 업데이트 하는 경우엔 AI 응답이 필요 없으므로 null 반환
        }
    }

    /* 플레이어의 채팅을 받아 대화 기록에 추가하고 AI로부터 대답을 리턴 */
    public async Task<AIResponseData> SendMessage(string message)
    {
        // 이미 요청 처리 중이라면 중단
        if (IsProcessing)
        {
            Debug.LogWarning("[OpenAIClient] 이미 AI 요청이 처리 중입니다. 중복 요청을 무시합니다.");
            return null;
        }

        // 플레이어의 메세지 대화 기록에 추가
        chatMessage.Add(new ChatMessage { Role = "user", Content = message });
        // AI에게 플레이어의 채팅 내용 전송 및 응답 받기
        return await ProcessAIResponse();
    }

    /// 내부에서 API 소통 관련 처리를 수행 할 private 메소드들 ///
    /* 대화 기록 초기화 */
    public void ClearChatMessage()
    {
        chatMessage.Clear();
        IsProcessing = false;   // 초기화 시 처리 플래그도 리셋
    }

    /* AI의 응답을 처리 (응답 전송 및 답변 추출) - 타임아웃 시 자동 재시도 */
    private async Task<AIResponseData> ProcessAIResponse()
    {
        IsProcessing = true;

        try
        {
        for (int attempt = 1; attempt <= MAX_RETRY_COUNT; attempt++)
        {
            // AI에게 전문(대화 기록 하나의 string으로 변환) 전송 후 답장 받음
            string aiResponse = await SendMessageToAI();

            // 타임아웃으로 인해 빈 응답이 온 경우 재시도
            if (string.IsNullOrEmpty(aiResponse))
            {
                Debug.LogWarning($"[OpenAIManager] 응답 실패 (시도 {attempt}/{MAX_RETRY_COUNT}). 재시도합니다...");
                continue;
            }

            // 파싱하기 전에 원본 문자열을 로그로 출력하여 확인
            //Debug.Log($"[OpenAIManager] AI 원본 응답 (시도 {attempt}/{MAX_RETRY_COUNT}):\n{aiResponse}");

            try
            {
                // 강력하게 제어하기 위해 {} 사이의 내용만 잘라내어 추출
                int startIndex = aiResponse.IndexOf('{');
                int endIndex = aiResponse.LastIndexOf('}');

                if (startIndex != -1 && endIndex != -1 && endIndex > startIndex)
                {
                    string cleanJson = aiResponse.Substring(startIndex, endIndex - startIndex + 1);

                    // 받아온 JSON 문자열을 AIResponseData 객체로 변환
                    AIResponseData responseData = JsonUtility.FromJson<AIResponseData>(cleanJson);
                    
                    // 대화 기록에는 JSON이 아닌 대답 내용(answer)만 추가
                    chatMessage.Add(new ChatMessage { Role = "assistant", Content = responseData.answer });
                    
                    return responseData;
                }
                else
                {
                    Debug.LogWarning($"[OpenAIManager] JSON 파싱 실패 (시도 {attempt}/{MAX_RETRY_COUNT}). 재시도합니다...\n원본 응답: {aiResponse}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[OpenAIManager] JSON 파싱 오류 (시도 {attempt}/{MAX_RETRY_COUNT}). 재시도합니다.\n에러: {e.Message}");
            }
        }

        Debug.LogError($"[OpenAIManager] 최대 재시도 횟수({MAX_RETRY_COUNT}회)를 초과하여 응답을 받지 못했습니다.");
        return null;
        }
        finally
        {
            IsProcessing = false;   // 성공/실패 관계없이 반드시 플래그 해제
        }
    }

    /* AI에게 채팅 내용(str)을 입력하고 이에 대한 출력을 받아 반환 */
    private async Task<string> SendMessageToAI()
    {
        // 플레이어의 채팅을 message에 저장
        CreateChatCompletionRequest message = MakeMessage();
        // message를 서버에 전송한 입력에 대한 출력을 response에 저장
        CreateChatCompletionResponse response = await SendServerChat(message);

        // Response 객체의 문자열만 추출(역직렬화)하여 반환
        if (response.Choices != null && response.Choices.Count > 0)
        {
            return response.Choices[0].Message.Content;
        }
        // 에러시 빈 문자열 반환
        return string.Empty;
    }

    /* 플레이어의 입력을 직렬화 하여 전송 */
    private CreateChatCompletionRequest MakeMessage()
    {
        var request = new CreateChatCompletionRequest
        {
            Model = "helpy-pro",
            Messages = chatMessage,         // 전체 문맥 전송
            Temperature = currentTemp,           // 대답의 다양성
            ResponseFormat = new ResponseFormat 
            { 
                Type = ResponseType.JsonObject  // JSON 형식 강제
            }
        };
        return request;
    }

    /* 메세지를 API로 전송하는 메소드 (타임아웃 적용) */
    private async Task<CreateChatCompletionResponse> SendServerChat(CreateChatCompletionRequest rq)
    {
        using var cts = new System.Threading.CancellationTokenSource();

        try
        {
            Task<CreateChatCompletionResponse> apiTask = openAI.CreateChatCompletion(rq);
            Task timeoutTask = Task.Delay(System.TimeSpan.FromSeconds(RESPONSE_TIMEOUT_SEC), cts.Token);

            // API 응답과 타임아웃 중 먼저 완료되는 쪽을 대기
            Task completedTask = await Task.WhenAny(apiTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                // 타임아웃 발생: 진행 중인 API 호출의 결과는 무시
                Debug.LogWarning($"[OpenAIManager] {RESPONSE_TIMEOUT_SEC}초 내에 응답이 없어 타임아웃 처리합니다.");
                return default;
            }

            // 타임아웃 Task 취소 (정상 응답 받은 경우)
            cts.Cancel();
            return await apiTask;
        }
        catch (System.Exception e)
        {
            Debug.Log($"API 오류!: {e.Message}");
            return default;
        }
    }
}
