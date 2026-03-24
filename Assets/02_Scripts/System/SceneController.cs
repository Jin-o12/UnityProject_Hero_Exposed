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
    [SerializeField] private string mainScene;
    [SerializeField] private string gameScene;
    [SerializeField] private string endScene;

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
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void OnStartButton()
    {
        SceneManager.LoadScene(gameScene);
    }
}
