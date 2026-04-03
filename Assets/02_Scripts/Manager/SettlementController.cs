using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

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
        int basePay = 1000; 
        int bribe = DataManager.instance.sessionData.slushFund; 
        int currentTrust = DataManager.instance.sessionData.trustPoint;
        int fine = currentTrust < 0 ? currentTrust * 50 : 0; 

        calculatedTotal = basePay + bribe + fine; 

        fullLogText = $"[ 일 일  정 산 ]\n\n기본급 : {basePay:N0} G\n뇌물 수수 : {bribe:N0} G\n벌금 : {fine:N0} G\n--------------------\n최종 잔액 : {calculatedTotal:N0} G";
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
        DataManager.instance.sessionData.playerMoney += calculatedTotal;

        SaveData saveData = DataManager.instance.saveData;
        SessionData session = DataManager.instance.sessionData;

        if(saveData.DayState >= DataManager.instance.staticData.normalModeDate) 
        {
            SceneController.instance.EndCutSceneLoad();
            return;
        }

        saveData.TotalMoney += session.playerMoney;
        saveData.TotalBribe += session.slushFund;
        saveData.trustPoint += session.trustPoint;
        saveData.TotalHeroCaught += session.heroCaught;
        saveData.DayState++; 
        Debug.Log($"세이브 데이터의 DayState: {saveData.DayState}, 세션 데이터의 DayState: {session.DayState}");
        DataManager.instance.sessionData.DayState++; 

        DataManager.instance.SaveGame();
        SceneManager.LoadScene(nextSceneName); 
    }
}