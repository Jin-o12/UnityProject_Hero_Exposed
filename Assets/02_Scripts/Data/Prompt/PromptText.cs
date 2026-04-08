/// <summary>
/// 프롬프트 텍스트를 저장하는 스크립터블 오브젝트입니다.
/// 대화 규칙, 기본적인 정보 양식, 수치에 따른 NPC 반응 양식 등의 프롬프트 텍스처를 편집할 수 있습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PromptText", menuName = "AIPrompt/PromptText", order = 1)]
public class PromptText : ScriptableObject
{
    public IdentityTypes promptType; // 프롬프트 유형 (악마 또는 인간)

    [TextArea(5, 20)]
    public string chatRulePrompt; // 고정 대화 규칙 프롬프트

    [TextArea(5, 20)]
    [Tooltip("일자별 규칙을 적용하기 이전에 규칙에 대한 서론(지시사항)을 작성하는 프롬프트입니다. 일자별 규칙은 서론 이후에 자동으로 적용됩니다.")]
    public string dailyInfoNoticePrompt;  // 일자별 규칙 서론 프롬프트

    [TextArea(5, 20)]
    public string responseRulePrompt; // 대사 생성 규칙 프롬프트

    [TextArea(5, 15)]
    public string npcInfoFormat; // NPC 정보 양식 프롬프트

    [Header("감정/능력치 프롬프트 설정")]
    [Tooltip("지능 수치에 따른 대사")]
    public List<StatIntelligencePrompt> intelligencePrompts = new List<StatIntelligencePrompt>();

    [Tooltip("압박감 비율에 따른 대사 (비율이 높은 것부터 내림차순으로 입력하세요. 예: 0.8, 0.5, 0.3, 0)")]
    public List<StatStressPrompt> stressPrompts;

    /* IntelligenceLevel Enum의 갯수만큼 리스트를 자동 생성/유지 */
    private void OnValidate()
    {
        System.Array enumValues = System.Enum.GetValues(typeof(IntelligenceLevel));
        if (intelligencePrompts.Count != enumValues.Length)
        {
            List<StatIntelligencePrompt> oldList = new List<StatIntelligencePrompt>(intelligencePrompts);
            intelligencePrompts.Clear();
            
            foreach (IntelligenceLevel level in enumValues)
            {
                int index = oldList.FindIndex(x => x.level == level);
                if (index >= 0)
                    intelligencePrompts.Add(oldList[index]); // 기존 데이터가 있다면 유지
                else
                    intelligencePrompts.Add(new StatIntelligencePrompt { level = level, promptText = "" }); // 없다면 새로 추가
            }
        }
    }
}

// 지능 조건에 대한 프롬프트 구조체
[System.Serializable]
public struct StatIntelligencePrompt
{
    [Tooltip("지능 수치 기준")]
    public IntelligenceLevel level;
     
    [TextArea(2, 4)]
    public string promptText;
}

// 수치 조건과 프롬프트 텍스트를 묶어줄 구조체 선언
[System.Serializable]
public struct StatStressPrompt
{
    [Tooltip("압박감 기준 수치 (해당 비율 이상일 때)")]
    public float threshold;
    public EmotionType emotionType; // 현재 상태에 대한 감정 유형
    [TextArea(2, 4)]
    public string promptText;
}

// 감정 상태에 대한 enum
[System.Serializable]
public enum EmotionType
{
    Normal,
    Angry,
    Nervous
    // 필요에 따라 감정 유형 추가 가능
}

[System.Serializable]
public enum PromptType
{ 
    Demon,
    Human
}