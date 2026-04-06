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

    [Header("Text References")]
    [SerializeField] private TMP_Text cigarettePriceText;           // 담배 가격 텍스트
    [SerializeField] private TMP_Text cigaretteDescriptionText;     // 담배 설명 텍스트
    [SerializeField] private TMP_Text energyPriceText;              // 에너지 드링크 가격 텍스트
    [SerializeField] private TMP_Text energyDescriptionText;        // 에너지 드링크 설명 텍스트
    [SerializeField] private TMP_Text moneyText;                    // 플레이어의 현재 자금 텍스트
    [SerializeField] private TMP_Text noticeText;                   // 구매 불가 시 안내 텍스트

    string cigaretteName = "Cigarette";
    string energyDrinkName = "EnergyDrink";
    WaitForSeconds waitForSeconds = new WaitForSeconds(2f);
    float noticeDisplayDuration = 2f;
    public static Action<ItemData> AddItemToInventory; // 아이템을 인벤토리에 추가하는 이벤트

    void Awake()
    {
        StaticData staticData = GetStaticData();
        // 안내 텍스트 초기화
        waitForSeconds = new WaitForSeconds(noticeDisplayDuration);

        // 초기화 작업
        buyCigaretteButton.GetComponentInChildren<Image>().sprite = staticData.GetItemDataByName(cigaretteName).icon;
        buyEnergyButton.GetComponentInChildren<Image>().sprite = staticData.GetItemDataByName(energyDrinkName).icon;

        // 담배 텍스트 초기화
        cigarettePriceText.text = $"${staticData.GetItemDataByName(cigaretteName).price}$";
        cigaretteDescriptionText.text = staticData.GetItemDataByName(cigaretteName).description;

        // 에너지 드링크 텍스트 초기화
        energyPriceText.text = $"${staticData.GetItemDataByName(energyDrinkName).price}$";
        energyDescriptionText.text = staticData.GetItemDataByName(energyDrinkName).description;

        UpdateMoneyText();
    }

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
        buyCigaretteButton.onClick.AddListener(OnClickBuyCigarette);
        buyEnergyButton.onClick.AddListener(OnClickBuyEnergy);
    }

    private void UpdateMoneyText()
    {
        moneyText.text = $"Money: ${GetSessionData().playerMoney}";
    }

    private void OnClickClose()
    {
        ((IPopupBase)this).ClosePopup();
    }

    private void OnClickBuyCigarette()
    {
        ItemData cigarette = GetStaticData().GetItemDataByName(cigaretteName);

        if (GetSessionData().playerMoney >= cigarette.price)
        {
            AddItemToInventory?.Invoke(cigarette);
            UpdateMoneyText();
            ShowNotice($"{cigaretteName} 구매 완료");
        }
        else
        {
            ShowNotice("돈이 부족합니다");
        }
    }

    private void OnClickBuyEnergy()
    {
        ItemData energy = GetStaticData().GetItemDataByName(energyDrinkName);

        if (GetSessionData().playerMoney >= energy.price)
        {

            AddItemToInventory?.Invoke(energy);
            UpdateMoneyText();
            ShowNotice($"{energyDrinkName} 구매 완료");
        }
        else
        {
            ShowNotice("돈이 부족합니다");
        }
    }

    /* 안내 텍스트 표시 */
    private void ShowNotice(string message)
    {
        noticeText.text = message;
        noticeText.gameObject.SetActive(true);
        StartCoroutine(HideNoticeAfterDelay());
    }

    private IEnumerator HideNoticeAfterDelay()
    {
        yield return waitForSeconds;
        noticeText.gameObject.SetActive(false);
    }
}
