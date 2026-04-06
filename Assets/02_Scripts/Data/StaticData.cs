using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticData
{
    public int normalModeDate;

    public List<ItemData> itemDataList;             // 아이템 데이터 리스트
    public List<MemoData> memoDataList;             // 메모 데이터 리스트
    public MenualData menualData;                   // 매뉴얼 데이터

    /* 생성자 */
    public StaticData()
    {
        normalModeDate = 2;

        itemDataList = new List<ItemData>();
        memoDataList = new List<MemoData>();
    }
}
