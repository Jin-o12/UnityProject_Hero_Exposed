/// <summary>
/// 게임 내 모든 씬을 총괄하는 스크립트입니다.
/// 씬 전환 기능을 제공합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneController : MonoBehaviour
{
    /* 인스턴스화 */
    private static SceneController _instance;
    public static SceneController instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SceneController>();
            }
            return _instance;
        }
    }

    [Header("Scenes")]
    [SerializeField] private string mainScene;          // 메인 씬
    [SerializeField] private string gameScene;          // 게임 씬
    [SerializeField] private string cutScene;        // 엔딩 컷씬
    [SerializeField] private string settlementScene;    // 정산 씬
    [SerializeField] private string endScene;           // 엔딩 씬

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

    public void OnEnable()
    {
        // 공통 UI 이벤트 연결 (DataConector 경유)
        DataConector.OnStartGameRequested += IntroCutSceneLoad;
        DataConector.OnLoadGameRequested += GameSceneLoad;
        DataConector.OnLoadEndRequested += GameOverSceneLoad;
        DataConector.OnQuitRequested += QuitGame;
        DataConector.OnReturnToMainMenuRequested += MainSceneLoad;

        // 게임 종료 화면 UI 이벤트
        EndUIManager.OnMainMenuRequested += MainSceneLoad;
        EndUIManager.OnQuitRequested += QuitGame;
    }

    public void OnDisable()
    {
        // 공통 UI 이벤트 연결 해제
        DataConector.OnStartGameRequested -= IntroCutSceneLoad;
        DataConector.OnLoadGameRequested -= GameSceneLoad;
        DataConector.OnLoadEndRequested -= GameOverSceneLoad;
        DataConector.OnQuitRequested -= QuitGame;
        DataConector.OnReturnToMainMenuRequested -= MainSceneLoad;

        EndUIManager.OnMainMenuRequested -= MainSceneLoad;
        EndUIManager.OnQuitRequested -= QuitGame;
    }

    // 공용 비동기 로딩 호출 함수 (LoadingManager 캔버스 오버레이 활용)
    public void LoadSceneWithLoading(string targetSceneName)
    {
        LoadingManager.instance.LoadScene(targetSceneName);
    }

    // 메인화면 로드
    public void MainSceneLoad()
    {
        SceneManager.LoadScene(mainScene);
    }

    // 인트로 컷씬 로드
    public void IntroCutSceneLoad()
    {
        CutSceneManager.instance.ChooseCutScene(CutSceneType.Intro);
        SceneManager.LoadScene(cutScene, LoadSceneMode.Single);
    }

    // 스테이지 로드
    public void GameSceneLoad()
    {
        if (!DataManager.instance.LoadData())
        {
            Debug.LogWarning("저장된 게임이 없습니다.");
            return;
        }
        Debug.Log("저장된 게임을 불러왔습니다.");
        
        // 1. 페이드 아웃 (화면 어두워짐)
        // VFXEvents.OnFadeOut?.Invoke(1f, 0f, () => 
        // {
        //     // 2. 페이드 아웃이 완료되면 텍스트 출력 (현재 Day 값을 넘겨줌)
        //     int currentDay = DataManager.instance.sessionData.DayState;
        //     VFXEvents.OnShowDayText?.Invoke(currentDay, () => 
        //     {
                LoadingManager.instance.LoadScene(gameScene);
        //     });
        // });
    }

    public void GameSceneLoadWithoutFade()
    {
        SceneManager.LoadScene(gameScene);
    }

    // 엔딩 컷씬 로드
    public void EndCutSceneLoad()
    {
        SceneManager.LoadScene(cutScene, LoadSceneMode.Single);
    }

    public void SettlementSceneLoad()
    {
        SceneManager.LoadScene(settlementScene, LoadSceneMode.Single);
    }

    public void GameOverSceneLoad()
    {
        SceneManager.LoadScene(endScene, LoadSceneMode.Single);
    }

    // 게임 종료 버튼
    public void QuitGame()
    {
        Debug.Log("게임을 종료합니다.");

        #if UNITY_EDITOR
            // 에디터의 플레이 모드 종료
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // 빌드 환경 게임 종료
            Application.Quit();
        #endif
    }
}
