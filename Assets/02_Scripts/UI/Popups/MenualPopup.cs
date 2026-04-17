using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenualPopup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button closeButton;            // 창 닫기 버튼
    [SerializeField] private Button prevButton;             // 왼쪽 페이지 버튼
    [SerializeField] private Button nextButton;             // 오른쪽 페이지 버튼

    [Header("Page Content")]
    [SerializeField] private TMP_Text leftPageTitleText;    // 왼쪽 페이지 제목 텍스트
    [SerializeField] private TMP_Text leftPageText;         // 왼쪽 페이지 텍스트
    [SerializeField] private TMP_Text rightPageTitleText;   // 오른쪽 페이지 제목 텍스트
    [SerializeField] private TMP_Text rightPageText;        // 오른쪽 페이지 텍스트

    [Header("Page Management")]
    [SerializeField] private List<MenualPage> pages;        // 페이지들을 담을 리스트
    private int currentPageIndex = 0;                       // 현재 페이지 인덱스

    void Awake()
    {

    }
    
    void Start()
    {
        // 이벤트 등록
        closeButton.onClick.AddListener(OnClickClose);  // 창 닫기 
        prevButton.onClick.AddListener(OnClickPrev);    // 왼쪽 페이지 넘기기
        nextButton.onClick.AddListener(OnClickNext);    // 오른쪽 페이지 넘기기

        // 초기 페이지 설정
        InitPagesText(GetStaticData()?.menualData);
    }

    private void InitPagesText()
    {
        MenualData menualData = DataManager.instance.staticData.menualData;
        // 모든 페이지를 내용 등록
        for (int i = 0; i < menualData.menualContent.Length ; i++)
        {
            pages.Add(menualData.menualContent[i]);
        }

        currentPageIndex = 0; // 첫 페이지(왼쪽 페이지)를 기준으로 하며, 편의상 1페이지를 인덱스 번호 0으로 설정
        UpdatePageText(); // 페이지 텍스트 초기화
    }

    private void UpdatePageText()
    {
        // 현재 페이지의 텍스트를 UI에 업데이트
        if (currentPageIndex >= 0 && currentPageIndex < pages.Count)
        {
            leftPageTitleText.text = pages[currentPageIndex].title;
            leftPageText.text = pages[currentPageIndex].content;
            rightPageTitleText.text = pages[currentPageIndex + 1].title;
            rightPageText.text = pages[currentPageIndex + 1].content;
        }
    }

    private void OnClickClose()
    {
        UIManager.instance.ClosePopup();
    }

    private void OnClickPrev()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex -= 2; // 이전 페이지로 이동
            UpdatePageText(); // 페이지 텍스트 갱신
        }
    }

    private void OnClickNext()
    {
        if (currentPageIndex < pages.Count - 1)
        {
            currentPageIndex += 2; // 다음 페이지로 이동
            UpdatePageText(); // 페이지 텍스트 갱신
        }
    }
}