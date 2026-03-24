/// <summary>
/// JSON 형태로 제작된 캐릭터 게임 데이터를 불러오고 C#에 사용할 수 있도록 해석(역직렬화)합니다.
/// 랜덤하게 혹은 가중치에 따라 값을 배정하여 무작위의 NPC 데이터를 제작합니다.
/// 기획 변경점에 따라 NPC 데이터 제작에 관한 로직은 수정될 수 있습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// Json 전체
[System.Serializable]
public class NPCDatabase
{
    public List<string> namePool;
    public List<RaceTemplate> raceTemplates;
    public List<PositionData> positionPool;
    public List<PersonalityData> personalityPool;
}

// 종족 탬플릿
[System.Serializable]
public class RaceTemplate
{
    public string race;
    public string raceName;
    public string raceImage;
}

// 직위 데이터
[System.Serializable]
public class PositionData
{
    public string name;
    public int weight;
    public List<PurposeData> purposePool;
}

// 직위에 따른 목적 데이터
[System.Serializable]
public class PurposeData
{
    public string purpose;
    public int weight;
}

// 성격 (실제 종족에 따라 다른 성격을 가짐)
[System.Serializable]
public class PersonalityData
{
    public string identity;
    public List<PersonalityWeight> personalities;
}

// 종족에 따른 성격 데이터
[System.Serializable]
public class PersonalityWeight
{
    public string personality;
    public int weight;
}

public class LoadCharacterData : MonoBehaviour
{
    public static LoadCharacterData _instance;
    public static LoadCharacterData instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LoadCharacterData>();
            }
            return _instance;
        }
    }
    private NPCDatabase database;

    [SerializeField] private string npcDataPath;

    void Awake()
    {
        // 인스턴스 생성
        if(_instance==null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadData();
    }

    private void LoadData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(npcDataPath);
        if(jsonFile!=null)
        {
            database = JsonUtility.FromJson<NPCDatabase>(jsonFile.text);
        }
        else
        {
            Debug.LogError($"{npcDataPath} 경로의 데이터 파일을 찾을 수 없습니다.");
        }
    }

    public CharacterData GenerateRandomCharacter()
    {
        CharacterData newChar = new CharacterData();
        newChar.idCard = new IDCard();

        // 이름 랜덤 선택
        newChar.idCard.name = database.namePool[Random.Range(0, database.namePool.Count)];
        // 종족 랜덤 선택
        newChar.idCard.race = database.raceTemplates[Random.Range(0, database.raceTemplates.Count)].raceName;

        // 직책 가중치 적용 랜덤 선택
        PositionData selectedPos = GetWeightedRandom(database.positionPool, p => p.weight);
        newChar.idCard.position = selectedPos.name;
        // 출입 목적 가중치 적용 랜덤 선택
        PurposeData selectedPurpose = GetWeightedRandom(selectedPos.purposePool, p => p.weight);
        newChar.idCard.purpose = selectedPurpose.purpose;

        // personalityPool에서 '진짜 정체(identity)' 그룹을 랜덤으로 하나 선택
        PersonalityData selectedIdentityGroup = database.personalityPool[Random.Range(0, database.personalityPool.Count)];
        // 뽑힌 그룹의 이름을 CharacterData의 identity에 저장
        newChar.identity = selectedIdentityGroup.identity;

        //해당 정체 그룹이 가진 여러 성격들 중에서, 가중치(weight)를 적용해 최종 성격을 하나 선택
        PersonalityWeight finalPersonality = GetWeightedRandom(selectedIdentityGroup.personalities, p => p.weight);
        // 최종적으로 뽑힌 성격 텍스트를 저장
        newChar.personality = finalPersonality.personality;

        return newChar;
    }

    // 가중치 랜덤 선택을 위한 헬퍼 함수
    private T GetWeightedRandom<T>(List<T> list, System.Func<T, int> weightSelector)
    {
        // 가중치들의 전체 합
        int totalWeight = list.Sum(weightSelector);
        // 가중치 전체 합 내의 랜덤한 숫자를 선정
        int randomValue = Random.Range(0, totalWeight);
        // 가중치 기준점
        int currentWeight = 0;

        foreach (var item in list)
        {
            currentWeight += weightSelector(item);
            if (randomValue < currentWeight) return item;
        }
        return list[0];
    }
}
