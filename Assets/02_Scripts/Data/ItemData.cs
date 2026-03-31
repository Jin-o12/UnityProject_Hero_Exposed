/// <summary>
/// 아이템 데이터를 저장하는 클래스입니다.
/// 아이템의 이름, 설명, 아이콘, 이미지, 가격과 효과 리스트를 포함합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "ItemDatabase/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;                 // 아이템 이름
    public string description;              // 아이템 설명
    public Sprite icon;                     // 아이템 아이콘
    public Sprite image;                    // 아이템 이미지
    public int price;                       // 아이템 가격
    public int effectValue;                 // 아이템 효과 수치

    public ItemEffectType effects;        // 아이템 효과 리스트
}

public enum ItemEffectType
{
    IncreaseStress,     // NPC의 스트레스 수치 증가
    RevealTruth,        // 상대방의 진실/거짓 여부 힌트
    AddWorkTime         // 작업 횟수 추가
}