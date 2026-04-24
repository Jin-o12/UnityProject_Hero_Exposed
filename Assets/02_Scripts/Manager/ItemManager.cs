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

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip drinkUseClip;        // 음료 아이템 사용 시 효과음
    [SerializeField] private AudioClip cigaretteUseClip;        // 담배 아이템 사용 시 효과음
    [SerializeField] private AudioClip phoneUseClip;        // 휴대폰 아이템 사용 시 효과음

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
        audioSource = GetComponent<AudioSource>();
        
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
    public void UseItem(int slotIndex)
    {
        var playerItems = DataManager.instance.sessionData.playerItems;

        // 인덱스 유효성 검사
        if (slotIndex < 0 || slotIndex >= playerItems.Length)
        {
            Debug.LogWarning($"[ItemManager] 유효하지 않은 슬롯 인덱스입니다: {slotIndex}");
            return;
        }

        ItemData item = playerItems[slotIndex];
        if (item == null)
        {
            Debug.Log("해당 슬롯에 아이템이 없습니다.");
            return;
        }

        // 아이템 효과 발동 (선택된 슬롯의 아이템 사용)
        TriggerItemEffect(item);

        // 해당 슬롯의 아이템 제거
        RemoveItemAt(slotIndex);
        Debug.Log($"{item.itemName}을(를) 사용했습니다.");

        // UI 갱신
        if (itemTableUI != null) itemTableUI.UpdateUI();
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
                // 담배 아이템 사용 효과음 재생
                audioSource.PlayOneShot(cigaretteUseClip);
                // NPCChatManager에게 스트레스 수치 증가 요청
                npcChatManager.IncreaseStressThreshold(item.effectValue);
                break;
            // 아이템 사용 후 다음 질문에 반드시 진실을 말하는 아이템 효과 발동
            case ItemEffectType.RevealTruth:
                Debug.Log($"상대방의 진실/거짓 여부에 대한 힌트를 제공합니다/isPass: {DataManager.instance.sessionData.nowNpcInfo.isPass}");
                // 기존 프롬프트에서 반드시 진실을 말하라는 프롬프트가 추가
                audioSource.PlayOneShot(phoneUseClip); // 휴대폰 아이템 사용 효과음 재생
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
                audioSource.PlayOneShot(drinkUseClip); // 음료 아이템 사용 효과음 재생
                for (int i = 0; i < item.effectValue; i++)
                    LoadCharacterData.instance.AddBonusNpc(DataManager.instance.sessionData);
                break;
            default:
                Debug.LogWarning("알 수 없는 아이템 효과입니다.");
                break;
        }
    }

    /* 아이템 제거 (슬롯 인덱스 기반) */
    public void RemoveItemAt(int index)
    {
        var playerItems = DataManager.instance.sessionData.playerItems;
        if (index < 0 || index >= playerItems.Length) return;

        ItemData removed = playerItems[index];
        playerItems[index] = null;
        // 아이템이 변동 되었음을 알리는 이벤트 호출
        OnInventoryChanged?.Invoke();
        Debug.Log($"{removed?.itemName}이(가) 인벤토리에서 제거되었습니다.");
    }
}
