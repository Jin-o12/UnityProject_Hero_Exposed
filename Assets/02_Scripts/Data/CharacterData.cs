/// <summary>
/// 한 인물의 정보를 담는 클래스에 대한 정의입니다. 인물을 정의하는테 필요한 속성들 또한 기재합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;


public enum KnowledgeType
{
    PerfectTruth,       // 모든 정보를 알고 있음
    MissingBasicInfo,    // 기본 정보를 모름
    FakeDailyInfo,      // 일차별 정보를 잘못 알고 있음
    CompleteFake        // 기본 정보 부재 + 일차 정보 오류
}

public class CharacterData
{
    public string name;                         // 이름
    public string race;                         // 종족(한국어 표시 및 치환용)
    public RaceTypes raceType;                  // 종족(데이터 매칭용)
    public string position;                     // 지위, 직책
    public string purpose;                      // 출입 목적
    public string englishName;
    public string englishRace;
    public string englishPosition;
    public string englishPurpose;
    public string idCardImage;                  // ID Card 초상화 이미지
    public string standingImage;                // 스텐딩 이미지
    public IntelligenceLevel intelligence;      // 지능
    public int maxStress;                       // 스트레스
    public string personality;                  // 대화 시의 성격 및 규칙

    public IdentityTypes npcType;               // NPC 유형
    public string npcTypeId;                    // NPC 유형 ID
    public bool isPass;                         // 통과 가능 여부
    public KnowledgeType knowledgeType;         // 지식 유형

    public string DisplayName => Localize(name, englishName);
    public string DisplayRace => Localize(race, englishRace);
    public string DisplayPosition => Localize(position, englishPosition);
    public string DisplayPurpose => Localize(purpose, englishPurpose);

    private static string Localize(string original, string english)
    {
        if (string.IsNullOrEmpty(english))
            return original;

        var locale = LocalizationSettings.SelectedLocaleAsync;
        return locale.IsDone && locale.Result?.Identifier.Code == "en-US" ? english : original;
    }
}

