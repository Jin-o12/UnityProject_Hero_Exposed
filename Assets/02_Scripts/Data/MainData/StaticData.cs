using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StaticData
{
    // 현재 게임의 상황과 관련된 변수
    public int normalModeDate;                      // 일반 모드의 최대 날짜

    // 결과에 따른 자금 변경 수치
    public int addMoney;                            // 자금 추가량
    public int addMoney_Smuggler;                   // 밀수업자와 거래 시 자금 추가량
    public int addMoney_Inspector;                  // 감사관 검거 시 자금 추가량
    public int dayTax;                              // 일차 세금

    // 신뢰도 포인트 변화량
    public int addTrustPoint;                      // 인간/마족을 맞출 경우 신뢰 포인트 증감량
    public int addTrustPoint_Smuggler;             // 밀수업자 검거의 경우 신뢰 포인트 증감량
    public int addTrustPoint_Inspector;            // 감사관 검거의 경우 신뢰 포인트 증감량

    public List<ItemData> itemDataList;             // 아이템 데이터 리스트
    public List<MemoData> memoDataList;             // 메모 데이터 리스트
    public MenualData menualData;                   // 매뉴얼 데이터
    public List<SuperiorLogData> superiorLogs;      // 상관 대사 로그 리스트

    // 엔딩 조건
    public int brideThreshold = 2000;               // 뇌물 수수 엔딩 조건 수치
    public int ejectsThreshold = 15;                 // 철통 방어 엔딩 조건 수치

    /* 생성자 */
    public StaticData()
    {
        // 일반 모드의 날짜 수 초기화
        normalModeDate = 5;

        // 자금 변화량 초기화
        addMoney = 100;
        addMoney_Smuggler = 500;
        addMoney_Inspector = 150;
        
        // 일일 세금 초기화
        dayTax = -200;

        // 신뢰도 포인트 변화량 초기화
        addTrustPoint = 1;
        addTrustPoint_Smuggler = 3;
        addTrustPoint_Inspector = 5;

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
