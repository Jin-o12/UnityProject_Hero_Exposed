using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData
{
    public int saveSlot;             // 저장 슬롯 번호
    public int stage;                // 현재 스테이지
    public int score;                // 현재 점수
    public List<CharacterData> characterList;  // 현재 스테이지에서 처리할 인원들에 대한 정보 및 리스트
}
