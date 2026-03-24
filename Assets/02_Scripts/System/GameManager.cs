using System.Collections;
using System.Collections.Generic;
using UnityEngine;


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

    /* 한 스테이지에 처리 할 인원들에 대한 정보 및 리스트 */
    private List<CharacterData> characterList = new List<CharacterData>();      // 대기중인 인원들 리스트
    private int nowCharIndex;
    
    private int score;              // 총 점수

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

        // 파라미터 초기화
        nowCharIndex = 0;
        score = 0;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }

    public void DecisionResult(bool _answer)
    {
        if(_answer)
        {

        }
    }
}
