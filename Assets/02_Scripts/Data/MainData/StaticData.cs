using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StaticData
{
    public int normalModeDate;
    public int addMoney;                            // 자금 추가량
    public int dayTax;                              // 일차 세금

    // 신뢰도 포인트 변화량
    public int addTrustPoint;                 // 마족의 경우 신뢰 포인트 증감량
    public int addTrustPoint_Inspector;            // 감사관 검거의 경우 신뢰 포인트 증감량


    public List<ItemData> itemDataList;             // 아이템 데이터 리스트
    public List<MemoData> memoDataList;             // 메모 데이터 리스트
    public MenualData menualData;                   // 매뉴얼 데이터
    public List<SuperiorLogData> superiorLogs;      // 상관 대사 로그 리스트

    /* 생성자 */
    public StaticData()
    {
        normalModeDate = 5;
        addMoney = 100;
        dayTax = -200;

        // 신뢰도 포인트 변화량 초기화
        addTrustPoint = 5;
        addTrustPoint_Inspector = 20;

        itemDataList = new List<ItemData>();
        memoDataList = new List<MemoData>();
        superiorLogs = new List<SuperiorLogData>();
    }

    /* 아이템 이름으로 검색 */
    public ItemData GetItemDataByName(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return null;
        return itemDataList.FirstOrDefault(item => item.name == itemName);
    }

    /* 메모 이름으로 검색 */
    public MemoData GetMemoDataByName(string memoName)
    {
        if (string.IsNullOrEmpty(memoName)) return null;
        return memoDataList.FirstOrDefault(memo => memo.name == memoName);
    }

    /* 아이템 데이터 로드 */
    public void LoadItemData()
    {
        itemDataList.Clear();

        var itemData = Resources.LoadAll<ItemData>("Data/Item");

        if(itemData != null)
        {
            foreach (var item in itemData)
            {
                if (!itemDataList.Contains(item))
                    itemDataList.Add(item);
            }
        }
    }

    /* 메모 데이터 로드 */
    public void LoadMemoData()
    {
        memoDataList.Clear();
        var memoData = Resources.LoadAll<MemoData>("Data/Memo");

        if(memoData != null)
        {
            foreach (var memo in memoData)
            {
                if (!memoDataList.Contains(memo))
                    memoDataList.Add(memo);
            }
        }
    }

    /* 메뉴얼 데이터 로드 */
    public void LoadMenualData()
    {
        menualData = Resources.Load<MenualData>("Data/Menual/00_Menual");
    }
}
