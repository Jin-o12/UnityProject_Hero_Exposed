using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;                // 창 닫기 버튼
    [SerializeField] private Button buyCigaretteButton;         // 담배 구매 버튼
    [SerializeField] private Button buyEnergyButton;            // 에너지 드링크 구매 버튼

    [Header("Text References")]
    //[SerializeField] private TMP_Text cigarettePriceText;           // 담배 가격 텍스트
    [SerializeField] private TMP_Text cigaretteDescriptionText;     // 담배 설명 텍스트
    //[SerializeField] private TMP_Text energyPriceText;              // 에너지 드링크 가격 텍스트
    [SerializeField] private TMP_Text energyDescriptionText;        // 에너지 드링크 설명 텍스트
    [SerializeField] private TMP_Text moneyText;                    // 플레이어의 현재 자금 텍스트

    string cigaretteName = "Cigarette";
    string energyDrinkName = "EnergyDrink";

    void Awake()
    {
        // 초기화 작업
        buyCigaretteButton.GetComponentInChildren<Image>().sprite = DataManager.instance.GetItemDataByName(cigaretteName).icon;
        buyEnergyButton.GetComponentInChildren<Image>().sprite = DataManager.instance.GetItemDataByName(energyDrinkName).icon;

        // 담배 텍스트 초기화
        //cigarettePriceText.text = $"${DataManager.instance.GetItemDataByName(cigaretteName).price}";
        cigaretteDescriptionText.text = DataManager.instance.GetItemDataByName(cigaretteName).description;

        // 에너지 드링크 텍스트 초기화
        //energyPriceText.text = $"${DataManager.instance.GetItemDataByName(energyDrinkName).price}";
        energyDescriptionText.text = DataManager.instance.GetItemDataByName(energyDrinkName).description;
    }

    void Start()
    {
        closeButton.onClick.AddListener(OnClickClose);
        buyCigaretteButton.onClick.AddListener(OnClickBuyCigarette);
        buyEnergyButton.onClick.AddListener(OnClickBuyEnergy);
    }

    private void UpdateMoneyText()
    {
        moneyText.text = $"Money: ${DataManager.instance.sessionData.playerMoney}";
    }

    private void OnClickClose()
    {
        UIManager.instance.ClosePopup();
    }

    private void OnClickBuyCigarette()
    {
        ItemData cigarette = DataManager.instance.GetItemDataByName(cigaretteName);
        ItemManager.instance.AddItem(cigarette);
    }

    private void OnClickBuyEnergy()
    {
        ItemData energy = DataManager.instance.GetItemDataByName(energyDrinkName);
        ItemManager.instance.AddItem(energy);
    }
}
