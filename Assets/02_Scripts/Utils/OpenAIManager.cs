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

public class OpenAIManager : MonoBehaviour
{    
    private OpenAIApi openAI;       // open AI와 소통하기 위한 클래스
    private float currentTemp = 0.7f;

    private void OnEnable()
    {
        // 채팅 기록 클리어 이벤트 구독
        GameManager.instance.OnNPCChanged += ClearChatMeassage;
    }

    private void OnDisable()
    {
        // 채팅 기록 클리어 이벤트 구독 해제
        GameManager.instance.OnNPCChanged -= ClearChatMeassage;
    }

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
        // 플레이어의 메세지 대화 기록에 추가
        chatMessage.Add(new ChatMessage { Role = "user", Content = message });
        // AI에게 플레이어의 채팅 내용 전송 및 응답 받기
        return await ProcessAIResponse();
    }

    /// 내부에서 API 소통 관련 처리를 수행 할 private 메소드들 ///
    /* 프롬프트 업데이트 및 대화 기록에 적재 */
    private void ClearChatMeassage()
    {
        chatMessage.Clear();
    }

    /* AI의 응답을 처리 (응답 전송 및 답변 추출) */
    private async Task<AIResponseData> ProcessAIResponse()
    {
        // AI에게 전문(대화 기록 하나의 string으로 변환) 전송 후 답장 받음
        string aiResponse = await SendMessageToAI();

        // 파싱하기 전에 원본 문자열을 로그로 출력하여 확인
        Debug.Log($"[OpenAIManager] AI 원본 응답:\n{aiResponse}");

        if(!string.IsNullOrEmpty(aiResponse))
        {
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
                    Debug.LogError($"[OpenAIManager] 응답에서 JSON 데이터(중괄호)를 찾을 수 없습니다.\n원본 응답: {aiResponse}");
                    return null;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"JSON 파싱 오류! AI의 응답이 올바르지 않습니다.\n에러: {e.Message}\n원본 응답: {aiResponse}");
                return null;
            }
        }

        return null;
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

    /* 메세지를 API로 전송하는 메소드 */
    private async Task<CreateChatCompletionResponse> SendServerChat(CreateChatCompletionRequest rq)
    {
        try
        {
            return await openAI.CreateChatCompletion(rq);
        }
        catch (System.Exception e)
        {
            Debug.Log($"API키 오류!: {e.Message}");
            return default;
        }
    }
}
