using UnityEngine;

/// <summary>
/// 프리팹 내 UI들이 씬의 VFXManager_UI.Instance에 안전하게 접근할 수 있도록 돕는 스크립트입니다.
/// </summary>
public class VFX_UI_Helper : MonoBehaviour
{
    [SerializeField] private RectTransform targetRect;

    [Header("Auto Setup Multiple Buttons")]
    [Tooltip("여기에 버튼들을 드래그해 넣으면 자동으로 호버/클릭 연출 이벤트가 추가됩니다.")]
    [SerializeField] private GameObject[] autoSetupButtons;

    private void Awake()
    {
        // 지정된 targetRect이 없으면 자신을 할당
        if (targetRect == null) targetRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        // 배열에 여러 개의 버튼 오브젝트를 등록했을 경우, 자동으로 이벤트 트리거를 달아줍니다.
        if (autoSetupButtons != null && autoSetupButtons.Length > 0)
        {
            foreach (var btnObj in autoSetupButtons)
            {
                if (btnObj == null) continue;

                RectTransform rt = btnObj.GetComponent<RectTransform>();
                if (rt == null) continue;

                UnityEngine.EventSystems.EventTrigger trigger = btnObj.GetComponent<UnityEngine.EventSystems.EventTrigger>();
                if (trigger == null) trigger = btnObj.AddComponent<UnityEngine.EventSystems.EventTrigger>();

                // Hover Enter 애니메이션
                UnityEngine.EventSystems.EventTrigger.Entry entryEnter = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter };
                entryEnter.callback.AddListener((data) => { PlayHoverTarget(rt); });
                trigger.triggers.Add(entryEnter);

                // Hover Exit 애니메이션
                UnityEngine.EventSystems.EventTrigger.Entry entryExit = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit };
                entryExit.callback.AddListener((data) => { PlayExitTarget(rt); });
                trigger.triggers.Add(entryExit);

                // Click 애니메이션
                UnityEngine.EventSystems.EventTrigger.Entry entryClick = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown };
                entryClick.callback.AddListener((data) => { PlayClickTarget(rt); });
                trigger.triggers.Add(entryClick);
            }
        }
    }

    // =========================================================
    // 1. 단일 오브젝트 전용 (기존 유지 - Event Trigger에서 파라미터 없이 호출)
    // =========================================================
    
    public void PlayHover()
    {
        if (VFXManager_UI.Instance != null && targetRect != null)
            VFXManager_UI.Instance.OnButtonHover(targetRect);
    }

    public void PlayExit()
    {
        if (VFXManager_UI.Instance != null && targetRect != null)
            VFXManager_UI.Instance.OnButtonExit(targetRect);
    }

    public void PlayClick()
    {
        if (VFXManager_UI.Instance != null && targetRect != null)
            VFXManager_UI.Instance.OnButtonClick(targetRect);
    }

    public void PlayPopUp(CanvasGroup canvasGroup)
    {
        if (VFXManager_UI.Instance != null && canvasGroup != null)
            VFXManager_UI.Instance.PlayPopUpEffect(canvasGroup, targetRect);
    }

    // =========================================================
    // 2. 다중 버튼 지원용 (Event Trigger의 동적 파라미터 또는 코드 연동용)
    // =========================================================

    public void PlayHoverTarget(RectTransform specificTarget)
    {
        if (VFXManager_UI.Instance != null && specificTarget != null)
            VFXManager_UI.Instance.OnButtonHover(specificTarget);
    }

    public void PlayExitTarget(RectTransform specificTarget)
    {
        if (VFXManager_UI.Instance != null && specificTarget != null)
            VFXManager_UI.Instance.OnButtonExit(specificTarget);
    }

    public void PlayClickTarget(RectTransform specificTarget)
    {
        if (VFXManager_UI.Instance != null && specificTarget != null)
            VFXManager_UI.Instance.OnButtonClick(specificTarget);
    }
}
