/// <summary>
/// NPC 타입에 따른 프롬프트를 설정하는 SO입니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NpcTypePrompt", menuName = "AIPrompt/NpcTypePrompt", order = 3)]
public class NpcTypePrompt : ScriptableObject
{
    public IdentityTypes promptType;

    [TextArea(5, 10)]
    [Tooltip("NPC 타입에 따른 특수한 가드레일입니다.")]
    public string specialGuardrails;
}

[System.Serializable]
public enum IdentityTypes
{ 
    T_DEMON,        // 마족
    T_HUMAN,        // 인간
    T_SMUGGLER,    // 밀수업자
    T_INSPECTOR    // 검사관
}