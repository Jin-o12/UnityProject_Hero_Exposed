using UnityEngine;
using DG.Tweening; // DOTween을 쓰기 위해 필수!

public class VFXManager_UI : MonoBehaviour
{
    public static VFXManager_UI Instance { get; private set; }

    [Header("Global UI References (Optional)")]
    [SerializeField] private RectTransform globalPassStamp;
    [SerializeField] private RectTransform globalEjectStamp;

    [SerializeField] private GameObject passStampPrefab;
    [SerializeField] private GameObject ejectStampPrefab;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        VFXEvents.OnPlayStamp += HandlePlayStamp;
        VFXEvents.OnPlayPopUp += PlayPopUpEffect;
        VFXEvents.OnPlayPopUpClose += PlayPopUpCloseEffect;
    }

    private void OnDisable()
    {
        VFXEvents.OnPlayStamp -= HandlePlayStamp;
        VFXEvents.OnPlayPopUp -= PlayPopUpEffect;
        VFXEvents.OnPlayPopUpClose -= PlayPopUpCloseEffect;
    }

    private void HandlePlayStamp(bool isPass, System.Action onComplete)
    {
        RectTransform stamp = isPass ? globalPassStamp : globalEjectStamp;
        if (stamp != null) PlayStampEffect(stamp, onComplete);
    }

    // 1. 버튼 호버 연출 (피그마 수치 적용)
    public void OnButtonHover(RectTransform target)
    {
        target.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack);
    }

    public void OnButtonExit(RectTransform target)
    {
        target.DOScale(1.0f, 0.2f).SetEase(Ease.OutSine);
    }

    // 2. 버튼 클릭 연출
    public void OnButtonClick(RectTransform target)
    {
        target.DOScale(0.95f, 0.1f).SetLoops(2, LoopType.Yoyo);
    }

    // 3. 도장 쾅! 연출
    public void PlayStampEffect(RectTransform stamp, System.Action onComplete = null)
    {
        stamp.gameObject.SetActive(true);
        stamp.localScale = Vector3.one * 3f;
        
        // 시퀀스로 여러 연출 묶기
        Sequence seq = DOTween.Sequence();
        seq.Append(stamp.DOScale(1f, 0.15f).SetEase(Ease.InExpo))
           .Join(Camera.main.transform.DOShakePosition(0.2f, 0.5f))
           .OnComplete(() => onComplete?.Invoke());
    }

    // 4. UI 팝업 등장 및 부유 루프 연출
    public void PlayPopUpEffect(CanvasGroup canvasGroup, RectTransform targetRect, System.Action onComplete = null)
    {
        if (canvasGroup == null || targetRect == null) return;

        int objectId = targetRect.gameObject.GetInstanceID();
        string tweenId = "Popup_" + objectId;

        DOTween.Kill(tweenId);

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = true; // 닫힐 때 차단된 레이캐스트를 다시 켬
        canvasGroup.DOFade(1f, 0.4f).SetId(tweenId).SetUpdate(true);

        // 타겟의 이름에 "Dim"이 포함되어 있다면, 타겟(배경) 자체가 아닌 그 하위 자식들을 모두 애니메이션 합니다.
        System.Collections.Generic.List<Transform> animTargets = new System.Collections.Generic.List<Transform>();
        if (targetRect.name.IndexOf("Dim", System.StringComparison.OrdinalIgnoreCase) >= 0 && targetRect.childCount > 0)
        {
            for (int i = 0; i < targetRect.childCount; i++)
                animTargets.Add(targetRect.GetChild(i));
        }
        else
        {
            animTargets.Add(targetRect.transform);
        }

        int targetCount = animTargets.Count;
        int completedCount = 0;

        foreach (Transform t in animTargets)
        {
            t.DOKill();
            t.localScale = Vector3.one * 0.5f;
            t.localRotation = Quaternion.identity;

            t.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 1.7f).SetId(tweenId).SetUpdate(true).OnComplete(() => 
            {
                completedCount++;
                if (completedCount == targetCount)
                {
                    onComplete?.Invoke();
                }
            });
        }
    }

    // 5. UI 팝업 닫기 연출 (작아지며 사라짐)
    public void PlayPopUpCloseEffect(CanvasGroup canvasGroup, RectTransform targetRect, System.Action onComplete = null)
    {
        if (canvasGroup == null || targetRect == null) return;

        int objectId = targetRect.gameObject.GetInstanceID();
        string tweenId = "Popup_" + objectId;

        DOTween.Kill(tweenId);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.DOFade(0f, 0.3f).SetId(tweenId).SetUpdate(true);

        System.Collections.Generic.List<Transform> animTargets = new System.Collections.Generic.List<Transform>();
        if (targetRect.name.IndexOf("Dim", System.StringComparison.OrdinalIgnoreCase) >= 0 && targetRect.childCount > 0)
        {
            for (int i = 0; i < targetRect.childCount; i++)
                animTargets.Add(targetRect.GetChild(i));
        }
        else
        {
            animTargets.Add(targetRect.transform);
        }

        int targetCount = animTargets.Count;
        int completedCount = 0;

        foreach (Transform t in animTargets)
        {
            t.DOKill();
            t.DOScale(0.5f, 0.3f).SetEase(Ease.InBack).SetId(tweenId).SetUpdate(true).OnComplete(() => 
            {
                completedCount++;
                if (completedCount == targetCount)
                {
                    onComplete?.Invoke();
                }
            });
        }
    }
}