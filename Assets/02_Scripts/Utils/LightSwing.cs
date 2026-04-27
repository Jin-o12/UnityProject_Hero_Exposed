using UnityEngine;

/// <summary>
/// 매달린 전구가 좌우로 흔들리는 연출용 스크립트.
/// Light2D의 Z 회전을 진자 운동처럼 애니메이션합니다.
///
/// [사용 방법]
///  1. Light_NPC GameObject에 추가
///  2. Light2D 타입 = Point, 방향 아래로 설정 (Base Rotation Z = 270)
///  3. Inspector에서 Swing Angle, Swing Speed 조절
/// </summary>
public class LightSwing : MonoBehaviour
{
    [Header("== 흔들림 설정 ==")]
    [Tooltip("최대 흔들림 각도 (±도)")]
    [SerializeField] private float swingAngle = 18f;

    [Tooltip("흔들림 속도 (낮을수록 천천히)")]
    [SerializeField] private float swingSpeed = 0.6f;

    [Tooltip("기준 회전값 Z (270 = 아래 방향)")]
    [SerializeField] private float baseRotationZ = -180f;

    [Tooltip("흔들림 활성화 여부")]
    [SerializeField] private bool isSwinging = true;

    private float timeOffset;

    private void Start()
    {
        timeOffset = Random.Range(0f, Mathf.PI * 2f);
        ApplyRotation(0f);
    }

    private void Update()
    {
        if (!isSwinging) return;

        // sin 곡선으로 자연스러운 진자 운동
        float swing = Mathf.Sin(Time.time * swingSpeed + timeOffset) * swingAngle;
        ApplyRotation(swing);
    }

    private void ApplyRotation(float swingDelta)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, baseRotationZ + swingDelta);
    }

    public void SetSwing(bool active) => isSwinging = active;
}
