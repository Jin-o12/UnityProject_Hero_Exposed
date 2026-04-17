/// <summary>
/// 아이템의 생성, 관리, 소멸을 담당하는 스크립트입니다.
/// 아이템의 생성과 소멸을 관리하며, 아이템이 플레이어에게 적용되는 효과를 관리합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    private static ItemManager _instance;
    public static ItemManager instance
    {
        get
        {
            if (_instance == null)
                _instance = FindFirstObjectByType<ItemManager>();
            return _instance;
        }
    }

    // 인벤토리가 변경될 때 UI가 갱신되도록 알리는 이벤트
    public static event Action OnInventoryChanged;
    private SessionData sessionData;


    void Start()
    {
        InitializeItemList();
    }

    private void InitializeItemList()
    {
    }

    public void initialize()
    {
        itemTableUI = FindFirstObjectByType<ItemTableUI>();
        shopUIManager = FindFirstObjectByType<ShopUIManager>();
        
        ShopUIManager.OnItemPurchased -= AddItem;
        ShopUIManager.OnItemPurchased += AddItem;
        ItemTableUI.OnItemClickedEvent -= UseItem;
        ItemTableUI.OnItemClickedEvent += UseItem;
    }

    /* 아이템 추가 */
    public void AddItem(ItemData newItem)
    {
        // 인벤토리가 가득 찼는지 확인
        if (DataManager.instance.sessionData.playerItems.Count >= DataManager.instance.sessionData.maxInventorySize)
        {
            Debug.Log("아이템 슬롯이 가득 찼습니다.");
            return;
        }
        
        // 인벤토리에 아이템 추가
        DataManager.instance.sessionData.playerItems.Add(newItem);
        Debug.Log($"{newItem.itemName}이(가) 인벤토리에 추가되었습니다.");
        // 아이템이 변동 되었음을 알리는 이벤트 호출
        OnInventoryChanged?.Invoke();
    }

    /* 아이템 사용 */
    public void UseItem(ItemData itemToUse)
    {
        if (!DataManager.instance.sessionData.playerItems.Contains(itemToUse))
        {
            Debug.Log("해당 아이템이 슬롯에 없습니다.");
            return;
        }

        // 아이템 효과 발동
        TriggerItemEffect(itemToUse);

        // 인벤토리에 아이템 제거
        DataManager.instance.sessionData.playerItems.Remove(itemToUse);
        Debug.Log($"{itemToUse.itemName}을(를) 사용했습니다.");

        // 아이템이 변동 되었음을 알리는 이벤트 호출
        OnInventoryChanged?.Invoke();

    }

    /* 실질적인 아이템 발동 로직 */
    private void TriggerItemEffect(ItemData item)
    {
        // 아이템 효과 발동 로직 구현
        switch (item.effects)
        {
            case ItemEffectType.IncreaseStress:
                NPCInteraction npcInteraction = FindFirstObjectByType<NPCInteraction>();
                if (npcInteraction == null)
                {
                    Debug.LogWarning("[ItemManager] NPCInteraction을 찾을 수 없어 stressThreshold를 올릴 수 없습니다.");
                    break;
                }
                // NPCInteraction에게 스트레스 수치 증가 요청
                npcInteraction.IncreaseStressThreshold(item.effectValue);
                break;
            case ItemEffectType.RevealTruth:
                Debug.Log($"상대방의 진실/거짓 여부에 대한 힌트를 제공합니다/isPass: {DataManager.instance.sessionData.nowNpcInfo.isPass}");
                break;
            case ItemEffectType.AddWorkTime:
                // 아이템 효과만큼 마족/인간 1:1 확률로 보너스 NPC를 추가
                for (int i = 0; i < item.effectValue; i++)
                    LoadCharacterData.instance.AddBonusNpc(DataManager.instance.sessionData);
                break;
            default:
                Debug.LogWarning("알 수 없는 아이템 효과입니다.");
                break;
        }
    }
}
