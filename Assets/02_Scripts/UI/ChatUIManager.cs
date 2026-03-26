/// <summary>
/// 채팅창의 기능을 직접적으로 제어하고 상호작용을 처리하는 스크립트입니다.
/// 플레이어의 입력을 받아 채팅창에 띄우는 역할을 수행하며, API 연동 이후에는 AI의 답변 출력 기능이 추가 될 예정입니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;

public class ChatManager : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private OpenAIManager openAIManager;
    
    [Header("chat UI")]
    [SerializeField] private TMP_Text chatDisplayText;              // 채팅창 텍스트
    [SerializeField] private TMP_InputField chatInputField;         // 대화를 입력하기 위한 InputField
    
    private bool isWaitingForAI;                                    // AI의 답변을 기다리는 중인지 체크                      

    void Awake()
    {
        isWaitingForAI = false;
    }

    void Start()
    {
        chatInputField.onSubmit.AddListener(OnSubmitChat);
    }

    /* AI 채팅 시작을 위한 초기화 */
    public async void InitAIChat(CharacterData _char)
    {
        // 입력 내용 모두 삭제 (채팅창 초기화)
        chatDisplayText.text = "";
        // AI 대기 상태 초기화
        isWaitingForAI = false;

        // NPC 첫마디 반환
        string aiResponse = await openAIManager.SetSystemPrompt(_char);
        chatDisplayText.text += $"NPC: {aiResponse}\n";
    }

    /* 플레이어가 입력한 채팅 내용을 받아 AI에게 전송 */
    private async void OnSubmitChat(string message)
    {       
        // 아무런 입력이 없을 경우나 공백만 있는 경우 입력을 무시
        if(string.IsNullOrWhiteSpace(message) || isWaitingForAI)
        {
            // 대신 포커스는 계속 유지
            chatInputField.ActivateInputField();
            return;    
        }

        // 메세지를 채팅창에 추가
        chatDisplayText.text += $"주인공: {message}\n";
        // 입력창 비움
        chatInputField.text = "";
        // 다음 입력에 대비해 포커스는 계속 유지
        chatInputField.ActivateInputField();

        // AI Manager에게 입력 채팅을 넘겨주고, 답장이 올 때까지 대기 (해당 작업만 비동기로 대기함)
        string aiResponse = await openAIManager.GetPlayerMessage(message);

        // AI의 대답이 도착하면 화면 텍스트에 띄워줌
        if (!string.IsNullOrEmpty(aiResponse))
            chatDisplayText.text += $"NPC: {aiResponse}\n";
    }
}
