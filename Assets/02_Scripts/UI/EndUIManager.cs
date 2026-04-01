using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndUIManager : MonoBehaviour
{
    /* 게임 시작 버튼 */
    public void OnReStartButton()
    {
        SceneController.instance.IntroCutSceneLoad();
    }

    /* 게임 시작 버튼 */
    public void OnMainMenuButton()
    {
        SceneController.instance.MainSceneLoad();
    }

    /* 게임 종료 버튼 */
    public void OnQuitButton()
    {
        SceneController.instance.QuitGame();
    }
}
