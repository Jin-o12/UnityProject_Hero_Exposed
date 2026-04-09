using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MemoData", menuName = "StaticData/Memo")]
public class MemoData : ScriptableObject
{
    [TextArea(3, 5)]
    public string memoContent;              // 메모 설명
    public int dayObtained;                 // 메모 획득 일자
    public GameObject memoPrefab;           // 메모 프리팹
    public bool isPrompt;                   // 메모가 단서로 사용되는지 여부
}


