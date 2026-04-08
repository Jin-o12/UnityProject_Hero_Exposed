/// <summary>
/// NPC 공통 프롬프트를 설정하는 SO입니다.
/// 모든 NPC는 해당 프롬프트를 기반으로 대화 규칙과 정보 양식, 수치에 따른 반응 양식을 적용받습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CommonPrompt", menuName = "AIPrompt/CommonPrompt", order = 1)]
public class CommonPrompt : ScriptableObject
{
    [TextArea(5, 20)]
    [Tooltip("고정 대화 규칙 프롬프트을 작성하는 프롬프트입니다.")]
    public string chatRulePrompt;

    [TextArea(5, 20)]
    [Tooltip("일자별 규칙에 대한 서론(지시사항)을 작성하는 프롬프트입니다. 일자별 규칙은 서론 이후에 자동으로 적용됩니다.")]
    public string dailyInfoNoticePrompt;    // 일자별 규칙 서론 프롬프트

    [TextArea(5, 20)]
    [Tooltip("고정 대화 규칙 프롬프트을 작성하는 프롬프트입니다.")]
    public string responseRulePrompt;       // 대사 생성 규칙 프롬프트

    [Header("감정/능력치 프롬프트 설정")]
    [Tooltip("지능 수치에 따른 대사")]
    public List<StatIntelligencePrompt> intelligencePrompts = new List<StatIntelligencePrompt>();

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

    [Tooltip("압박감 비율에 따른 대사 (비율이 높은 것부터 내림차순으로 입력하세요. 예: 80, 79, 50)")]
    public List<StatStressPrompt> stressPrompts;
}

// 지능 단계에 대한 enum
[System.Serializable]
public enum IntelligenceLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}