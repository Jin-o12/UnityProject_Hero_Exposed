/// <summary>
/// 게임 시스템을 총괄하는 스크립트입니다.
/// 스테이지에서의 게임 플레이를 진행시키고 이에 요구되는 단발성 데이터들을 관리합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    /* 인스턴스화 */
    private static GameManager _instance;
    public static GameManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
    }
    
    [Header("Scenes Load")]
    [SerializeField] private string gameScene;

    /* 한 스테이지에 처리 할 인원들에 대한 정보 및 리스트 */
    private List<CharacterData> characterList = new List<CharacterData>();      // 대기중인 인원들 리스트
    private int maxCharNum;         // 이번 스테이지에서 처리할 인원
    private int nowCharIndex;       // 현쟈 인원 인덱스
    
    private int score;              // 총 점수
    private int addScore;           // 한 결과에 대한 점수

    private void Awake()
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
    }

    private void Start()
    {
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == gameScene)
        {
            initializeStage();
        }
    }

    /* 스테이지 시작 시 초기화 작업 */
    public void initializeStage()
    {
        // 인물 리스트 초기화
        characterList.Clear();

        // 파라미터 초기화
        nowCharIndex = 0;
        score = 0;

        // 임의로 전체 인원 지정 (추후 변경)
        maxCharNum = 5;
        // 정답 시 증가 점수 임의 지정
        addScore = 1;

        for(int i=0 ; i<maxCharNum ; i++)
        {
            characterList.Add(LoadCharacterData.instance.GenerateRandomCharacter());
            Debug.Log($"{characterList[i].idCard.name}의 데이터가 등록되었습니다.");
        }

        StartNextCharacterChat();
    }

    /* 결과 선택에 대해 pass는 true, eject는 false로 받아 정답 유무를 계산 */
    public void DecisionResult(bool _answer)
    {
        CharacterData nowChar = characterList[nowCharIndex];
        Debug.Log($"your answer is {_answer}, and identity is {nowChar.identity}");
        if((_answer && nowChar.identity=="Demon")||(!_answer && nowChar.identity=="Human"))
        {
            score += addScore;
            Debug.Log($"Add {addScore} Score, Now Score is {score}");
        }
        else
        {
            score -= addScore;
            Debug.Log($"Subtract {addScore} Score, Now Score is {score}");
        }

        nowCharIndex++;
        // 게임 종료 시
        if(nowCharIndex>=maxCharNum)
        {
            Debug.Log($"The Game is Over");
            CalculateResult();
            return;
        }
        // 인물이 남아 있을 시
        else
        {
            StartNextCharacterChat();
        }
    }

    private void StartNextCharacterChat()
    {
        CharacterData nextChar = characterList[nowCharIndex];
        ChatManager chatManager = FindFirstObjectByType<ChatManager>();

        if (chatManager != null)
        {
            // ChatManager의 초기화 함수 호출
            chatManager.InitAIChat(nextChar);
        }
        else
        {
            Debug.LogError("ChatManager가 GameManager에 연결되지 않았습니다!");
        }
    }

    /* 게임 종료시 정산 */
    private void CalculateResult()
    {
        SceneController.instance.TriggerGameOver();
    }
}
