using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OpenAI;

public class SessionData
{
    [Header("NPC SO List")]
    // 현재 게임에 존재하는 npc 목록
    [SerializeField] public List<CharacterData> npcList = new List<CharacterData>();

    [Header("현재 NPC에 대한 정보")]
    [SerializeField] public int nowNpcIdx;                  // 현재 NPC 인덱스
    [SerializeField] public CharacterData nowNpcInfo;       // 현재 NPC에 대한 정보
    [SerializeField] public List<Message> chatHistory;      // NPC와의 대화 기록: 게임 내에서 보여지는 대화 기록

    [Header("게임 진행에 필요한 정보")]
    [SerializeField] public int score;                         // 총 점수
}

public class Message
{
    public string Role;     // 게임 상에서 보여질 역할
    public string Content;  // 메시지 내용
}
