/// <summary>
/// OpenAI를 사용해 HelpyAI와의 API 연결을 지원하는 스크립트입니다. 
/// 프롬프트 설정이나 플레이어 입력과 같은 입력 정보를 전송하고 출력을 받아 데이터를 정제하는 과정을 수행합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OpenAI;
using System.Threading.Tasks;

public class OpenAIManager : MonoBehaviour
{    
    private OpenAIApi openAI;       // open AI와 소통하기 위한 클래스
    private float currentTemp = 0.7f;

    /* 채팅 기록 */
    [SerializeField] private List<ChatMessage> playerChatHistory = new List<ChatMessage>();

    private void Awake()
    {
        openAI = new OpenAIApi();   // 클래스 객체 선언
    }

    /* 프롬프트 세팅 */
    public async Task<string> SetSystemPrompt(CharacterData _char)
    {
        // 기존 기록 초기화
        playerChatHistory.Clear();

        // 프롬프트 문자열 생성
        string prompt = $"explan/회사에 들어가기 위해 입구의 경비와 면담하는 상황을 연기.한마디씩 출력.60자 이내로.사고 과정(thought)은 절대 출력하지 말고 오직 NPC의 최종 대사만 한국어로 출력할 것.|npc infomation/이름:{_char.idCard.name}|종족:{_char.idCard.race}|직책:{_char.idCard.position}|출입목적:{_char.idCard.purpose}|성격:{_char.personality}";
        // 프롬프트 추가
        playerChatHistory.Add(new ChatMessage { Role = "system", Content = prompt });

        // AI에게 전문(대화 기록 하나의 string으로 변환) 전송 후 답장 받음
        string aiResponse = await SendMessage();

        // 답장이 존재 한다면 대답을 받아 history에 추가
        if(!string.IsNullOrEmpty(aiResponse))
        {
            playerChatHistory.Add(new ChatMessage { Role = "assistant", Content = aiResponse });
            Debug.Log($"[History Updated] 리스트에 AI 답변이 추가되었습니다: {aiResponse}");
        }
        return aiResponse;
    }

    /* 플레이어의 채팅이 담긴 List를 받아 이를 추출하고 AI로부터 대답을 받는다 */
    public async Task<string> GetPlayerMessage(string message)
    {
        // 플레이어의 메세지 대화 기록에 추가
        playerChatHistory.Add(new ChatMessage { Role = "user", Content = message });

        // AI에게 전문 전송 후 답장 받음
        string aiResponse = await SendMessage();

        // 답장이 존재 한다면 대답을 받아 history에 추가
        if(!string.IsNullOrEmpty(aiResponse))
        {
            playerChatHistory.Add(new ChatMessage { Role = "assistant", Content = aiResponse });
            Debug.Log($"[History Updated] 리스트에 AI 답변이 추가되었습니다: {aiResponse}");
        }
        return aiResponse;
    }

    /* AI에게 채팅 내용(str)을 입력하고 이에 대한 출력을 받아 반환 */
    private async Task<string> SendMessage()
    {
        if(playerChatHistory.Count > 0)
            Debug.Log($"[Send Message] Player: {playerChatHistory[playerChatHistory.Count - 1].Content}");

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
        return new CreateChatCompletionRequest
        {
            Model = "helpy-pro",
            Messages = playerChatHistory, // 전체 문맥 전송
            Temperature = currentTemp     // 대답의 다양성
        };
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
