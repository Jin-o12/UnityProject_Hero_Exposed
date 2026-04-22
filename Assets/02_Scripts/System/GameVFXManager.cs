using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameVFXManager : MonoBehaviour
{
    [Header("components")]
    [SerializeField] private VFXManager_UI vfxManagerUI;

    [Header("Global UI References")]
    [SerializeField] private RectTransform mainUIPanel;     // 오버레이 모드 메인 패널
    [SerializeField] private GameObject stampPrefab;        // 도장 프리팹

    private RectTransform nowStampRect;                 // 현재 도장 참조
    private UnityEngine.UI.Text stampText;              // 도장 텍스트

    void Start()
    {
        // VFXManager_UI를 자동으로 찾아옵니다
        if(vfxManagerUI == null && VFXManager_UI.Instance != null)
        {
            vfxManagerUI = VFXManager_UI.Instance;
        }

        // 격벽 원래 위치 초기화
        if(vfxManagerUI != null)
        {
            vfxManagerUI.InitBulkhead();
        }
    }

    private void OnEnable()
    {
        VFXEvents.OnPlayStamp += HandlePlayStamp;
        VFXEvents.OnPlayPopUp += HandlePlayPopUp;
        VFXEvents.OnPlayPopUpClose += HandlePlayPopUpClose;
        VFXEvents.OnShakeScreen += HandleShakeScreen;
        VFXEvents.OnPlayBulkhead += HandlePlayBulkhead;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        VFXEvents.OnPlayStamp -= HandlePlayStamp;
        VFXEvents.OnPlayPopUp -= HandlePlayPopUp;
        VFXEvents.OnPlayPopUpClose -= HandlePlayPopUpClose;
        VFXEvents.OnShakeScreen -= HandleShakeScreen;
        VFXEvents.OnPlayBulkhead -= HandlePlayBulkhead;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬이 바뀔 때마다 격벽 오브젝트를 새 씬에서 찾아옴
        if (vfxManagerUI != null)
        {
            vfxManagerUI.InitBulkhead();
        }
    }

    // ========== 이벤트 처리 (Controller 파트) ==========

    private void HandlePlayStamp(bool isPass)
    {
        if (nowStampRect == null && stampPrefab != null)
        {
            // 도장 오브젝트가 아직 없다면, 프리팹에서 새로 생성
            GameObject newStamp = Instantiate(stampPrefab); 
            // 프리팹의 자식 중 두번째 RectTransform이 도장이미지라고 가정 (기존 로직 유지)
            var rects = newStamp.GetComponentsInChildren<RectTransform>();
            if(rects.Length > 1) {
                nowStampRect = rects[1];
            } else {
                nowStampRect = newStamp.GetComponent<RectTransform>();
            }
            stampText = nowStampRect.GetComponentInChildren<UnityEngine.UI.Text>();
        }

        // 텍스트 업데이트
        if (stampText != null)
        {
            stampText.text = isPass ? "PASS" : "EJECT";
        }

        // 실질적인 연출 로직은 VFXManager_UI에게 위임
        if (nowStampRect != null && vfxManagerUI != null) 
        {
            vfxManagerUI.PlayStampEffect(nowStampRect, mainUIPanel);
        }
    }

    private void HandleShakeScreen(float duration, float strength)
    {
        if (vfxManagerUI != null && mainUIPanel != null)
        {
            // 메인 UI 패널을 흔들도록 타겟을 전달
            vfxManagerUI.ShakeScreen(mainUIPanel, duration, strength);
        }
    }

    private void HandlePlayPopUp(UnityEngine.CanvasGroup canvasGroup, RectTransform targetRect, System.Action onComplete)
    {
        if (vfxManagerUI != null)
        {
            vfxManagerUI.PlayPopUpEffect(canvasGroup, targetRect, onComplete);
        }
    }

    private void HandlePlayPopUpClose(UnityEngine.CanvasGroup canvasGroup, RectTransform targetRect, System.Action onComplete)
    {
        if (vfxManagerUI != null)
        {
            vfxManagerUI.PlayPopUpCloseEffect(canvasGroup, targetRect, onComplete);
        }
    }

    private void HandlePlayBulkhead()
    {
        //Debug.Log($"[Bulkhead] HandlePlayBulkhead 호출 - vfxManagerUI: {(vfxManagerUI != null ? "OK" : "null")}");
        if (vfxManagerUI != null)
        {
            vfxManagerUI.PlayBulkheadEffect();
        }
    }
}
