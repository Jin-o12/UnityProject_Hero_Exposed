using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class SettlementController : MonoBehaviour
{
    [Header("Window & Panels")]
    public GameObject pnlSettlementBox;      
    public GameObject pnlObjectionPopup;     
    public GameObject pnlShopUI;             

    [Header("UI Text")]
    public TextMeshProUGUI txtSettlementLog; 

    [Header("Desktop Icons & Buttons")]
    public Button btnSettleIcon;             
    public Button btnShopIcon;               
    
    // [추가] 색상을 변경할 대상 이미지
    public Image imgSettleIcon;              
    public Image imgShopIcon;                

    [Header("Settlement Window Buttons")]
    public Button btnCloseSettlement;        
    public Button btnObjection;              
    public Button btnLeaveWork;                 // 다음 일자
    public Button btnClosePopup;                // 팝업 닫기

    [Header("Audio Settings")]
    public AudioSource bgmSource;            
    public AudioSource sfxSource;            
    public AudioClip clipClick;              
    public AudioClip clipDoubleClick;        
    public AudioClip clipError;              

    [Header("Settings & Colors")]
    public float typingSpeed = 0.05f;
    public string nextSceneName = "MainScene"; 
    
    // [추가] OS 아이콘 선택 효과 색상 (기본: 하얀색 / 선택 시: 약간 푸르스름한 회색)
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(0.6f, 0.6f, 0.8f, 1f);

    // 정산 화면 출력 언어 한글/영어
    private readonly string[] logTextKR = new string[]{"일 일  정 산", 
                                                        "성공 보수", 
                                                        "뇌물 수수",
                                                        "세금",
                                                        "최종 잔액"};
    
    private readonly string[] logTextEN = new string[]{"Daily Settlement", 
                                                    "Success Fee", 
                                                    "Bribery",
                                                    "Tax",
                                                    "Final Balance"};
    
    private string fullLogText = "";
    private bool isTyping = false;
    private int calculatedTotal = 0;

    private float doubleClickThreshold = 0.3f; 
    private float lastSettleClickTime = 0f;
    private float lastShopClickTime = 0f;

    void Start()
    {
        pnlSettlementBox.SetActive(true); 
        if(pnlObjectionPopup != null) pnlObjectionPopup.SetActive(false); 
        if(pnlShopUI != null) pnlShopUI.SetActive(false);
        txtSettlementLog.text = "";

        // 시작할 때 아이콘 색상 초기화
        if(imgSettleIcon != null) imgSettleIcon.color = normalColor;
        if(imgShopIcon != null) imgShopIcon.color = normalColor;

        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }

        btnSettleIcon.onClick.AddListener(OnSettleIconClicked);
        btnShopIcon.onClick.AddListener(OnShopIconClicked);
        
        btnCloseSettlement.onClick.AddListener(() => { PlaySFX(clipClick); pnlSettlementBox.SetActive(false); });
        btnLeaveWork.onClick.AddListener(() => { PlaySFX(clipClick); LeaveWork(); });
        if(btnObjection != null) btnObjection.onClick.AddListener(ShowObjectionPopup);
        
        if(btnClosePopup != null) 
        {
            btnClosePopup.onClick.AddListener(() => { 
                PlaySFX(clipClick);
                if (pnlObjectionPopup != null) pnlObjectionPopup.SetActive(false); 
            });
        }

        GenerateSettlementLog();
        StartCoroutine(TypeSettlementLog());
    }

    void Update()
    {
        if (pnlSettlementBox.activeSelf && isTyping && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            StopAllCoroutines();
            txtSettlementLog.text = fullLogText;
            isTyping = false;
        }
    }

    private void OnSettleIconClicked()
    {
        PlaySFX(clipClick); 

        if (Time.time - lastSettleClickTime <= doubleClickThreshold)
        {
            // [더블클릭 성공] 프로그램 실행!
            PlaySFX(clipDoubleClick);
            ToggleSettlementWindow();
            lastSettleClickTime = 0f; 
            
            // 실행했으니 아이콘 선택 색상 해제
            if(imgSettleIcon != null) imgSettleIcon.color = normalColor;
        }
        else
        {
            // [첫 번째 클릭] 아이콘 선택됨!
            lastSettleClickTime = Time.time; 
            if(imgSettleIcon != null) imgSettleIcon.color = selectedColor;
            
            // OS 디테일: 정산을 눌렀으니 자판기 아이콘 선택은 풀려야 함
            if(imgShopIcon != null) imgShopIcon.color = normalColor;
        }
    }

    private void OnShopIconClicked()
    {
        PlaySFX(clipClick); 

        if (Time.time - lastShopClickTime <= doubleClickThreshold)
        {
            // [더블클릭 성공]
            PlaySFX(clipDoubleClick);
            OpenShop();
            lastShopClickTime = 0f; 
            
            if(imgShopIcon != null) imgShopIcon.color = normalColor;
        }
        else
        {
            // [첫 번째 클릭] 
            lastShopClickTime = Time.time; 
            if(imgShopIcon != null) imgShopIcon.color = selectedColor;
            
            // 다른 아이콘 선택 해제
            if(imgSettleIcon != null) imgSettleIcon.color = normalColor;
        }
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private void GenerateSettlementLog()
    {
        // 데이터 불러오기
        SessionData _sessionData = DataManager.instance.sessionData;
        StaticData _staticData = DataManager.instance.staticData;

        // 기본 급여: 영웅 검거 수 * 검거 당 지급금 
        int basePay = _sessionData.correctCounts * _staticData.addMoney;
        // 뇌물 수수 금액
        int bribe = _sessionData.slushFund;
        // // 벌금: 감사관을 통과시켰을 때
        // int fine = _sessionData.passInspector * _staticData.addMoney_Inspector;
        // 세금: 매일 고정적으로 차감되는 금액
        int tax = _staticData.dayTax;

        // 선택된 언어가 무엇인지 불러옴
        Locale currentLocale = LocalizationSettings.SelectedLocale;
        if (currentLocale == null)
        {
            Debug.Log("Localization이 아직 초기화되지 않았습니다.");
            return;
        }
        string code = currentLocale.Identifier.Code;

        // 언어 설정에 따라 출력 텍스트 언어 배열 변경 (현재 두 언어만 지원하므로 일단 둘 중 하나를 넣게 함)
        var textLang = code=="ko" ? logTextKR : logTextEN;

        calculatedTotal = basePay + bribe + tax;

        fullLogText = $"[ {textLang[0]} ]\n\n" + 
                      $"{textLang[1]} : {_staticData.addMoney:N0}*{_sessionData.correctCounts:N0} = {basePay:N0} G\n" +
                      $"{textLang[2]} : {bribe:N0} G\n" +
                      $"{textLang[3]} : {tax:N0} G\n" + 
                      $"--------------------\n" +
                      $"{textLang[4]} : {calculatedTotal:N0} G";

        // 벌금과 세금 차감
        DataManager.instance.sessionData.playerMoney += tax;
    }

    private IEnumerator TypeSettlementLog()
    {
        isTyping = true;
        txtSettlementLog.text = "";
        foreach (char letter in fullLogText.ToCharArray())
        {
            txtSettlementLog.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    private void ToggleSettlementWindow()
    {
        bool isActive = pnlSettlementBox.activeSelf;
        pnlSettlementBox.SetActive(!isActive);

        if (!isActive) txtSettlementLog.text = fullLogText;
    }

    private void OpenShop()
    {
        Debug.Log("사내 복지 자판기 창을 엽니다...");
        if (UIManager.instance != null)
        {
            UIManager.instance.ShowPopup(UIType.Shop);
        }
    }

    private void ShowObjectionPopup()
    {
        PlaySFX(clipError); 
        Debug.Log("이의 제기 파쇄기 전송 완료.");
        if(pnlObjectionPopup != null) pnlObjectionPopup.SetActive(true); 
    }

    private void LeaveWork()
    {
        Debug.Log("퇴근을 선택했습니다. 다음 일자로 넘어갑니다...");
        // 현재 세션의 일차를 업데이트 (다음 날로)
        DataManager.instance.sessionData.DayState++;
        // 변경된 세션 데이터를 기반으로 자동 저장 수행
        DataManager.instance.SaveData();

        // 먄일 자금이 모두 떨어졌을 경우 게임 패배 씬 재생
        if(DataManager.instance.saveData.TotalMoney < 0)
        {
            // 게임 패배 씬 로드
            CutSceneManager.instance.ChooseCutScene(CutSceneType.Ending_Fire);
            SceneController.instance.EndCutSceneLoad();
            return;
        }

        if (DataManager.instance.sessionData.DayState > DataManager.instance.staticData.normalModeDate) 
        {
            // 강제 종료 시 다음 날로 넘어가는 것을 방지하기 위해 일차를 마지막 날로 고정
            DataManager.instance.sessionData.DayState = DataManager.instance.staticData.normalModeDate;
            // 엔딩 조건 판별
            CutSceneType endingType = DetermineEndingType();
            
            // CutSceneManager에 어떤 엔딩인지 알려두고 씬 이동
            CutSceneManager.instance.ChooseCutScene(endingType); // 씬 로드 전에 예약
            SceneController.instance.EndCutSceneLoad();
            return;
        }

        SceneController.instance.GameSceneLoad();
    }

    private CutSceneType DetermineEndingType()
    {
        var saveData = DataManager.instance.saveData;
        var staticData = DataManager.instance.staticData;
        // 뇌물 초과, 신뢰도 초과 -> 영앤 리치 엔딩
        if (saveData.TotalBribe >= staticData.brideThreshold && saveData.trustPoint >= staticData.ejectsThreshold)     
            return CutSceneType.Ending_True;
        // 뇌물 초과, 신뢰도 부족 -> 카르텔 엔딩
        else if (saveData.TotalBribe >= staticData.brideThreshold && saveData.trustPoint < staticData.ejectsThreshold) 
            return CutSceneType.Ending_Bad;
        // 뇌물 부족, 신뢰도 초과 -> 이달의 우수 사축 엔딩
        else if (saveData.TotalBribe < staticData.brideThreshold && saveData.trustPoint >= staticData.ejectsThreshold)   
            return CutSceneType.Ending_Normal;
        // 뇌물 부족, 신뢰도 부족 -> 해고 엔딩
        else if (saveData.TotalBribe < staticData.brideThreshold && saveData.trustPoint < staticData.ejectsThreshold && saveData.TotalMoney < 0)                            return CutSceneType.Ending_Fire;
            return CutSceneType.Ending_Fire;
    }
}