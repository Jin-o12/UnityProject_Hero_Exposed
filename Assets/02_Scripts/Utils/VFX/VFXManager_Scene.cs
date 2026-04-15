using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class VFXManager_Scene : MonoBehaviour
{
    public static VFXManager_Scene Instance { get; private set; }

    [Header("Global UI References (Optional)")]
    [SerializeField] private GameObject globalFadeGroupPrefab;
    [SerializeField] private GameObject globalDayTextGroupPrefab;

    [SerializeField] private CanvasGroup globalFadeGroup;
    [SerializeField] private CanvasGroup globalDayTextGroup;
    [SerializeField] private RectTransform globalDayTextRect;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        //globalDayTextRect = globalDayTextGroup?.GetComponentsInChildren<RectTransform>()[1];
    }

    private void OnEnable()
    {
        VFXEvents.OnFadeIn += HandleFadeIn;
        VFXEvents.OnFadeOut += HandleFadeOut;
        VFXEvents.OnShowDayText += HandleShowDayText;
    }

    private void OnDisable()
    {
        VFXEvents.OnFadeIn -= HandleFadeIn;
        VFXEvents.OnFadeOut -= HandleFadeOut;
        VFXEvents.OnShowDayText -= HandleShowDayText;
    }

    /* 페이드 인 이벤트 헨들러 */
    private void HandleFadeIn(float duration, float delay, System.Action onComplete)
    {
        if (globalFadeGroup == null)
            globalFadeGroup = Instantiate(globalFadeGroupPrefab, this.gameObject.transform).GetComponent<CanvasGroup>();

        if (globalFadeGroup != null) FadeIn(globalFadeGroup, duration, delay, onComplete);
    }

    /* 페이드 아웃 이벤트 헨들러 */
    private void HandleFadeOut(float duration, float delay, System.Action onComplete)
    {
        if (globalFadeGroup == null)
            globalFadeGroup = Instantiate(globalFadeGroupPrefab, this.gameObject.transform).GetComponent<CanvasGroup>();

        if (globalFadeGroup != null) FadeOut(globalFadeGroup, duration, delay, onComplete);
    }

    /* 날짜 출력 이벤트 헨들러 */
    private void HandleShowDayText(int day, System.Action onComplete)
    {
        if (globalDayTextGroup == null)
        {
            globalDayTextGroup = Instantiate(globalDayTextGroupPrefab, this.gameObject.transform).GetComponent<CanvasGroup>();
            globalDayTextRect = globalDayTextGroup.GetComponentsInChildren<RectTransform>()[1];
        }

        if (globalDayTextGroup != null && globalDayTextRect != null)
            ShowDayText(globalDayTextGroup, globalDayTextRect, day, 2f, onComplete);
    }

    // 1. CanvasGroup을 이용한 화면 페이드 인 (어두운 화면 -> 밝아짐)
    public void FadeIn(CanvasGroup canvasGroup, float duration = 1f, float delay = 0f, System.Action onComplete = null)
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true; // 터치 방지
        canvasGroup.DOFade(0f, duration).SetDelay(delay).OnComplete(() =>
        {
            canvasGroup.blocksRaycasts = false;
            onComplete?.Invoke();
        });
    }

    // 2. CanvasGroup을 이용한 화면 페이드 아웃 (밝은 화면 -> 어두워짐)
    public void FadeOut(CanvasGroup canvasGroup, float duration = 1f, float delay = 2f, System.Action onComplete = null)
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = true; // 터치 방지
        canvasGroup.DOFade(1f, duration).SetDelay(delay).OnComplete(() => onComplete?.Invoke());
    }

    // 3. 새로운 날이 시작될 때 'Day X' 텍스트 UI 연출
    public void ShowDayText(CanvasGroup canvasGroup, RectTransform textRect, int day, float waitDuration = 2f, System.Action onComplete = null)
    {
        if (canvasGroup == null || textRect == null) return;

        // 텍스트 컴포넌트를 찾아 실제 날짜(Day) 텍스트로 업데이트
        TMPro.TextMeshProUGUI textComp = textRect.GetComponent<TMPro.TextMeshProUGUI>();
        if (textComp == null) textComp = textRect.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (textComp != null) textComp.text = "Day " + day;

        canvasGroup.alpha = 0f;
        textRect.localScale = Vector3.one * 0.5f;
        canvasGroup.gameObject.SetActive(true);

        Sequence seq = DOTween.Sequence();
        
        // 나타나기 (Fade In + Scale Up)
        seq.Append(canvasGroup.DOFade(1f, 0.5f))
           .Join(textRect.DOScale(1f, 0.5f).SetEase(Ease.OutBack))
        // 대기
           .AppendInterval(waitDuration)
        // 사라지기 (Fade Out + Scale Down)
           .Append(canvasGroup.DOFade(0f, 0.5f))
           .Join(textRect.DOScale(0.5f, 0.5f).SetEase(Ease.InBack))
           .OnComplete(() => 
           {
               canvasGroup.gameObject.SetActive(false);
               onComplete?.Invoke();
           });
    }
}
