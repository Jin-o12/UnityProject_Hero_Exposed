/// <summary>
/// 아이템의 생성, 관리, 소멸을 담당하는 스크립트입니다.
/// 아이템의 생성과 소멸을 관리하며, 아이템이 플레이어에게 적용되는 효과를 관리합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void Awake()
    {
        itemTableUI = FindFirstObjectByType<ItemTableUI>();
        

        ShopUIManager.OnItemPurchased += AddItem; // 중앙 이벤트 매니저 구독
        ItemTableUI.OnItemClickedEvent += UseItem;
    }

    private void OnDestroy() // OnDisable 대신 오브젝트 파괴 시 해제
    {
        ShopUIManager.OnItemPurchased -= AddItem;
        ItemTableUI.OnItemClickedEvent -= UseItem;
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
        Debug.Log($"아이템 추가 시도: {newItem.itemName}");
        
        // 인벤토리에 아이템 추가
        for(int i=0; i<DataManager.instance.sessionData.playerItems.Length; i++)
        {
            if(DataManager.instance.sessionData.playerItems[i] == null)
            {
                DataManager.instance.sessionData.playerItems[i] = newItem;
                Debug.Log($"{newItem.itemName}이(가) 인벤토리에 추가되었습니다.");

                // 현재 씬에 따라 적절한 UI 업데이트 호출
                string currentSceneName = SceneManager.GetActiveScene().name;
                if (currentSceneName == "GameScene")
                {
                    if (itemTableUI != null) itemTableUI.UpdateUI();
                }
                else if (currentSceneName == "SettlementScene")
                {
                    shopUIManager = FindFirstObjectByType<ShopUIManager>();
                    if (shopUIManager != null) shopUIManager.UpdateInventoryUI();
                }
                return;
            }
        }
        
        Debug.Log("아이템 슬롯이 가득 찼습니다.");
        return;
    }
    /* 아이템 사용 */
    public void UseItem(ItemData itemToUse)
    {
        ItemData item = null;
        for (int i = 0; i < DataManager.instance.sessionData.playerItems.Length; i++)
        {
            if (DataManager.instance.sessionData.playerItems[i] == itemToUse)
            {
                item = DataManager.instance.sessionData.playerItems[i];
                break;
            }
        }

        if (item == null)
        {
            Debug.Log("해당 아이템이 슬롯에 없습니다.");
            return;
        }

        // 아이템 효과 발동
        TriggerItemEffect(itemToUse);

        // 인벤토리에 아이템 제거
        RemoveItem(itemToUse);
        Debug.Log($"{itemToUse.itemName}을(를) 사용했습니다.");

        // 아이템이 변동 되었음을 알리는 이벤트 호출
       itemTableUI.UpdateUI();
    }

    /* 실질적인 아이템 발동 로직 */
    private void TriggerItemEffect(ItemData item)
    {
        NPCChatManager npcChatManager = FindFirstObjectByType<NPCChatManager>();
        // 아이템 효과 발동 로직 구현
        switch (item.effects)
        {
            // 사용시 아이템 효과만큼 스트레스 수치 증가하는 아이템 효과 발동
            case ItemEffectType.IncreaseStress:
                if (npcChatManager == null)
                {
                    Debug.LogWarning("[ItemManager] NPCChatManager을 찾을 수 없어 stressThreshold를 올릴 수 없습니다.");
                    break;
                }
                // NPCChatManager에게 스트레스 수치 증가 요청
                npcChatManager.IncreaseStressThreshold(item.effectValue);
                break;
            // 아이템 사용 후 다음 질문에 반드시 진실을 말하는 아이템 효과 발동
            case ItemEffectType.RevealTruth:
                Debug.Log($"상대방의 진실/거짓 여부에 대한 힌트를 제공합니다/isPass: {DataManager.instance.sessionData.nowNpcInfo.isPass}");
                // 기존 프롬프트에서 반드시 진실을 말하라는 프롬프트가 추가
                npcChatManager = FindFirstObjectByType<NPCChatManager>();
                if (npcChatManager == null)
                {
                    Debug.LogWarning("[ItemManager] NPCChatManager을 찾을 수 없어 진실을 말하는 아이템 효과를 적용할 수 없습니다.");
                    break;
                }
                npcChatManager.SetNextResponseMustBeTruth();
                break;
            // 아이템 효과만큼 마족/인간 1:1 확률로 보너스 NPC를 추가하는 아이템 효과 발동
            case ItemEffectType.AddWorkTime:
                for (int i = 0; i < item.effectValue; i++)
                    LoadCharacterData.instance.AddBonusNpc(DataManager.instance.sessionData);
                break;
            default:
                Debug.LogWarning("알 수 없는 아이템 효과입니다.");
                break;
        }
    }

    /* 아이템 제거 */
    public void RemoveItem(ItemData itemToRemove)
    {
        // 인벤토리에 아이템 제거
        for (int i = 0; i < DataManager.instance.sessionData.playerItems.Length; i++)
        {
            if (DataManager.instance.sessionData.playerItems[i] == itemToRemove)
            {
                DataManager.instance.sessionData.playerItems[i] = null;
                // 아이템이 변동 되었음을 알리는 이벤트 호출
                OnInventoryChanged?.Invoke();
                Debug.Log($"{itemToRemove.itemName}이(가) 인벤토리에서 제거되었습니다.");
                break;
            }
        }
    }
}
