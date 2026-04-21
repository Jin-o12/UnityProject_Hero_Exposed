using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CutsceneStep", menuName = "StaticData/CutsceneStep")]
public class CutsceneStep: ScriptableObject
{
    public CutSceneType sceneType;
    public List<CutData> cutScene;
    public AudioClip backgroundMusic;
}

[System.Serializable]
public class CutData
{
    public Sprite cutImage;
    
    [TextArea(3, 5)] 
    public string scriptText;
}

[System.Serializable]
public enum CutSceneType
{
    Intro,
    Ending_Normal,  // 일반 엔딩 (아래의 조건을 충족하지 않고 일차 모두 클리어)
    Ending_Bribe,   // 뇌물 엔딩 (누적 뇌물 n원 이상)
    Ending_Ejects,  // 철권 통치 엔딩 (신뢰도 n점 이상일 시)
    Ending_Fire     // 해고 엔딩 (소지금이 0원 미만이 되었을 시)
}