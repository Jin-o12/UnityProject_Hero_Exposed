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
    public bool isPass;
    public List<int> dailyCount;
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
    private NpcInfoWrapper englishNpcInfoDatabase;
    private NpcTypeWrapper npcTypeDatabase;

    [Header("JSON File Paths")]
    [SerializeField] private string npcInfoPath;
    [SerializeField] private string npcTypePath;

    [Header("Generation Settings")]
    [Tooltip("진짜 NPC(T_DEMON)가 불완전한 정보를 가질 확률")]
    private float imperfectChance = 0.5f;
    
    // imperfectChance의 확률 값에 기반한 완전/불완전 여부를 10회씩 섞어서 저장하는 풀 (true = 불완전, false = 완전)
    private List<bool> knowledgeImperfectPool;
    private int knowledgePoolIndex = 0;

    // 10회마다 knowledgeImperfectPool을 재생성하여 완전/불완전 여부를 새롭게 섞음
    private void RefillKnowledgePool()
    {
        // 10칸짜리 리스트를 생성
        knowledgeImperfectPool = new List<bool>(10);
        // 완전/불완전에 대한 갯수 지정
        int imperfectCount = Mathf.Clamp((int)(imperfectChance * 10f), 0, 10);
        int perfectCount = 10 - imperfectCount;
        // 완전/불완전 여부를 위에서 지정한 갯수 만큼 채우기
        for (int i = 0; i < imperfectCount; i++) knowledgeImperfectPool.Add(true);
        for (int i = 0; i < perfectCount; i++) knowledgeImperfectPool.Add(false);
        // 리스트 값을 서플
        for (int i = knowledgeImperfectPool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            bool tmp = knowledgeImperfectPool[i];
            knowledgeImperfectPool[i] = knowledgeImperfectPool[j];
            knowledgeImperfectPool[j] = tmp;
        }
        knowledgePoolIndex = 0;
    }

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

        TextAsset englishInfoJsonFile = Resources.Load<TextAsset>(npcInfoPath + "_en-US");
        if (englishInfoJsonFile != null)
            englishNpcInfoDatabase = JsonUtility.FromJson<NpcInfoWrapper>(englishInfoJsonFile.text);

        // 위 과정을 npcTypePath에 대해서도 반복
        TextAsset typeJsonFile = Resources.Load<TextAsset>(npcTypePath);
        if(typeJsonFile!=null)
            npcTypeDatabase = JsonUtility.FromJson<NpcTypeWrapper>(typeJsonFile.text);
        else
            Debug.LogError($"{npcTypePath} 경로의 데이터 파일을 찾을 수 없습니다.");
    }

    /* 성별, 종족, 목적 등 타입 외의 기본 캐릭터 성질 무작위 생성 */
    public CharacterData GenerateCharacterBase()
    {
        if (npcInfoDatabase == null || npcInfoDatabase.NpcPool == null || npcInfoDatabase.NpcPool.Count == 0)
        {
            Debug.LogError("NPC 데이터베이스가 비어있거나 올바르게 로드되지 않았습니다.");
            return null;
        }

        CharacterData newChar = new CharacterData();

        /// 1. 종족 무작위 선택 ///
        NpcInfoData selectedRace = npcInfoDatabase.NpcPool[Random.Range(0, npcInfoDatabase.NpcPool.Count)];
        NpcInfoData englishRace = englishNpcInfoDatabase?.NpcPool?.Find(entry => entry.RaceID == selectedRace.RaceID);
        newChar.race = selectedRace.RaceName;
        newChar.englishRace = englishRace?.RaceName;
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
        int prefixIndex = selectedRace.Prefix?.Count > 0 ? Random.Range(0, selectedRace.Prefix.Count) : -1;
        int nameIndex = selectedRace.Name?.Count > 0 ? Random.Range(0, selectedRace.Name.Count) : -1;
        string prefix = GetEntry(selectedRace.Prefix, prefixIndex) ?? string.Empty;
        string name = GetEntry(selectedRace.Name, nameIndex) ?? string.Empty;
        newChar.name = FormatName(prefix, name);
        if (englishRace != null)
        {
            string englishPrefix = GetEntry(englishRace.Prefix, prefixIndex) ?? prefix;
            string englishName = GetEntry(englishRace.Name, nameIndex) ?? name;
            newChar.englishName = FormatName(englishPrefix, englishName);
        }

        // 3. 지위 및 직책 무작위 선택
        if (selectedRace.position != null && selectedRace.position.Count > 0)
        {
            int positionIndex = Random.Range(0, selectedRace.position.Count);
            NpcPositionData selectedPos = selectedRace.position[positionIndex];
            NpcPositionData englishPosition = GetEntry(englishRace?.position, positionIndex);
            newChar.position = selectedPos.PosName;
            newChar.englishPosition = englishPosition?.PosName;

            // 4. 출입 목적 무작위 선택
            if (selectedPos.PurposePool != null && selectedPos.PurposePool.Count > 0)
            {
                int purposeIndex = Random.Range(0, selectedPos.PurposePool.Count);
                newChar.purpose = selectedPos.PurposePool[purposeIndex];
                newChar.englishPurpose = GetEntry(englishPosition?.PurposePool, purposeIndex);
            }
        }
        
        return newChar;
    }

    private static T GetEntry<T>(List<T> entries, int index) where T : class
    {
        return entries != null && index >= 0 && index < entries.Count ? entries[index] : null;
    }

    private static string FormatName(string prefix, string name)
    {
        return string.IsNullOrEmpty(prefix) ? name : $"{prefix} {name}";
    }

    /* 게임 시작 시 일차별 NPC 목록 생성 후 SessionData에 직접 저장 (LoadingManager에서 호출) */
    public void InitializeNpcList(SessionData sessionData, int currentDay)
    {
        List<CharacterData> pool = GenerateDailyNpcPool(currentDay);
        sessionData.npcList = pool;
        sessionData.maxNpcNum = pool.Count;
        //Debug.Log($"[LoadCharacterData] {currentDay}일차 NPC 목록 초기화 완료: 총 {pool.Count}명");
    }

    /* 아이템 효과 - 마족 / 인간 중 1:1 확률로 NPC 1명 추가 */
    public void AddBonusNpc(SessionData sessionData)
    {
        if (npcTypeDatabase == null || npcTypeDatabase.NPCTypePool == null) return;

        // T_DEMON / T_HUMAN 타입 데이터 찾기
        NpcTypeData demonType = npcTypeDatabase.NPCTypePool.Find(t => t.TypeID == "T_DEMON");
        NpcTypeData humanType = npcTypeDatabase.NPCTypePool.Find(t => t.TypeID == "T_HUMAN");

        if (demonType == null || humanType == null)
        {
            Debug.LogWarning("[LoadCharacterData] T_DEMON 또는 T_HUMAN 타입을 NPCType.json에서 찾을 수 없습니다.");
            return;
        }

        // 1:1 확률로 타입 선택
        NpcTypeData selected = (Random.value < 0.5f) ? demonType : humanType;

        CharacterData newChar = GenerateCharacterBase();
        if (newChar == null) return;

        if (System.Enum.TryParse(selected.TypeID, out IdentityTypes parsedType))
            newChar.npcType = parsedType;
        else
            Debug.LogWarning($"Unknown NPC Type ID: {selected.TypeID}");

        newChar.npcTypeId = selected.TypeID;
        newChar.isPass = selected.isPass;
        
        // 지식 유형 할당
        newChar.knowledgeType = AssignKnowledgeType(selected.TypeID, selected.isPass);

        sessionData.npcList.Add(newChar);
        sessionData.maxNpcNum = sessionData.npcList.Count;
        Debug.Log($"[LoadCharacterData] 보너스 NPC 추가: {selected.TypeName} / 전체 {sessionData.maxNpcNum}명");
    }

    /* 일차별 지정된 명수의 NPC 덱 생성 및 셔플 (내부 전용) */
    private List<CharacterData> GenerateDailyNpcPool(int currentDay)
    {
        List<CharacterData> dailyPool = new List<CharacterData>();
        if (npcTypeDatabase == null || npcTypeDatabase.NPCTypePool == null || npcTypeDatabase.NPCTypePool.Count == 0)
        {
            Debug.LogError("[LoadCharacterData] npcTypeDatabase가 비어있습니다.");
            return dailyPool;
        }

        List<NpcTypeData> typeDeck = new List<NpcTypeData>();

        // 1. JSON에 설정된 머릿수(dailyCount)만큼 NpcTypeData 통에 넣기
        foreach (var typeData in npcTypeDatabase.NPCTypePool)
        {
            int count = 0;
            if (typeData.dailyCount != null && typeData.dailyCount.Count > 0)
            {
                int dayIndex = currentDay - 1;
                if (dayIndex >= 0 && dayIndex < typeData.dailyCount.Count)
                    count = typeData.dailyCount[dayIndex];
                else
                    count = typeData.dailyCount[typeData.dailyCount.Count - 1];
            }

            for (int i = 0; i < count; i++)
                typeDeck.Add(typeData);
        }

        // 2. 셔플 (Fisher-Yates)
        for (int i = 0; i < typeDeck.Count; i++)
        {
            NpcTypeData temp = typeDeck[i];
            int randomIndex = Random.Range(i, typeDeck.Count);
            typeDeck[i] = typeDeck[randomIndex];
            typeDeck[randomIndex] = temp;
        }

        // 3. 섞인 덱 순서대로 기반 캐릭터 만들고 Identity 속성 입히기
        //    가능한 경우 서로 다른 종족을 갖도록 재생성 시도 (단, 시도 횟수 제한 및 종족 수 고려)
        HashSet<string> usedRaces = new HashSet<string>();
        int availableRaceCount = (npcInfoDatabase != null && npcInfoDatabase.NpcPool != null) ? npcInfoDatabase.NpcPool.Count : 0;
        const int MAX_ATTEMPTS = 30;

        foreach (var typeData in typeDeck)
        {
            CharacterData newChar = null;
            int attempts = 0;

            // 가능한 경우 중복되지 않은 종족을 얻을 때까지 재생성 시도
            do
            {
                newChar = GenerateCharacterBase();
                attempts++;
                if (newChar == null) break;
            }
            while (!string.IsNullOrEmpty(newChar.race)
                   && usedRaces.Contains(newChar.race)
                   && usedRaces.Count < availableRaceCount
                   && attempts < MAX_ATTEMPTS);

            if (newChar == null) continue;

            if (System.Enum.TryParse(typeData.TypeID, out IdentityTypes parsedType))
                newChar.npcType = parsedType;
            else
                Debug.LogWarning($"Unknown NPC Type ID: {typeData.TypeID}");

            newChar.npcTypeId = typeData.TypeID;
            newChar.isPass = typeData.isPass;

            // 지식 유형 할당
            newChar.knowledgeType = AssignKnowledgeType(typeData.TypeID, typeData.isPass);

            // 사용된 종족 목록에 추가 (가능한 경우)
            if (!string.IsNullOrEmpty(newChar.race) && !usedRaces.Contains(newChar.race))
                usedRaces.Add(newChar.race);
            else if (usedRaces.Count >= availableRaceCount)
                Debug.LogWarning("[LoadCharacterData] 사용 가능한 모든 종족을 사용했습니다. 중복이 허용됩니다.");

            dailyPool.Add(newChar);
        }

        return dailyPool;
    }

    /* 타입 및 패스 여부에 따른 지식 유형 판정 */
    private KnowledgeType AssignKnowledgeType(string typeId, bool isPass)
    {
        if (typeId == "T_DEMON" && isPass)
        {
            // 진짜 마족일 경우: knowledge pool에서 완전/불완전 여부를 하나씩 꺼내어 사용
            if (knowledgeImperfectPool == null || knowledgePoolIndex >= knowledgeImperfectPool.Count)
                RefillKnowledgePool();

            bool useImperfect = knowledgeImperfectPool[knowledgePoolIndex++];
            Debug.Log($"진짜 마족 NPC의 불완전한 정보 여부: {useImperfect}");
            if (useImperfect)
            {
                // 불완전한 정보인 경우 50:50으로 두가지 불완전 유형 중 하나 선택
                return (Random.value < 0.5f) ? KnowledgeType.MissingBasicInfo : KnowledgeType.FakeDailyInfo;
            }
            return KnowledgeType.PerfectTruth;
        }
        else if (typeId == "T_HUMAN" && !isPass)
        {
            // 인간일 경우 무조건 완전한 가짜 (기본 정보 부재 + 가짜 일차 정보)
            return KnowledgeType.CompleteFake;
        }

        // 그 외 타입(감사관, 뇌물꾼 등)은 기존 Pass 여부에 따라 기본값 할당
        return isPass ? KnowledgeType.PerfectTruth : KnowledgeType.CompleteFake;
    }
}
