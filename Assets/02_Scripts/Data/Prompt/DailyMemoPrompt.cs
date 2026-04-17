using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DailyMemoPrompt", menuName = "AIPrompt/Memo")]
public class DailyMemoPrompt : ScriptableObject
{
    [TextArea(5, 20)]
    [Tooltip("메모지에 대한 설명과 NPC가 메모를 해석할 때 참고할 수 있는 정보 양식입니다.")]
    public string memoDescription;

    [TextArea(5, 10)]
    [Tooltip("NPC에게 전달 될 메모의 전체 내용입니다. 모든 정보를 포함합니다.")]
    public string realMemoContent;

    [TextArea(1, 5)]
    [Tooltip("NPC에게 전달 될 가짜 메모의 내용입니다. 일부 키워드만 주어집니다.")]
    public string fakeMemoContent;

}
