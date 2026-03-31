using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticData
{
    public List<ItemData> itemDataList;             // 아이템 데이터 리스트

    /* 생성자 */
    public StaticData()
    {
        itemDataList = new List<ItemData>();
    }

    /* 아이템 데이터 추가 */
    public void AddItemData(ItemData data)
    {
        itemDataList.Add(data);
    }
}
