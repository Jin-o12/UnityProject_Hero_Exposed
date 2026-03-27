using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SessionData
{
    [Header("NPC SO List")]
    // 현재 게임에 존재하는 npc 목록
    [SerializeField] public List<CharacterData> npcList = new List<CharacterData>();

    [Header("현재 NPC에 대한 정보")]
    [SerializeField] public int nowNpcidx;                 // 현재 NPC 인덱스
    [SerializeField] public CharacterData nowNpcData;      // 현재 NPC 데이터
    [SerializeField] public string[] chatHistory;          // NPC와의 대화 기록
}
