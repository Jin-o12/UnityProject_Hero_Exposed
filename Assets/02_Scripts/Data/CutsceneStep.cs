using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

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

    public LocalizedString localizedScript;
}

[System.Serializable]
public enum CutSceneType
{
    Intro,
    Ending_Normal,  // 이달의 우수 사축 엔딩     (뇌물 부족, 신뢰도 충족)
    Ending_Bad,     // 카르텔                  (뇌물 충족, 신뢰도 부족)
    Ending_True,    // 영앤 리치 엔딩           (뇌물 충족, 신뢰도 충족)
    Ending_Fire     // 해고 엔딩               (뇌물 부족, 신뢰도 부족 혹은 5일차 이하에서 소지 금액 부족)
}
