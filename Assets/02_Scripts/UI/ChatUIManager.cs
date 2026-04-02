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

public class ChatUIManager : MonoBehaviour
{
    [Header("chat UI")]
    [SerializeField] private TMP_Text chatDisplayText;              // 채팅창 텍스트
    [SerializeField] private TMP_InputField chatInputField;         // 대화를 입력하기 위한 InputField

    private bool isWaitingForAI;                                    // AI의 답변을 기다리는 중인지 체크

    void Awake()
    {
        isWaitingForAI = false;
    }

    private void OnEnable()
    {
        // 채팅창 업데이트 이벤트 구독 (OnChatUpdated 호출 시 UpdateChat 함수 실행)
        NPCInteraction.OnChatUpdated += UpdateChat;
        // 인물 업데이트 이벤트 구독
        GameManager.instance.OnNPCChanged += InitAIChat;
    }

    private void OnDisable()
    {
        // 채팅창 업데이트 이벤트 구독 해제
        NPCInteraction.OnChatUpdated -= UpdateChat;
        // 인물 업데이트 이벤트 구독 해제
        GameManager.instance.OnNPCChanged -= InitAIChat;
    }

    void Start()
    {
        // 엔터키 입력 시 채팅 제출 이벤트 리스너 등록
        chatInputField.onSubmit.AddListener(OnSubmitChat);
    }

    /* AI 채팅 시작을 위한 UI 초기화 */
    public void InitAIChat()
    {
        Debug.Log("채팅창 초기화 및 AI 대기 상태 초기화");
        // 입력 내용 모두 삭제 (채팅창 초기화)
        chatDisplayText.text = "";
        // AI 대기 상태 초기화
        isWaitingForAI = true;
        StartCoroutine(WaitMessageAnimation());
    }

    private void UpdateChat(EmotionType emotionType)
    {
        // 답변이 도착 했으므로 대기 상태 해제
        isWaitingForAI = false;

        Message latestMessage = DataManager.instance.sessionData.chatHistory[^1]; // 대화 기록에서 가장 최근 메시지 가져오기
        string npcName = DataManager.instance.sessionData.npcList[DataManager.instance.sessionData.nowNpcIdx].idCard.name; // 현재 NPC 이름 가져오기
        // 새로운 메시지를 채팅창에 추가
        chatDisplayText.text += $"{npcName}: {latestMessage.Content}\n";

        // 감정 상태에 따른 텍스트 연출 추가 //
    }

    /* 엔터 키 입력시 플레이어가 입력한 채팅 내용을 받아 세션 데이터에 전송*/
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

        // npcInteraction 컴포넌트 찾기
        NPCInteraction npcInteraction = FindFirstObjectByType<NPCInteraction>();
        // NPCInteraction에게 플레이어의 채팅 내용 전송 요청
        npcInteraction.SendPlayerMessage(message);
        
        // AI의 답변을 기다리는 상태로 전환
        isWaitingForAI = true; 
        // 대기 애니메이션 시작
        StartCoroutine(WaitMessageAnimation());
    }

    /* 대기 메시지 애니메이션 코루틴 */
    IEnumerator WaitMessageAnimation()
    {
        // 현재까지의 진짜 채팅 기록(원본)을 임시로 저장해둡니다.
        string originalChat = chatDisplayText.text;
        
        int dotCount = 0;
        
        // AI의 답변이 도착하기 전(isWaitingForAI == true)까지 계속 무한반복
        while (isWaitingForAI)
        {
            // 원본 채팅 텍스트 뒤에 색상 태그가 씌워진 "답변을 기다리는 중..." 텍스트를 붙여서 보여줍니다.
            // new string('.', dotCount)를 사용하면 '.' 문자가 dotCount 개수만큼 반복생성됩니다.
            chatDisplayText.text = originalChat + $"<color=#808080>답변을 기다리는 중{new string('.', dotCount)}</color>\n";
            
            dotCount = (dotCount + 1) % 4; // 0, 1, 2, 3으로 순환 반복
            
            yield return new WaitForSeconds(0.7f); // 0.7초 대기 후 다음 줄 실행
        }
        
        // AI 답변이 도착해서 while문이 종료되면, "기다리는 중" 텍스트가 붙기 전의 원본 텍스트로 되돌려짐
        chatDisplayText.text = chatDisplayText.text.Replace($"<color=#808080>답변을 기다리는 중{new string('.', dotCount)}</color>\n", "");
    }
}