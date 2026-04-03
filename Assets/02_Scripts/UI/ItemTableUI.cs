/// <summary>
/// 아이템이 배치되는 UI 테이블을 관리하는 스크립트입니다.
/// 아이템 슬롯에 아이템 이미지를 추가 및 제거하고, 아이템 클릭 시 아이템 효과를 발동을 관리합니다.
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ItemTableUI : MonoBehaviour
{
    public Transform[] itemSlots;               // 아이템 슬롯 위치를 지정

    // 인벤토리 변경 시 UI 업데이트 이벤트
    private void OnEnable()
    {
        ItemManager.OnInventoryChanged += UpdateUI;
    }
    
    private void OnDisable()
    {
        ItemManager.OnInventoryChanged -= UpdateUI;
    }

    public void OnItemClicked()
    {
        // 현재 클릭 된 UI 게임 오브젝트 가져오기
        GameObject clickedBtn = EventSystem.current.currentSelectedGameObject;
        // 셔셴 데이터에서 플레이어가 보유한 아이템 리스트 가져오기
        List<ItemData> items = DataManager.instance.sessionData.playerItems;
        // 클릭된 버튼 Transform과 동일한 아이템 슬롯을 찾음
        if (items.Count > 0)
        {
            foreach(Transform slot in itemSlots)
            {
                // 클릭된 버튼이 해당 슬롯과 일치하는지 확인
                if (slot == clickedBtn.transform)
                {   
                    // 일치한 슬롯의 인덱스 번호 가져오기
                    int index = System.Array.IndexOf(itemSlots, slot);
                    // 인덱스 번호가 아이템 리스트 범위 내에 있는지 확인
                    if (index < items.Count)
                    {
                        // 인덱스 번호에 해당하는 아이템 가져오기
                        ItemData selectedItem = items[index];
                        // 아이템 효과 발동
                        ItemManager.instance.UseItem(selectedItem);
                    }
                    break;
                }
            }
        }
    }

    private void UpdateUI()
    {
        // 셔셴 데이터에서 플레이어가 보유한 아이템 리스트 가져오기
        List<ItemData> items = DataManager.instance.sessionData.playerItems;
        Debug.Log($"현재 플레이어가 보유한 아이템 수: {items.Count}");
        // 아이템 슬롯 UI 업데이트 로직 구현
        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (i < items.Count)
            {
                // 아이템이 존재하는 경우 슬롯에 아이템 정보 표시
                itemSlots[i].GetComponent<Image>().sprite = items[i].image;
                itemSlots[i].gameObject.SetActive(true);
            }
            else
            {
                // 아이템이 없는 경우 슬롯 비활성화
                itemSlots[i].gameObject.SetActive(false);
            }
        }
    }
}
