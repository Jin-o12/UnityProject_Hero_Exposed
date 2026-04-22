using UnityEngine;
using DG.Tweening; // DOTween을 쓰기 위해 필수!
using UnityEngine.UI;

public class VFXManager_UI : MonoBehaviour
{
    [SerializeField] private AudioSource stampAudioSource;
    [Header("Stamp Audio Clips")]
    [SerializeField] private AudioClip stampPassClip;
    public static VFXManager_UI Instance { get; private set; }

    [Header("Dynamic Hover Setup (By Name)")]
    [Tooltip("여기에 설정된 이름들을 가진 오브젝트를 씬에서 동적으로 찾아 호버/클릭 연출을 자동으로 달아줍니다.")]
    public System.Collections.Generic.List<string> autoHoverButtonNames = new System.Collections.Generic.List<string>();

    private void Awake()
    {
        // 기존 매니저가 존재하지만 이미 파괴 중인 상태일 수 있으므로 (Destroy(old))
        // 무조건 새 씬의 VFXManager_UI가 주도권을 갖도록 안전하게 갱신
        if (Instance != null && Instance != this)
        {
            // 만약 기존 인스턴스가 DontDestroyOnLoad로 살아남은 것이라면 나 자신을 제거
            if (Instance.gameObject.scene.buildIndex == -1 || Instance.gameObject.scene.name == "DontDestroyOnLoad")
            {
                Destroy(gameObject);
                return;
            }
        }
        
        Instance = this;
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene Scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        BindDynamicHoverButtons();
    }

