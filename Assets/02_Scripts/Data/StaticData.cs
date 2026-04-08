using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StaticData
{
    public int normalModeDate;
    public int addMoney;                            // 자금 추가량

    public List<ItemData> itemDataList;             // 아이템 데이터 리스트
    public List<MemoData> memoDataList;             // 메모 데이터 리스트
    public MenualData menualData;                   // 매뉴얼 데이터
    public List<SuperiorLogData> superiorLogs;      // 상관 대사 로그 리스트

    /* 생성자 */
    public StaticData()
    {
        normalModeDate = 5;
        addMoney = 100;

        itemDataList = new List<ItemData>();
        memoDataList = new List<MemoData>();
        superiorLogs = new List<SuperiorLogData>();
    }

    /* 아이템 이름으로 검색 */
    public ItemData GetItemDataByName(string itemName)
    {
        return itemDataList.Find(item => item.name == itemName);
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
                itemDataList.Add(item);
                //Debug.Log($"아이템 데이터 {item.name}이(가) 로드되었습니다.");
            }
        }
        else
        {
            //Debug.LogError("아이템 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }

    /* 메모 데이터 로드 */
    public void LoadMemoData()
    {
        // 기존 데이터 초기화
        memoDataList.Clear();
        // Resources 폴더에서 메모 데이터 로드
        var memoData = Resources.LoadAll<MemoData>("Data/Memo");

        if(memoData != null)
        {
            foreach (var memo in memoData)
            {
                memoDataList.Add(memo);
                //Debug.Log($"메모 데이터 {memo.name}이(가) 로드되었습니다.");
            }
        }
        else
        {
            //Debug.LogError("메모 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }

    /* 메뉴얼 데이터 로드 */
    public void LoadMenualData()
    {
        // 기존 데이터 초기화
        menualData = null;
        // Resources 폴더에서 메뉴얼 데이터 로드
        menualData = Resources.Load<MenualData>("Data/Menual/00_Menual");

        if(menualData != null)
        {
            menualData = menualData;
            //Debug.Log($"메뉴얼 데이터 {menualData.menualContent.Length}개가 로드되었습니다.");
        }
        else
        {
            //Debug.LogError("메뉴얼 데이터를 로드할 수 없습니다. 경로를 확인해주세요.");
        }
    }
}
