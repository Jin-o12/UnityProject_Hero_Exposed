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

    private async void Start()
    {
        openAI = new OpenAIApi();   // 클래스 객체 선언
    }

    public async Task<string> GetPlayerMessage(List<string> history)
    {
        // 플레이어가 입력한 채팅(가장 마지막 문자열)을 가져옴
        string playerChat = history[^1];

        // AI에게 전문 전송 후 답장 받음
        string aiResponse = await SendMessage(playerChat);

        // 답장이 존재 한다면 대답을 받아 history에 추가
        if(!string.IsNullOrEmpty(aiResponse))
        {
            history.Add(aiResponse);
            Debug.Log($"[History Updated] 리스트에 AI 답변이 추가되었습니다: {aiResponse}");
        }

        return aiResponse;
    }

    private async Task<string> SendMessage(string str)
    {
        Debug.Log($"[Send Message] Player: {str}");

        // 플레이어의 채팅을 message에 저장
        CreateChatCompletionRequest message = MakeMessage(str);
        // message를 서버에 전송한 입력에 대한 출력을 response에 저장
        CreateChatCompletionResponse response = await SendServerChat(message);

        // Response 객체의 문자열만 추출하여 반환
        if (response.Choices != null && response.Choices != null && response.Choices.Count > 0)
        {
            return response.Choices[0].Message.Content;
        }
        // 에러시 빈 문자열 반환
        return string.Empty;
    }

    private CreateChatCompletionRequest MakeMessage(string str)
    {
        return new CreateChatCompletionRequest
        {
            Model = "helpy-pro",
            Messages = new List<ChatMessage>
            {
                new ChatMessage
                {
                    Role = "user",
                    Content = str
                }
            },
            Temperature = 1.0f          // 개방성: 대답의 다향성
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


    // // ///////////////////////
    // private async Task VailedKey()
    // {
    //     Debug.Log("키 점검 실행");

    //     // 확인용 핑 생성
    //     CreateChatCompletionRequest request = MakePing();
    //     // 서버에 핑 전송
    //     await TryPingServer(request);

    //     // 서버에 보낼 메세지 생성
    //     CreateChatCompletionRequest message = MakeTextChat();
    //     // 만든 메세지를 서버에 전송
    //     CreateChatCompletionResponse response = await SendServerChat(message);

    //     Debug.Log(response.Choices[0].Message.Content);
    // }

    // private CreateChatCompletionRequest MakePing()
    // {
    //     return new CreateChatCompletionRequest
    //     {
    //         Model = "helpy-pro",
    //         Messages = new List<ChatMessage>
    //         {
    //             new ChatMessage
    //             {
    //                 Role = "user",
    //                 Content = "ping"
    //             }
    //         }
    //     };
    // }

    // private async Task TryPingServer(CreateChatCompletionRequest rq)
    // {
    //     try
    //     {
    //         await openAI.CreateChatCompletion(rq);
    //         Debug.Log("정상적으로 API키가 작동하였습니다.");
    //     }
    //     catch (System.Exception e)
    //     {
    //         Debug.Log($"API키 오류!: {e.Message}");
    //     }
    // }

    // private async Task TestChat()
    // {
    //     CreateChatCompletionRequest message = MakeTextChat();
    // }

    // private CreateChatCompletionRequest MakeTextChat()
    // {
    //     return new CreateChatCompletionRequest
    //     {
    //         Model = "helpy-pro",
    //         Messages = new List<ChatMessage>
    //         {
    //             new ChatMessage
    //             {
    //                 Role = "user",
    //                 Content = "너는 어떤 AI야? 자기소개를 100자 이내로 말해줘"
    //             }
    //         },
    //         Temperature = 1     // 개방성: 대답의 다향성
    //     };
    // }

    // private async Task<CreateChatCompletionResponse> SendServerChat(CreateChatCompletionRequest rq)
    // {
    //     try
    //     {
    //         return await openAI.CreateChatCompletion(rq);
    //     }
    //     catch (System.Exception e)
    //     {
    //         Debug.Log($"API키 오류!: {e.Message}");
    //         return default;
    //     }
    // }
}
