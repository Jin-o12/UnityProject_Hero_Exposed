using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Screen Space - Overlay Canvas의 RectTransform 위치를 매 프레임
/// World Space 좌표로 변환하여 이 SpriteRenderer를 동기화합니다.
///
/// [동작 원리]
///  1. Canvas Image의 RectTransform.position → ScreenToWorldPoint 변환
///  2. Position Offset(월드 유닛)으로 미세 조정
///  3. (선택) Source Image 연결 시 스프라이트를 매 프레임 동기화
///     → Animator로 스프라이트가 바뀌는 Fan, MusicPlayer 등도 지원
///
/// [Inspector 설정]
///  - Source Rect     : Canvas Image의 RectTransform (필수)
///  - Source Image    : Canvas Image 컴포넌트 (선택 - 스프라이트 자동 동기화)
///  - World Camera    : Main Camera (필수)
///  - World Z         : 레이어 Z값 (기본 0.2)
///  - Position Offset : 월드 유닛 단위 미세조정 (Play 중 실시간 조정 가능)
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class NPCWorldProxy : MonoBehaviour
{
    [Tooltip("추적할 Canvas RectTransform (Image의 RectTransform)")]
    [SerializeField] private RectTransform sourceRect;

    [Tooltip("(선택) 스프라이트 자동 동기화용 Canvas Image\n" +
             "Animator 등으로 스프라이트가 바뀌는 오브젝트에 연결하세요.")]
    [SerializeField] private Image sourceImage;

    [Tooltip("월드 공간 카메라 (Main Camera)")]
    [SerializeField] private Camera worldCamera;

    [Tooltip("월드 Z 좌표 (레이어 순서, 기본 0.2)")]
    [SerializeField] private float worldZ = 0.2f;

    [Header("Position Fine-tuning")]
    [Tooltip("Canvas 위치 변환 후 월드 유닛 단위로 추가 오프셋\nX: 좌(-)우(+)  Y: 아래(-)위(+)\nPlay 중 Inspector에서 실시간 조정 가능!")]
    [SerializeField] private Vector2 positionOffset = Vector2.zero;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // 시작 시 스프라이트 초기 동기화 (정적 오브젝트에도 적용)
        if (sourceImage != null && sr != null)
            sr.sprite = sourceImage.sprite;
    }

    private void LateUpdate()
    {
        if (sourceRect == null || worldCamera == null) return;

        // 위치 동기화
        float camDist = Mathf.Abs(worldCamera.transform.position.z);
        Vector3 screenPos = new Vector3(
            sourceRect.position.x,
            sourceRect.position.y,
            camDist);

        Vector3 worldPos = worldCamera.ScreenToWorldPoint(screenPos);
        worldPos.x += positionOffset.x;
        worldPos.y += positionOffset.y;
        worldPos.z  = worldZ;
        transform.position = worldPos;

        // 스프라이트 동기화 (Animator가 있는 오브젝트용)
        if (sourceImage != null && sr.sprite != sourceImage.sprite)
            sr.sprite = sourceImage.sprite;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (sourceRect == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, sourceRect.position);
    }
#endif
}
