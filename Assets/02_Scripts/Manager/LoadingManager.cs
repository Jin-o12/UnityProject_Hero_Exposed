using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    /* 싱글톤 인스턴스 */
    private static LoadingManager _instance;
    public static LoadingManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LoadingManager>();
            }
            return _instance;
        }
    }

    // LoadingManager를 통한 정상 로딩 플로우가 완료되었는지 여부. 중복 초기화를 방지합니다.
    public static bool InitializedViaManager { get; private set; } = false;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 새 플레이 세션 시작 시 플래그 초기화
        InitializedViaManager = false;
    }

    // 외부에서 호출하는 로딩 함수
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneProcess(sceneName));
    }

    private IEnumerator LoadSceneProcess(string nextScene)
    {
        // 비동기 씬 로드 시작
        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false; 

        // 씬 로드 대기 (90% 진행 시점까지)
        while (op.progress < 0.9f)
        {
            yield return null;
        }

        // 씬 전환 허가
        op.allowSceneActivation = true;

        // 완전히 씬 전환이 끝날 때까지 대기 (이 시점에서 새 씬의 Awake/Start 모두 완료됨)
        while (!op.isDone)
        {
            yield return null;
        }

        // 씬이 완전히 활성화된 이후 초기화 수행 (FindFirstObjectByType 등 안전하게 사용 가능)
        if (nextScene == "GameScene")
        {
            // 게임 시작 전 초기화 로직
            DataManager.instance.ClearSessionData();
            GameManager.instance.initializeStage();
            UIManager.instance.InitGameUIManager();

            // 정상 플로우 완료 플래그 설정
            InitializedViaManager = true;

            // 씬을 불러온 뒤 페이드 인
            VFXEvents.OnFadeIn?.Invoke(1f, 0f, null);
        }
    }
}
