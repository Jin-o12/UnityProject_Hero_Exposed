/// <summary>
/// 한 인물의 정보를 담는 클래스에 대한 정의입니다. 인물을 정의하는테 필요한 속성들 또한 기재합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CharacterData
{
    public string name;                         // 이름
    public string race;                         // 종족
    public string position;                     // 지위, 직책
    public string purpose;                      // 출입 목적
    public string idCardImage;                  // ID Card 초상화 이미지
    public string standingImage;                // 스텐딩 이미지
    public IntelligenceLevel intelligence;      // 지능
    public int maxStress;                       // 스트레스
    public string personality;                  // 대화 시의 성격 및 규칙
    public bool isFake;                         // 가짜인지 여부
}

// identity 변수를 string으로 관리할지 enum(int)으로 관리할지에 대해 보류 중임
public enum identityType
{
    Demon,
    Human
}

// 지능 단계에 대한 enum
public enum IntelligenceLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}