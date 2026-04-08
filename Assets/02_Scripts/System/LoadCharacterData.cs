/// <summary>
/// JSON 형태로 제작된 캐릭터 게임 데이터를 불러오고 C#에 사용할 수 있도록 해석(역직렬화)합니다.
/// 랜덤하게 혹은 가중치에 따라 값을 배정하여 무작위의 NPC 데이터를 제작합니다.
/// 기획 변경점에 따라 NPC 데이터 제작에 관한 로직은 수정될 수 있습니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// JSON 파일에서 NPC 정보를 담는 래퍼 클래스
[System.Serializable]
public class NpcInfoWrapper
{
    public List<NpcInfoData> NpcPool;
}

// JSON 파일에서 NPC 타입 정보를 담는 래퍼 클래스
[System.Serializable]
public class NpcTypeWrapper
{
    public List<NpcTypeData> NPCTypePool;
}

// 종족별 NPC 정보 데이터 구조
[System.Serializable]
public class NpcInfoData
{
    public string RaceID;
    public string RaceName;
    public string RaceImage;      // 종족 스탠딩 이미지
    public string IdCardImage;    // 종족 ID 카드 이미지
    public int intelligenceLevel; // 지능 수준 (Enum 값과 매핑될 정수)
    public int maxStress;         // 스트레스 수치
    public List<string> Prefix;
    public List<string> Name;
    public List<NpcPositionData> position;
}

// NPC 타입 데이터 구조
[System.Serializable]
public class NpcTypeData
{
    public string TypeID;
    public string TypeName;
    public bool IsPass;
}

// 직책 및 출입 목적 데이터 구조
[System.Serializable]
public class NpcPositionData
{
    public string PosName;
    public List<string> PurposePool;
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
    
    [Header("NPC Data")]
    private NpcInfoWrapper npcInfoDatabase;
    private NpcTypeWrapper npcTypeDatabase;

    [Header("JSON File Paths")]
    [SerializeField] private string npcInfoPath;
    [SerializeField] private string npcTypePath;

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

    /* json 파일 로드 */
    private void LoadData()
    {
        // 해당 경로에서 JSON 파일을 TextAsset 형태로 불러옴
        TextAsset infoJsonFile = Resources.Load<TextAsset>(npcInfoPath);
        // 파일이 성공적으로 불러와졌는지 확인하기 위한 로그
        if(infoJsonFile!=null)
            npcInfoDatabase = JsonUtility.FromJson<NpcInfoWrapper>(infoJsonFile.text);
        else
            Debug.LogError($"{npcInfoPath} 경로의 데이터 파일을 찾을 수 없습니다.");

        // 위 과정을 npcTypePath에 대해서도 반복
        TextAsset typeJsonFile = Resources.Load<TextAsset>(npcTypePath);
        if(typeJsonFile!=null)
            npcTypeDatabase = JsonUtility.FromJson<NpcTypeWrapper>(typeJsonFile.text);
        else
            Debug.LogError($"{npcTypePath} 경로의 데이터 파일을 찾을 수 없습니다.");
    }

    /* 랜덤한 캐릭터 데이터 생성 */
    public CharacterData GenerateRandomCharacter()
    {
        if (npcInfoDatabase == null || npcInfoDatabase.NpcPool == null || npcInfoDatabase.NpcPool.Count == 0)
        {
            Debug.LogError("NPC 데이터베이스가 비어있거나 올바르게 로드되지 않았습니다.");
            return null;
        }

        // 새로운 CharacterData 객체 생성 및 초기화
        CharacterData newChar = new CharacterData();

        /// 1. 종족 무작위 선택 ///
        NpcInfoData selectedRace = npcInfoDatabase.NpcPool[Random.Range(0, npcInfoDatabase.NpcPool.Count)];
        newChar.race = selectedRace.RaceName;
        // string 타입의 RaceID를 RaceTypes Enum으로 변환 (데이터 매칭용)
        if (System.Enum.TryParse(selectedRace.RaceID, out RaceTypes parsedRace))
            newChar.raceType = parsedRace;
        else
            Debug.LogWarning($"Unknown Race ID: {selectedRace.RaceID}");

        // 종족 이미지 할당
        newChar.standingImage = selectedRace.RaceImage;
        newChar.idCardImage = selectedRace.IdCardImage;
        
        // 지능 및 스트레스 수치 할당 (Enum 변환 포함)
        newChar.intelligence = (IntelligenceLevel)selectedRace.intelligenceLevel;
        newChar.maxStress = selectedRace.maxStress;

        /// 2. 이름 구성 (Prefix + Name) ///
        // 수식어 선정
        string prefix = "";
        if (selectedRace.Prefix != null && selectedRace.Prefix.Count > 0)
            prefix = selectedRace.Prefix[Random.Range(0, selectedRace.Prefix.Count)];
        // 이름 선정
        string name = "";
        if (selectedRace.Name != null && selectedRace.Name.Count > 0)
            name = selectedRace.Name[Random.Range(0, selectedRace.Name.Count)];
        // 수식어와 이름을 합친 하나의 이름 구성
        newChar.name = string.IsNullOrEmpty(prefix) ? name : $"{prefix} {name}";

        // 3. 지위 및 직책 무작위 선택
        if (selectedRace.position != null && selectedRace.position.Count > 0)
        {
            NpcPositionData selectedPos = selectedRace.position[Random.Range(0, selectedRace.position.Count)];
            newChar.position = selectedPos.PosName;

            // 4. 출입 목적 무작위 선택
            if (selectedPos.PurposePool != null && selectedPos.PurposePool.Count > 0)
                newChar.purpose = selectedPos.PurposePool[Random.Range(0, selectedPos.PurposePool.Count)];
        }

        // 6. NPC 타입 지정 (일정 확률로 네가지 타입 중 하나 선택)
        if (npcTypeDatabase != null && npcTypeDatabase.NPCTypePool != null && npcTypeDatabase.NPCTypePool.Count > 0)
        {
            NpcTypeData selectedType = npcTypeDatabase.NPCTypePool[Random.Range(0, npcTypeDatabase.NPCTypePool.Count)];
            
            // string 타입의 TypeID를 IdentityTypes Enum으로 변환
            if (System.Enum.TryParse(selectedType.TypeID, out IdentityTypes parsedType))
                newChar.npcType = parsedType;
            else
                Debug.LogWarning($"Unknown NPC Type ID: {selectedType.TypeID}");

            newChar.npcTypeId = selectedType.TypeID;
            newChar.isPass = selectedType.IsPass;
        }

        return newChar;
    }
}
