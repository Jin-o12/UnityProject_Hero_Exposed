using UnityEngine;
using DG.Tweening;

public class TestSceneController : MonoBehaviour
{
    [Header("Day Text Settings")]
    [SerializeField] private CanvasGroup dayTextGroup;
    [SerializeField] private RectTransform dayTextRect;

    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeGroup;

    [Header("Stamp Settings")]
    [SerializeField] private RectTransform passStamp;
    [SerializeField] private RectTransform ejectStamp;

    [Header("Popup Settings")]
    [SerializeField] private CanvasGroup popupGroup;
    [SerializeField] private RectTransform popupRect;

    void Update()
    {
        // Space 키: 전역 이벤트를 통한 새로운 날 시작 연출
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("VFX Event: Show Day Text");
            VFXEvents.OnShowDayText?.Invoke(1, null);
        }

        // F 키: 전역 이벤트를 통한 페이드 연출
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("VFX Event: Fade Out -> In");
            VFXEvents.OnFadeOut?.Invoke(1f, 0f, () =>
            {
                DOVirtual.DelayedCall(1f, () =>
                {
                    VFXEvents.OnFadeIn?.Invoke(1f, 0f, null);
                });
            });
        }

        // P 키: 전역 이벤트를 통한 PASS 도장 연출
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("VFX Event: PASS Stamp");
            VFXEvents.OnPlayStamp?.Invoke(true, null);
        }

        // E 키: 전역 이벤트를 통한 EJECT 도장 연출
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("VFX Event: EJECT Stamp");
            VFXEvents.OnPlayStamp?.Invoke(false, null);
        }

        // T 키: 팝업 등장 및 부유 연출 테스트
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (popupGroup != null && popupRect != null)
            {
                Debug.Log("VFX: PopUp Effect & Tilt Loop");
                VFXManager_UI.Instance.PlayPopUpEffect(popupGroup, popupRect);
            }
        }
    }
}
