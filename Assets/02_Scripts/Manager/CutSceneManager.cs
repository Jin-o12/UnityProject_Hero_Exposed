/// <summary>
/// Cutscene들을 저장하고 상황에 맞춰 재생하는 관리자입니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CutData
{
    public Sprite cutImage;       
    
    [TextArea(3, 5)] 
    public string scriptText;     
    
    public float typingSpeed = 0.05f;
}

public enum CutSceneType
{
    Intro,
    Ending_Normal,  // 일반 엔딩 (아래의 조건을 충족하지 않고 일차 모두 클리어)
    Ending_Bribe,   // 뇌물 엔딩 (누적 뇌물 n원 이상)
    Ending_Ejects,  // 철권 통치 엔딩 (신뢰도 n점 이상일 시)
    Ending_Fire     // 해고 엔딩 (소지금이 0원 미만이 되었을 시)
}

public class CutSceneManager : MonoBehaviour
{
    public static CutSceneManager _instance;
    public static CutSceneManager instance => _instance;

    [Header("Cutscene References")]
    public CutscenePlayer cutscenePlayer;

    [Header("Cutscene Data")]
    public Dictionary<CutSceneType, List<CutData>> cutScenes;

    public List<CutData> currentCutScene;

    public void Initialize()
    {

    }

    /* 어떤 컷씬을 재생할지 선택 */
    public void ChooseCutScene(CutSceneType _cutTType)
    {
        currentCutScene = cutScenes[_cutTType];
    }
}
