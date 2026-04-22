/// <summary>
/// 상점 UI를 관리하는 스크립트입니다.
/// 상점 UI의 요소들을 관리하고 아이템 구매 기능을 구현합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUIManager : DataConector, IPopupBase
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;                    // 창 닫기 버튼
    [SerializeField] private Button buyCigaretteButton;             // 담배 구매 버튼
    [SerializeField] private Button buyEnergyButton;                // 에너지 드링크 구매 버튼
    [SerializeField] private Button buyHypnosisAppButton;           // 최면 어플 구매 버튼

    [Header("Text References")]

    // 아이템 이름
    [SerializeField] private TMP_Text cigaretteNameText;           // 담배 이름 텍스트
    [SerializeField] private TMP_Text energyNameText;              // 에너지 드링크 이름 텍스트
    [SerializeField] private TMP_Text hypnosisAppNameText;         // 최면 어플 이름 텍스트

    // 아이템 가격
    [SerializeField] private TMP_Text cigarettePriceText;           // 담배 가격 텍스트
    [SerializeField] private TMP_Text energyPriceText;              // 에너지 드링크 가격 텍스트
    [SerializeField] private TMP_Text hypnosisAppPriceText;         // 최면 어플 가격 텍스트
    
    // 아이템 설명
    //[SerializeField] private TMP_Text cigaretteDescriptionText;     // 담배 설명 텍스트
    //[SerializeField] private TMP_Text energyDescriptionText;        // 에너지 드링크 설명 텍스트
    //[SerializeField] private TMP_Text hypnosisAppDescriptionText;   // 최면 어플 설명 텍스트

    // 그 외 정보 텍스트
    [SerializeField] private TMP_Text moneyText;                    // 플레이어의 현재 자금 텍스트
    //[SerializeField] private TMP_Text noticeText;                   // 구매 불가 시 안내 텍스트

    [Header("Item Images")]
    [SerializeField] private Image cigaretteImage;                   // 담배 이미지
    [SerializeField] private Image energyImage;                      // 에너지 드링크 이미지
    [SerializeField] private Image hypnosisAppImage;                 // 최면 어플 이미지

    [Header("Inventory Images")]
    [SerializeField] private Image[] inventoryImage;                // 인벤토리

    // 아이템 이름 상수
    string cigaretteName = "Cigarette";
    string energyDrinkName = "EnergyDrink";
    string hypnosisAppName = "HypnosisApp";

    // WaitForSeconds waitForSeconds = new WaitForSeconds(2f);
    // float noticeDisplayDuration = 2f;

    public static event Action<ItemData> OnItemPurchased; // 중앙 매니저 이벤트
    

    void Awake()
    {
        StaticData staticData = GetStaticData();

        /// 상점 UI 초기화 작업 ///
        
        // // 안내 텍스트 초기화
        // waitForSeconds = new WaitForSeconds(noticeDisplayDuration);

        // 에너지 드링크 텍스트 초기화
        energyNameText.text = $"{staticData.GetItemDataByName(energyDrinkName).itemName}";
        energyPriceText.text = $"{staticData.GetItemDataByName(energyDrinkName).price}G";
        //energyNameDescriptionText.text = staticData.GetItemDataByName(energyDrinkName).description;

        // 담배 텍스트 초기화
        cigaretteNameText.text = $"{staticData.GetItemDataByName(cigaretteName).itemName}";
        cigarettePriceText.text = $"{staticData.GetItemDataByName(cigaretteName).price}G";
        //cigaretteNameeDescriptionText.text = staticData.GetItemDataByName(cigaretteName).description;

        // 최면 어플 텍스트 초기화
        hypnosisAppNameText.text = $"{staticData.GetItemDataByName(hypnosisAppName).itemName}";
        hypnosisAppPriceText.text = $"{staticData.GetItemDataByName(hypnosisAppName).price}G";
        //hypnosisAppDescriptionText.text = staticData.GetItemDataByName(hypnosisAppName).description;

        // 아이템 이미지 초기화
        energyImage.sprite = staticData.GetItemDataByName(energyDrinkName).icon;
        cigaretteImage.sprite = staticData.GetItemDataByName(cigaretteName).icon;
        hypnosisAppImage.sprite = staticData.GetItemDataByName(hypnosisAppName).icon;

        UpdateMoneyText();
        UpdateInventoryUI();
    }

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
        buyCigaretteButton.onClick.AddListener(OnClickBuyCigarette);
        buyEnergyButton.onClick.AddListener(OnClickBuyEnergy);
        buyHypnosisAppButton.onClick.AddListener(OnClickBuyHypnosisApp); // 추가!
    }

    private void UpdateMoneyText()
    {
        moneyText.text = $"Money: ${GetSessionData().playerMoney}";
    }

    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }

    public void OnClickBuyCigarette()
    {
        ItemData cigarette = GetStaticData().GetItemDataByName(cigaretteName);
        PurchaseItem(cigarette);
    }

    public void OnClickBuyEnergy()
    {
        ItemData energy = GetStaticData().GetItemDataByName(energyDrinkName);
        PurchaseItem(energy);
    }

    public void OnClickBuyHypnosisApp()
    {
        ItemData hypnosisApp = GetStaticData().GetItemDataByName(hypnosisAppName);
        PurchaseItem(hypnosisApp);
    }

    private void PurchaseItem(ItemData item)
    {
        if (GetSessionData().playerMoney >= item.price && !GetSessionData().IsInventoryFull())
        {
            // 1. 실제 돈 차감 로직 추가
            GetSessionData().playerMoney -= item.price;
            UpdateMoneyText();
            NoticeBuySuccess();
            ShopUIManager.OnItemPurchased?.Invoke(item); // 중앙 매니저 이벤트 호출
        }
        else
        {
            NoticeBuyFailed();
        }
    }

    private void NoticeBuySuccess()
    {
        // 구매 완료시 피드백
    }

    private void NoticeBuyFailed()
    {
        // 구매 실패시 피드백
    }

    /* 인벤토리 UI 업데이트 */
    public void UpdateInventoryUI()
    {
        ItemData[] playerItems = GetSessionData().playerItems;

        for (int i = 0; i < playerItems.Length; i++)
        {
            // 안전 검사: inventoryImage 배열 범위를 벗어나면 건너뜁니다.
            if (i >= inventoryImage.Length) continue;

            ItemData item = playerItems[i];
            if (item != null && item.icon != null)
            {
                // 아이템이 있고 아이콘이 유효하면 아이콘 설정 및 불투명(알파=1)
                inventoryImage[i].sprite = item.icon;
                inventoryImage[i].color = new Color(1f, 1f, 1f, 1f);
            }
            else
            {
                // 아이템이 없거나 아이콘이 없으면 스프라이트 제거 및 투명(알파=0)
                inventoryImage[i].sprite = null;
                inventoryImage[i].color = new Color(1f, 1f, 1f, 0f);
            }
        }
    }
}