    public void BindDynamicHoverButtons()
    {
        if (autoHoverButtonNames == null || autoHoverButtonNames.Count == 0) return;

        RectTransform[] allRects = Resources.FindObjectsOfTypeAll<RectTransform>();
        foreach (RectTransform rt in allRects)
        {
            // 실제 씬에 활성화 되어있거나 비활성화 되어있는 대상 추출 (프리팹 제외)
            if (rt.gameObject.scene.IsValid() && autoHoverButtonNames.Contains(rt.name))
            {
                UnityEngine.EventSystems.EventTrigger trigger = rt.GetComponent<UnityEngine.EventSystems.EventTrigger>();
                if (trigger == null) trigger = rt.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

                // 기존 트리거에 불필요한 중복 생성을 막기 위해 비우는 로직 (옵션)
                trigger.triggers.Clear();

                UnityEngine.EventSystems.EventTrigger.Entry entryEnter = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter };
                entryEnter.callback.AddListener((data) => { OnButtonHover(rt); });
                trigger.triggers.Add(entryEnter);

                UnityEngine.EventSystems.EventTrigger.Entry entryExit = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit };
                entryExit.callback.AddListener((data) => { OnButtonExit(rt); });
                trigger.triggers.Add(entryExit);

                UnityEngine.EventSystems.EventTrigger.Entry entryClick = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown };
                entryClick.callback.AddListener((data) => { OnButtonClick(rt); });
                trigger.triggers.Add(entryClick);
            }
        }
    }

    private void OnDestroy()
    {
        // 씬 전환 시 자신이 파괴되면 Instance를 명시적으로 비워줌 (Fake Null 방지)
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // 1. 버튼 호버 연출 (피그마 수치 적용)
    public void OnButtonHover(RectTransform target)
    {
        target.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnButtonExit(RectTransform target)
    {
        target.DOScale(1.0f, 0.2f).SetEase(Ease.OutSine).SetUpdate(true);
    }

    // 2. 버튼 클릭 연출
    public void OnButtonClick(RectTransform target)
    {
        target.DOScale(0.95f, 0.1f).SetLoops(2, LoopType.Yoyo).SetUpdate(true);
    }

    // 화면 흔들림 연출 (UI 캔버스 패널 흔들기)
    public void ShakeScreen(RectTransform target, float duration = 0.5f, float strength = 1f)
    {
        if (target != null)
        {
            target.DOShakePosition(duration, strength);
        }
    }

    // 3. 도장 쾅! 연출
    public void PlayStampEffect(RectTransform _stamp, RectTransform _uiPanel)
    {
        _stamp.gameObject.SetActive(true);
        _stamp.localScale = Vector3.one * 3f;
        
        // 기존에 실행중인 시퀀스가 있다면 강제 종료 및 위치 원상복구
        if (_uiPanel != null) _uiPanel.DOKill(true);
        _stamp.DOKill(true);

        // 시퀀스로 여러 연출 묶기
        Sequence seq = DOTween.Sequence();
        seq.Append(_stamp.DOScale(1f, 0.15f).SetEase(Ease.InExpo))
           .Join(_uiPanel.DOShakePosition(0.2f, 20f))
           .InsertCallback(0.15f, () => 
       {
           if (stampAudioSource != null)
           {
               stampAudioSource.PlayOneShot(stampPassClip); // 또는 stampAudioSource.PlayOneShot(clip);
           }
       })
           .AppendInterval(1f) // 1초 대기
           .AppendCallback(() => 
           {
            _stamp.gameObject.SetActive(false);
            });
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

    // 6. 격벽 내려오기 연출
    [Header("Bulkhead")]
    [SerializeField] private string bulkheadObjectName = "BulkheadImage"; // 씬에서 찾을 격벽 오브젝트 이름
    [SerializeField] private Vector2 bulkheadDropTargetPos = new Vector2(29.325f, 148f); // 내려올 목표 좌표
    [SerializeField] private float bulkheadDropDuration = 0.2f;         // 내려오기까지 시간
    [SerializeField] private float bulkheadHoldDuration = 0.5f;         // 고정되어 있는 시간
    [SerializeField] private float bulkheadReturnDuration = 0.8f;       // 복귀하기까지 시간
    [SerializeField] private AudioClip bulkheadSFX;                     // 격벽 내려올 때 SFX
    [SerializeField] private AudioClip bulkheadAlarmSFX;                // 격벽 내려왔을 때 경보음 SFX

    private RectTransform bulkheadImage;                                // 동적으로 찾아올 격벽 이미지
    private Vector2 bulkheadOriginalPos;                                // 원래 위치 저장용

    public void InitBulkhead()
    {
        bulkheadImage = null;

        // 씬, DontDestroyOnLoad, 비활성 여부 상관없이 모든 RectTransform 중 이름이 일치하는 것을 찾습니다.
        RectTransform[] allRects = Resources.FindObjectsOfTypeAll<RectTransform>();
        foreach (RectTransform rt in allRects)
        {
            // 프리팹 에셋 제외(실제 씬에 존재하는 오브젝트만)
            if (rt.name == bulkheadObjectName && rt.gameObject.scene.IsValid())
            {
                bulkheadImage = rt;
                break;
            }
        }

        if (bulkheadImage != null)
            bulkheadOriginalPos = bulkheadImage.anchoredPosition;

        //Debug.Log($"[Bulkhead] InitBulkhead - 검색 이름: '{bulkheadObjectName}', 결과: {(bulkheadImage != null ? $"OK ({bulkheadImage.name})" : "null")}");
    }

    public void PlayBulkheadEffect()
    {
        // 격벽 이미지가 없으면 다시 찾아봄 (씬 로드 타이밍 이슈 대비)
        if (bulkheadImage == null)
            InitBulkhead();

        //Debug.Log($"[Bulkhead] PlayBulkheadEffect 호출 - bulkheadImage: {(bulkheadImage != null ? bulkheadImage.name : "null")}");
        if (bulkheadImage == null) return;

        // 혹시 진행 중인 트윈이 있으면 강제 종료 후 원위치
        bulkheadImage.DOKill(true);
        bulkheadImage.anchoredPosition = bulkheadOriginalPos;

        Sequence seq = DOTween.Sequence();

        // 1) 빠르게 목표 좌표까지 내려오기
        seq.Append(bulkheadImage.DOAnchorPos(bulkheadDropTargetPos, bulkheadDropDuration).SetEase(Ease.InQuad));

        // 내려온 순간 SFX 재생
        seq.AppendCallback(() =>
        {
            if (stampAudioSource != null)
            {
                if (bulkheadSFX != null)
                    stampAudioSource.PlayOneShot(bulkheadSFX);
                if (bulkheadAlarmSFX != null)
                    stampAudioSource.PlayOneShot(bulkheadAlarmSFX);
            }
        });

        // 2) 고정 대기
        seq.AppendInterval(bulkheadHoldDuration);

        // 3) 천천히 원래 위치로 복귀
        seq.Append(bulkheadImage.DOAnchorPos(bulkheadOriginalPos, bulkheadReturnDuration).SetEase(Ease.OutSine));
    }
}

