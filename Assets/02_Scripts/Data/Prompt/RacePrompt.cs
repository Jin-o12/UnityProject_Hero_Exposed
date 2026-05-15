/// <summary>
/// NPC 공통 프롬프트를 설정하는 SO입니다.
/// 모든 NPC는 해당 프롬프트를 기반으로 대화 규칙과 정보 양식, 수치에 따른 반응 양식을 적용받습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RacePrompt", menuName = "AIPrompt/RacePrompt", order = 2)]
public class RacePrompt : ScriptableObject
{
    public RaceTypes raceType;

    [TextArea(5, 20)]
    [Tooltip("NPC 종류에 대한 메뉴얼 정보를 해석할 때 참고할 수 있는 정보 양식입니다.")]
    public string generalInfoFormat;

    [TextArea(5, 20)]
    [Tooltip("NPC 종류에 대한 종족별 메뉴얼 항목 프롬프트입니다.")]
    public string npcInfoFormat;

    [TextArea(5, 10)]
    [Tooltip("가짜에게 전달 될 종족별 메뉴얼의 일부 정보입니다.")]
    public string fakeNpcInfoFormat;
}

[System.Serializable]
public enum RaceTypes
{
    R_ORC,
    R_GHOUL,
    R_GOBLIN,
    R_DARKELF,
    R_VAMPIRE,
    R_LICH,
    R_WEREWOLF
}