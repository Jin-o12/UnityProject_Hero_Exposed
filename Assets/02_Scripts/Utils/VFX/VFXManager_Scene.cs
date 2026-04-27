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
    [SerializeField] private GameObject globalLoadingTextGroupPrefab;

    [SerializeField] private CanvasGroup globalFadeGroup;
    [SerializeField] private CanvasGroup globalDayTextGroup;
    [SerializeField] private RectTransform globalDayTextRect;
    [SerializeField] private CanvasGroup globalLoadingTextGroup;
    [SerializeField] private RectTransform globalLoadingTextRect;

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
        VFXEvents.OnShowLoadingProgress += HandleShowLoadingProgress;
    }

    private void OnDisable()
    {
        VFXEvents.OnFadeIn -= HandleFadeIn;
        VFXEvents.OnFadeOut -= HandleFadeOut;
        VFXEvents.OnShowDayText -= HandleShowDayText;
        VFXEvents.OnShowLoadingProgress -= HandleShowLoadingProgress;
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
            CanvasGroup foundGroup = null;
            TMPro.TextMeshProUGUI foundText = null;
            InstantiateUIGroup(globalDayTextGroupPrefab, out foundGroup, out foundText);
            if (foundGroup != null)
            {
                globalDayTextGroup = foundGroup;
                if (foundText != null) globalDayTextRect = foundText.rectTransform;
            }
        }

        if (globalDayTextGroup != null && globalDayTextRect != null)
            ShowDayText(globalDayTextGroup, globalDayTextRect, day, 2f, onComplete);
    }

    /* 로딩 진행 표시 이벤트 헨들러 */
    private void HandleShowLoadingProgress(UnityEngine.AsyncOperation op, System.Action onComplete)
    {
        if (globalLoadingTextGroup == null)
        {
            CanvasGroup foundGroup = null;
            TMPro.TextMeshProUGUI foundText = null;
            InstantiateUIGroup(globalLoadingTextGroupPrefab, out foundGroup, out foundText);
            if (foundGroup != null)
            {
                globalLoadingTextGroup = foundGroup;
                if (foundText != null) globalLoadingTextRect = foundText.rectTransform;
            }
        }

        if (globalLoadingTextGroup != null && globalLoadingTextRect != null)
            ShowLoadingProgress(globalLoadingTextGroup, globalLoadingTextRect, op, onComplete);
    }

    // Helper: instantiate prefab and reliably find its CanvasGroup and TMP text component
    private GameObject InstantiateUIGroup(GameObject prefab, out CanvasGroup canvasGroup, out TMPro.TextMeshProUGUI textComp, string textChildName = null)
    {
        canvasGroup = null;
        textComp = null;
        if (prefab == null) return null;

        GameObject inst = Instantiate(prefab, this.gameObject.transform);
        if (inst == null) return null;

        // Find text first (optionally by name), then prefer a CanvasGroup that is an ancestor of that text.
        if (!string.IsNullOrEmpty(textChildName))
        {
            Transform t = inst.transform.Find(textChildName);
            if (t != null)
                textComp = t.GetComponent<TMPro.TextMeshProUGUI>();
        }

        if (textComp == null)
            textComp = inst.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);

        // Walk up from the text to find a CanvasGroup on a parent (so hiding the group hides the text)
        if (textComp != null)
        {
            Transform p = textComp.transform;
            while (p != null)
            {
                canvasGroup = p.GetComponent<CanvasGroup>();
                if (canvasGroup != null) break;
                if (p == inst.transform) break;
                p = p.parent;
            }
        }

        // Fallbacks: root CanvasGroup, then any child CanvasGroup
        if (canvasGroup == null)
            canvasGroup = inst.GetComponent<CanvasGroup>() ?? inst.GetComponentInChildren<CanvasGroup>(true);

        return inst;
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

    // 4. 비동기 씬 로딩 중에 로딩 텍스트와 진행률을 보여줍니다.
    public void ShowLoadingProgress(CanvasGroup canvasGroup, RectTransform textRect, UnityEngine.AsyncOperation op, System.Action onComplete = null)
    {
        if (canvasGroup == null || textRect == null || op == null) return;

        TMPro.TextMeshProUGUI textComp = textRect.GetComponent<TMPro.TextMeshProUGUI>();
        if (textComp == null) textComp = textRect.GetComponentInChildren<TMPro.TextMeshProUGUI>();

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.gameObject.SetActive(true);

        StartCoroutine(LoadingProgressCoroutine(op, textComp, canvasGroup, onComplete));
    }

    private IEnumerator LoadingProgressCoroutine(UnityEngine.AsyncOperation op, TMPro.TextMeshProUGUI textComp, CanvasGroup canvasGroup, System.Action onComplete)
    {
        // op.progress goes 0..0.9 while loading when allowSceneActivation == false
        while (op != null && op.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(op.progress / 0.9f);
            if (textComp != null) textComp.text = "Now Loading...";
            yield return null;
        }

        if (textComp != null) textComp.text = "Now Loading...";
        yield return new WaitForSeconds(0.15f);

        // Allow the scene to activate and wait for completion
        if (op != null) op.allowSceneActivation = true;

        while (op != null && !op.isDone)
            yield return null;

        // 숨기기
        canvasGroup.DOFade(0f, 0.3f).OnComplete(() =>
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.gameObject.SetActive(false);
            onComplete?.Invoke();
        });
    }
}
