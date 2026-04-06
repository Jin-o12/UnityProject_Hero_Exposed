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

    [Header("Components")]
    [SerializeField] private ItemTableUI itemTableUI;
    [SerializeField] private ShopUIManager shopUIManager;

    private SessionData sessionData;
    private static Action OnInventoryChanged; // 인벤토리 변경 이벤트

    private void OnEnable()
    {
        ItemTableUI.OnItemClickedEvent += UseItem; // 아이템 클릭 이벤트 구독
        ShopUIManager.AddItemToInventory += AddItem; // 상점에서 아이템 구매 시 인벤토리에 추가하는 정적 이벤트 구독

    }

    private void OnDisable()
    {
        ItemTableUI.OnItemClickedEvent -= UseItem; // 아이템 클릭 이벤트 구독 해제
        ShopUIManager.AddItemToInventory -= AddItem; // 상점에서 아이템 구매 시 인벤토리에 추가하는 정적 이벤트 구독 해제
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
        itemTableUI.UpdateUI();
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
                NPCChatManager npcChatManager = FindFirstObjectByType<NPCChatManager>();
                if (npcChatManager == null)
                {
                    Debug.LogWarning("[ItemManager] NPCChatManager을 찾을 수 없어 stressThreshold를 올릴 수 없습니다.");
                    break;
                }
                // NPCChatManager에게 스트레스 수치 증가 요청
                npcChatManager.IncreaseStressThreshold(item.effectValue);
                break;
            case ItemEffectType.RevealTruth:
                Debug.Log($"상대방의 진실/거짓 여부에 대한 힌트를 제공합니다/isFake: {DataManager.instance.sessionData.nowNpcInfo.isFake}");
                break;
            case ItemEffectType.AddWorkTime:
                DataManager.instance.sessionData.maxNpcNum += item.effectValue; // 아이템 효과만큼 최대 NPC 수 증가
                break;
            default:
                Debug.LogWarning("알 수 없는 아이템 효과입니다.");
                break;
        }
    }
}
