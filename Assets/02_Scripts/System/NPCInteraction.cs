/// <summary>
/// NPC와의 상호작용 로직 및 NPC의 행동 패턴을 제어하는 스크립트입니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using OpenAI;

// 게임 내에서 변하는 값들에 대한 구조체
[System.Serializable]
public class NPCEmotionState
{
    [Range(0, 100)] public int stressThreshold;

    // 값이 변할 때마다 호출할 이벤트
    public System.Action OnEmotionChanged;
}

public class NPCInteraction : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private OpenAIManager openAIManager;

    public CharacterData profile;       // 인물 정보
    NPCEmotionState currentEmotion;     // 현재 감정 상태
    public static event Action OnChatUpdated; // 대화가 업데이트될 때마다 호출할 이벤트

    private void OnEnable()
    {
        // 인물 업데이트 이벤트 구독
        GameManager.instance.OnNPCChanged += SendPrompt;
    }

    private void OnDisable()
    {
        // 인물 업데이트 이벤트 구독 해제
        GameManager.instance.OnNPCChanged -= SendPrompt;
    }

    /* 프롬프트 생성 및 전송 */
    public async void SendPrompt()
    {
        // 현재 NPC 데이터 업데이트
        profile = DataManager.instance.sessionData.nowNpcInfo;
        // 대화 내역 초기화
        if(DataManager.instance.sessionData.chatHistory != null)
            DataManager.instance.sessionData.chatHistory.Clear();
        // 감정 수치 초기화
        currentEmotion = new NPCEmotionState { stressThreshold = 0 };
        
        // 프롬프트 생성
        string informationPrompt = MakeInfomationPrompt();
        string emotionPrompt = MakeEmotionPrompt();
        // 프롬프트 전송
        string response = await openAIManager.SetSystemPrompt(informationPrompt + emotionPrompt);

        // AI의 응답을 받아 대화 기록에 추가
        DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response });

        // 대화가 업데이트 되었기 때문에 이벤트 호출
        OnChatUpdated?.Invoke(); 
    }

    /* 플레이어의 채팅 내용을 받아 AI에게 전송 */
    public async void SendPlayerMessage(string message)
    {
        // 프롬프트 생성
        string informationPrompt = MakeInfomationPrompt();
        string emotionPrompt = MakeEmotionPrompt();
        await openAIManager.UpdateSystemPrompt(informationPrompt + emotionPrompt);

        // 세션 데이터에 플레이어의 채팅 내용 추가
        DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "user", Content = message });

        // AI에게 플레이어의 채팅 내용 전송 및 응답 받기
        string response = await openAIManager.SendMessage(message);

        // AI의 응답을 받아 대화 기록에 추가
        DataManager.instance.sessionData.chatHistory.Add(new Message { Role = "assistant", Content = response });

        // 대화가 업데이트 되었기 때문에 이벤트 호출
        OnChatUpdated?.Invoke(); 
    }

    /* 감정 상태 업데이트 */
    private void UpdatedEmotionState(int newStress)
    {
        // AI에게 감정 수치의 변화에 대한 답변을 받으면 이를 반영해서 감정 상태를 업데이트
    }

    /* 인물 정보에 관한 프롬프트 생성  */
    private string MakeInfomationPrompt()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"대화 규칙:회사에 들어가기 위해 입구의 경비(플레이어)와 면담하러 온 인물을 연기.한마디씩 출력.60자 이내로.사고 과정(thought)은 절대 출력하지 말고 오직 NPC의 최종 대사만 한국어로 출력할 것./");

        sb.AppendLine($"<정보>");
        sb.AppendLine($"이름:{profile.idCard.name}");
        sb.AppendLine($"종족:{profile.idCard.race}");
        sb.AppendLine($"직책:{profile.idCard.position}");
        sb.AppendLine($"출입 목적:{profile.idCard.purpose}");

        return sb.ToString();
    }
    /* 감정 상태에 관한 프롬프트 생성  */
    private string MakeEmotionPrompt()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<능력치>");

        // 지능 수치에 따른 prompt
        if(profile.intelligence<=30)
            sb.AppendLine($"지능:긴 문장을 구사하지 못함.");
        else if(profile.intelligence<=50)
            sb.AppendLine($"지능:일상적인 대화가 가능함.");
        else if(profile.intelligence<=70)
            sb.AppendLine($"지능:플레이어의 말 실수에 대해 논리적으로 반박할 수 있음");
        else            
            sb.AppendLine($"지능:복잡한 문장을 구사할 수 있고 대화의 흐름을 주도할 수 있음");

        float stressRatio = 0f; // 비율을 저장할 float 변수 초기화
        // 나누는 값이 0이 아닌지 확인
        if (currentEmotion.stressThreshold > 0)
            // 정수 값을 float으로 형변환하여 소수점 계산 수행
            stressRatio = (float)profile.stress / currentEmotion.stressThreshold;

        // 압박감 수치에 따른 prompt: 현재 압박감과 기본 압박감을 계산해서 현재 압박감이 일정 비율 이상 오르면 새로운 지시 
        if(stressRatio>=0.8)
            sb.AppendLine($"압박감:매우 당황하고 화를 내기도 함");
        else if(stressRatio>=0.5)
            sb.AppendLine($"압박감:다소 당황하고, 말을 횡설 수설 하기도 함");
        else if(stressRatio>=0.3)
            sb.AppendLine($"압박감:압박감을 거의 느끼지 않지만 조금 긴장한다.");
        else
            sb.AppendLine($"압박감:압박감을 느끼지 않음.");
 
        // sb.AppendLine($"어려움:{profile.Difficulty}");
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

        Debug.Log($"[NPCInteraction] {profile.idCard.name}의 stressThreshold가 {amount}만큼 증가하여 {currentEmotion.stressThreshold}가 되었습니다.");

        // 감정 변화 이벤트도 호출
        currentEmotion.OnEmotionChanged?.Invoke();
    }
}
