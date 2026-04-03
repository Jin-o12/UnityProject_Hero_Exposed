using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "MenualData", menuName = "StaticData/Menual")]
public class MenualData : ScriptableObject
{
    
    public MenualPage[] menualContent;             // 매뉴얼 페이지 내용 배열
}

[System.Serializable]
public class MenualPage
{
    [TextArea(1, 3)]
    public string title;                       // 매뉴얼 페이지 제목
    [TextArea(3, 20)]
    public string content;                     // 매뉴얼 페이지 내용
}