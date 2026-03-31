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
    public List<NamePool> namePools;
    public List<RaceTemplate> raceTemplates;
    public List<PositionData> positionPool;
    public List<PersonalityData> personalityPool;
}

[System.Serializable]
public class NamePool
{
    public string raceName;
    public List<string> names;
}

// 종족 탬플릿
[System.Serializable]
public class RaceTemplate
{
    public string raceName;     // 종족 이름
    public string raceImage;    // 종족별 스텐딩 이미지 경로
    public string idCardImage;  // 종족별 ID 카드 이미지 경로
    public int intelligence;    // 종족별 지능
    public int stress;          // 종족별 스트레스
    public int difficulty;      // 종족별 난이도
}

// 직위 데이터
[System.Serializable]
public class PositionData
{
    public string name;
    public int weight;
    // optional: list of raceName strings that are allowed for this position.
    // if null or empty, position is allowed for all races.
    public List<string> allowedRaces;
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
    public string raceName;
    public bool isFake;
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

        #region 종족 선택 로직
        // 종족 랜덤 선택 (먼저 종족을 정한 뒤 이름을 해당 종족 풀에서 선택)
        // RaceTemplate 객체 전체를 변수에 저장
        RaceTemplate selectedRaceTemplate = database.raceTemplates[Random.Range(0, database.raceTemplates.Count)];
       
        // raceName을 가져와 할당
        string chosenRaceName = selectedRaceTemplate.raceName;  // 선택된 종족 이름 별도로 저장
        newChar.standingImage = selectedRaceTemplate.raceImage;  // 종족에 따른 스텐딩 이미지 경로 할당
        newChar.idCard.idCardImage = selectedRaceTemplate.idCardImage;   // 종족에 따른 ID 카드 이미지 경로
        newChar.idCard.race = chosenRaceName;                   // 종족 이름 할당

        // 종족에 따른 능력치 할당
        newChar.intelligence = selectedRaceTemplate.intelligence;
        newChar.stress = selectedRaceTemplate.stress;
        newChar.difficulty = selectedRaceTemplate.difficulty;
        #endregion

        #region 이름 선택 로직
        // 해당 종족에 맞는 이름 풀을 찾아서 선택. 없으면 기본값
        NamePool pool = null;
        if (database.namePools != null)
            pool = database.namePools.FirstOrDefault(np => np.raceName == chosenRaceName && np.names != null && np.names.Count > 0);

        if (pool != null)
            // 해당 종족에 맞는 이름 풀에서 랜덤 선택
            newChar.idCard.name = pool.names[Random.Range(0, pool.names.Count)];
        else
            // 이름 풀이 없거나 해당 종족에 맞는 이름이 없는 경우 기본값
            newChar.idCard.name = "Unknown";
        #endregion

        #region 직책 선택 로직
        // 직책풀에서 해당 종족이 허용된 직책들만 필터링 (allowedRaces가 null이거나 빈 리스트인 경우 모든 종족 허용, allowedRaces에 해당 종족이 포함된 경우 허용)
        var eligiblePositions = database.positionPool.Where(p => p.allowedRaces == null || p.allowedRaces.Count == 0 || p.allowedRaces.Contains(chosenRaceName)).ToList();
        // 만약 해당 종족에 해당하는 직업풀이 없으면 전체 풀에서 선택
        if (eligiblePositions == null || eligiblePositions.Count == 0)
        {
            eligiblePositions = database.positionPool.ToList();
        }
        // 선정된 직책 목록을 바탕으로 가중치 계산 후 최종 직책 선택
        PositionData selectedPos = GetWeightedRandom(eligiblePositions, p => p.weight);
        newChar.idCard.position = selectedPos.name;
        #endregion

        // 출입 목적 가중치 적용 랜덤 선택
        PurposeData selectedPurpose = GetWeightedRandom(selectedPos.purposePool, p => p.weight);
        newChar.idCard.purpose = selectedPurpose.purpose;

        // 이 NPC가 '가짜'로 위장된 경우인지 랜덤 결정 (이후 다른 조건에 의한 확률로 변동될 수 있음)
        bool isFake = (Random.Range(0, 100) < 30); // 예: 30% 확률로 가짜
        newChar.isFake = isFake;

        #region 성격 선택 로직
        // 종족 + isFake 일치한 경우의 성격 풀을 찾음
        PersonalityData selectedPersonalityPool = database.personalityPool.FirstOrDefault(p => !string.IsNullOrEmpty(p.raceName) 
                                                                                                && p.raceName == chosenRaceName
                                                                                                && p.isFake == isFake);
        // 성격 풀이 비어있을 경우 (조건에 맞는 풀을 찾지 못한 경우)
        if (selectedPersonalityPool == null)
        {
            Debug.LogWarning($"성격 풀을 찾지 못했습니다. personalityPool이 비어있습니다.");
            newChar.personality = null;
        }
        else
        {
            // 선택된 풀에서 personality 선택: 만약 personalities 리스트가 null이거나 비어있다면 방어코드로 null 할당, 그렇지 않으면 가중치 랜덤 선택
            if (selectedPersonalityPool.personalities == null || selectedPersonalityPool.personalities.Count == 0)
            {
                Debug.LogWarning($"선택된 personalityPool({selectedPersonalityPool.raceName}, isFake={selectedPersonalityPool.isFake})에 personalities 데이터가 없습니다.");
                newChar.personality = null;
            }
            else
            {
                // 성격 풀에서 가중치 랜덤 선택
                PersonalityWeight finalPersonality = GetWeightedRandom(selectedPersonalityPool.personalities, p => p.weight);
                newChar.personality = finalPersonality.personality;
            }
        }
        #endregion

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
