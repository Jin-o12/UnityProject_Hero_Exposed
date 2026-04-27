using UnityEngine;

/// <summary>
/// 카메라 뷰포트를 항상 16:9 비율로 고정.
/// - 창모드: 1920×1080 고정창이므로 자동 16:9
/// - 풀스크린(21:9 등): 좌우 블랙 레터박스 추가, 게임 영역만 16:9 렌더링
///
/// → 배경 이미지를 셰이크용으로 크게 만들어도 뷰포트 밖은 렌더링되지 않아 노출 불가.
///
/// [사용법]
///  - MainCamera에 이 컴포넌트 추가
///  - targetAspect: 16/9 = 1.7778 (기본값)
/// </summary>
[RequireComponent(typeof(Camera))]
public class AspectRatioEnforcer : MonoBehaviour
{
    [Tooltip("목표 비율 (16÷9 = 1.7778)")]
    [SerializeField] private float targetAspect = 16f / 9f;

    private Camera _cam;
    private int _lastWidth;
    private int _lastHeight;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        Apply();
    }

    private void Update()
    {
        // 해상도 변경 감지 (풀스크린 ↔ 창모드 전환 포함)
        if (Screen.width != _lastWidth || Screen.height != _lastHeight)
            Apply();
    }

    private void Apply()
    {
        _lastWidth  = Screen.width;
        _lastHeight = Screen.height;

        float windowAspect = (float)Screen.width / Screen.height;
        float scaleRatio   = windowAspect / targetAspect;

        if (Mathf.Approximately(scaleRatio, 1f))
        {
            // 정확히 16:9 — 뷰포트 전체 사용
            _cam.rect = new Rect(0f, 0f, 1f, 1f);
            return;
        }

        if (scaleRatio > 1f)
        {
            // 화면이 더 넓음 (21:9 등) → 좌우 레터박스
            float width = 1f / scaleRatio;
            float x     = (1f - width) / 2f;
            _cam.rect = new Rect(x, 0f, width, 1f);
        }
        else
        {
            // 화면이 더 좁음 (드문 케이스) → 상하 레터박스
            float height = scaleRatio;
            float y      = (1f - height) / 2f;
            _cam.rect = new Rect(0f, y, 1f, height);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Preview Apply")]
    private void PreviewApply() => Apply();
#endif
}
