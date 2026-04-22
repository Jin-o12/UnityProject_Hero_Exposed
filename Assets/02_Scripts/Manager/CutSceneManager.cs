/// <summary>
/// Cutscene들을 저장하고 상황에 맞춰 재생하는 관리자입니다.
/// CutScene 씬에 진입하면 씬 내의 CutscenePlayer를 찾아 컷씬을 재생합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutSceneManager : MonoBehaviour
{
    #region Singleton
    private static CutSceneManager _instance;
    public static CutSceneManager instance => _instance;
    #endregion

    [Header("Cutscene Player (런타임에 자동 할당)")]
    private CutscenePlayer cutscenePlayer;

    [Header("Cutscene Data")]
    [SerializeField] private List<CutsceneStep> cutscenes;

    // 씬 전환 전에 예약된 컷씬 타입 (씬 로드 후 자동 재생)
    private CutSceneType? pendingCutType = null;

    private void Awake()
    {
        if (_instance == null)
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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "CutScene")
        {
            Initialize();
        }
    }

    private void Initialize()
    {
        // 현재 씬의 CutscenePlayer를 자동으로 찾아 할당
        cutscenePlayer = FindFirstObjectByType<CutscenePlayer>();

        if (cutscenePlayer == null)
        {
            Debug.LogWarning("[CutSceneManager] CutscenePlayer를 찾을 수 없습니다.");
            return;
        }

        // 씬 전환 전에 예약된 컷씬이 있으면 자동 재생
        if (pendingCutType.HasValue)
        {
            ChooseCutScene(pendingCutType.Value);
            pendingCutType = null;
        }
    }

    /* 어떤 컷씬을 재생할지 선택하여 재생 */
    public void ChooseCutScene(CutSceneType cutType)
    {
        // CutscenePlayer가 없으면 씬 로드 후 재생하도록 예약만 하고 종료
        if (cutscenePlayer == null)
        {
            pendingCutType = cutType;
            return;
        }

        var selectedCutscene = cutscenes.Find(c => c.sceneType == cutType);

        if (selectedCutscene == null)
        {
            Debug.LogWarning($"[CutSceneManager] {cutType} 타입의 컷씬을 찾을 수 없습니다.");
            return;
        }

        PlayCutscene(selectedCutscene);
    }

    private void PlayCutscene(CutsceneStep cutscene)
    {
        cutscenePlayer.PlayCutscene(cutscene);
    }

    // ==========================
    // 테스트용: 키보드 입력으로 컷씬 재생
    // 1: Intro / 2: Ending_Normal / 3: Ending_Bribe / 4: Ending_Ejects / 5: Ending_Fire
    // ==========================
    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Alpha1)) ChooseCutScene(CutSceneType.Intro);
    //     if (Input.GetKeyDown(KeyCode.Alpha2)) ChooseCutScene(CutSceneType.Ending_Normal);
    //     if (Input.GetKeyDown(KeyCode.Alpha3)) ChooseCutScene(CutSceneType.Ending_Bad);
    //     if (Input.GetKeyDown(KeyCode.Alpha4)) ChooseCutScene(CutSceneType.Ending_True);
    //     if (Input.GetKeyDown(KeyCode.Alpha5)) ChooseCutScene(CutSceneType.Ending_Fire);
    // }
}
