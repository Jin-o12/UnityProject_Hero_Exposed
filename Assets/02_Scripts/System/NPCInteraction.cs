/// <summary>
/// NPC와의 상호작용 로직 및 NPC의 행동 패턴을 제어하는 스크립트입니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NPCEmotionState
{
    [Range(0, 100)] public int Intelligence;
    [Range(0, 100)] public int StressThreshold;
    [Range(0, 100)] public int Difficulty;

    // 값이 변할 때마다 호출할 이벤트
    public System.Action OnEmotionChanged;
}

public class NPCInteraction : MonoBehaviour
{
    public void NPCEmotionPrompt()
    {

    }
}
