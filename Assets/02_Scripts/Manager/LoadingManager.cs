using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public static string nextScene = "GameScene";   // 목적지 씬의 이름

    private void Start()
    {
        // 씬 로딩 시작
        StartCoroutine(LoadSceneProcess());
    }

    private IEnumerator LoadSceneProcess()
    {
        // 1. 비동기 씬 로드 시작 (목적지 씬 데이터를 메모리에 올리기 시작)
        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false; // 로딩이 완료되어도 (90%) 바로 씬 전환되지 않도록 보류

        // 2. 씬 데이터가 최소 90% 호출 완료될 때까지 대기
        while (op.progress < 0.9f)
        {
            yield return null;
        }

        // 3. 게임 씬으로 넘어가는 경우 비동기로 무거운 초기화 로직 수행
        if (nextScene == "GameScene")
        {
            if (GameManager.instance != null)
            {
                // GameManager 초기화 로직
                GameManager.instance.initializeStage();
                yield return null; // 연산 이후 한 프레임 대기하여 과부하 완충
            }
        }

        // 4. 모든 데이터 처리 및 초기화 로직이 안전하게 끝난 뒤, 모아둔 데이터를 들고 대상 씬으로 완전 진입
        op.allowSceneActivation = true;
    }
}
