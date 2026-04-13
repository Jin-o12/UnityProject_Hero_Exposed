/// <summary>
/// 게임 내 모든 씬을 총괄하는 스크립트입니다.
/// 씬 전환 기능을 제공합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    [SerializeField] private string loadingScene;       // 로딩 씬 (추가됨)
    [SerializeField] private string mainScene;          // 메인 씬
    [SerializeField] private string introCutScene;      // 인트로 컷씬
    [SerializeField] private string gameScene;          // 게임 씬
    [SerializeField] private string endCutScene;        // 엔딩 컷씬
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
        DataConector.OnQuitRequested += QuitGame;

        // 게임 종료 화면 UI 이벤트
        EndUIManager.OnStartGameRequested += IntroCutSceneLoad;
        EndUIManager.OnMainMenuRequested += MainSceneLoad;
        EndUIManager.OnQuitRequested += QuitGame;
    }

    public void OnDisable()
    {
        // 공통 UI 이벤트 연결 해제
        DataConector.OnStartGameRequested -= IntroCutSceneLoad;
        DataConector.OnLoadGameRequested -= GameSceneLoad;
        DataConector.OnQuitRequested -= QuitGame;

        EndUIManager.OnStartGameRequested -= IntroCutSceneLoad;
        EndUIManager.OnMainMenuRequested -= MainSceneLoad;
        EndUIManager.OnQuitRequested -= QuitGame;
    }

    // 공용 비동기 로딩 호출 함수 (특정 씬으로 넘어가기 전 LoadingScene 경유)
    public void LoadSceneWithLoading(string targetSceneName)
    {
        // 1. LoadingManager에 목적지 씬 이름 전달
        LoadingManager.nextScene = targetSceneName;
        // 2. LoadingScene으로 즉시 이동 (여기서부터는 LoadingManager가 제어)
        SceneManager.LoadScene(loadingScene, LoadSceneMode.Single);
    }

    // 메인화면 로드
    public void MainSceneLoad()
    {
        SceneManager.LoadScene(mainScene);
    }

    // 인트로 컷씬 로드
    public void IntroCutSceneLoad()
    {
        SceneManager.LoadScene(introCutScene, LoadSceneMode.Single);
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
        
        // 기존 씬 전환 방식을 비동기 로딩 방식으로 교체 (LoadingScene 경유)
        LoadSceneWithLoading(gameScene);
    }

    // 엔딩 컷씬 로드
    public void EndCutSceneLoad()
    {
        SceneManager.LoadScene(endCutScene, LoadSceneMode.Single);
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
