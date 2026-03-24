using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string mainScene;
    [SerializeField] private string gameScene;
    [SerializeField] private string endScene;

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
