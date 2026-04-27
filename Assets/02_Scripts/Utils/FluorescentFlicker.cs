using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 구형 형광등 깜빡임 연출 컨트롤러.
///
/// [설정]
/// - Panel은 Canvas 계층에서 Background 바로 위, Left/Right_Area 아래에 배치
/// - RaycastTarget = false (조작 영향 없음)
/// - Flicker Panel Color = 검정, Alpha는 스크립트가 제어
///
/// [작동 방식]
/// - 30초~2분 랜덤 대기
/// - SFX 재생 + 1회 또는 2회 깜빡임 (랜덤)
/// - 완전히 자동, 조작과 무관
/// </summary>
[RequireComponent(typeof(Image))]
public class FluorescentFlicker : MonoBehaviour
{
    [Header("== 타이밍 ==")]
    [Tooltip("깜빡임 최소 간격 (초)")]
    [SerializeField] private float minInterval = 30f;

    [Tooltip("깜빡임 최대 간격 (초)")]
    [SerializeField] private float maxInterval = 120f;

    [Header("== 깜빡임 설정 ==")]
    [Tooltip("패널이 어두워지는 시간 (초)")]
    [SerializeField] private float flickerOnDuration = 0.07f;

    [Tooltip("두 번 깜빡일 때 사이 밝은 구간 시간")]
    [SerializeField] private float flickerGapDuration = 0.15f;

    [Tooltip("패널 최대 불투명도 (0=투명, 1=완전불투명)")]
    [SerializeField] private float flickerAlpha = 0.75f;

    [Header("== SFX ==")]
    [Tooltip("형광등 깜빡임 효과음")]
    [SerializeField] private AudioClip flickerSFX;

    [Tooltip("AudioSource (없으면 자동 추가)")]
    [SerializeField] private AudioSource audioSource;

    [Header("== Debug ==")]
    [SerializeField] private bool showDebugLog = false;

    private Image panel;
    private Color panelColor;
    private float nextFlickerTime;
    private bool isFlickering;

    private void Start()
    {
        panel = GetComponent<Image>();
        panelColor = panel.color;
        panelColor.a = 0f;
        panel.color = panelColor;

        if (audioSource == null)
            audioSource = GetComponentInParent<AudioSource>();

        ScheduleNext();
    }

    private void Update()
    {
        if (!isFlickering && Time.time >= nextFlickerTime)
            StartCoroutine(DoFlicker());
    }

    private void ScheduleNext()
    {
        float wait = Random.Range(minInterval, maxInterval);
        nextFlickerTime = Time.time + wait;

        if (showDebugLog)
            Debug.Log("[FluorescentFlicker] 다음 깜빡임까지: " + wait.ToString("F1") + "초");
    }

    private IEnumerator DoFlicker()
    {
        isFlickering = true;

        // 1회 또는 2회 깜빡임 랜덤 결정
        int count = Random.Range(1, 3); // 1 or 2

        if (showDebugLog)
            Debug.Log("[FluorescentFlicker] 깜빡임 " + count + "회 시작");

        // SFX 재생 (깜빡임 직전)
        if (flickerSFX != null && audioSource != null)
            audioSource.PlayOneShot(flickerSFX);

        for (int i = 0; i < count; i++)
        {
            // 어두워짐 (형광등 꺼짐)
            SetAlpha(flickerAlpha);
            yield return new WaitForSeconds(flickerOnDuration);

            // 다시 밝아짐 (형광등 켜짐)
            SetAlpha(0f);

            // 두 번째 깜빡임이 있다면 사이 간격 대기
            if (i < count - 1)
                yield return new WaitForSeconds(flickerGapDuration);
        }

        isFlickering = false;
        ScheduleNext();
    }

    private void SetAlpha(float a)
    {
        panelColor.a = a;
        panel.color = panelColor;
    }
}
