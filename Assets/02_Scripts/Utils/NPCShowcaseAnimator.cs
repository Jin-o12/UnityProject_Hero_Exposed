using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// MainScene NPC_Panel 쇼케이스 애니메이터.
///
/// 기능:
///  1. 숨쉬기 — 위아래 사인파 부유 연출 (anchoredPosition Y 진동)
///  2. 스프라이트 교체 — X축 360° 회전 중 90°(보이지 않는 순간)에 스프라이트 교체
///
/// [설정]
///  - NPC_Panel Image에 이 컴포넌트 추가
///  - Inspector에서 Npc Sprites 리스트에 캐릭터 스프라이트 등록
/// </summary>
[RequireComponent(typeof(Image))]
public class NPCShowcaseAnimator : MonoBehaviour
{
    [Header("== 스프라이트 ==")]
    [Tooltip("랜덤으로 교체될 NPC 스프라이트 리스트")]
    [SerializeField] private List<Sprite> npcSprites = new List<Sprite>();

    [Header("== 교체 타이밍 ==")]
    [Tooltip("스프라이트 교체 최소 간격 (초)")]
    [SerializeField] private float minChangInterval = 4f;

    [Tooltip("스프라이트 교체 최대 간격 (초)")]
    [SerializeField] private float maxChangeInterval = 10f;

    [Header("== X축 회전 전환 ==")]
    [Tooltip("X축 360° 회전에 걸리는 시간 (초)")]
    [SerializeField] private float flipDuration = 0.5f;

    [Header("== 숨쉬기 ==")]
    [Tooltip("위아래 진폭 (픽셀)")]
    [SerializeField] private float breathAmount = 8f;

    [Tooltip("숨쉬기 속도 (낮을수록 느리게)")]
    [SerializeField] private float breathSpeed = 0.9f;

    private Image _image;
    private RectTransform _rt;
    private Vector2 _basePosition;
    private int _currentIndex = -1;
    private bool _isFlipping;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _rt    = GetComponent<RectTransform>();
    }

    private void Start()
    {
        _basePosition = _rt.anchoredPosition;

        // 첫 스프라이트 설정
        if (npcSprites != null && npcSprites.Count > 0)
        {
            _currentIndex = Random.Range(0, npcSprites.Count);
            _image.sprite = npcSprites[_currentIndex];
        }

        StartCoroutine(ChangeLoop());
    }

    private void Update()
    {
        // 숨쉬기 — 독립적으로 항상 실행
        float breath = Mathf.Sin(Time.time * breathSpeed) * breathAmount;
        _rt.anchoredPosition = _basePosition + new Vector2(0f, breath);
    }

    // ─────────────────────────────────────────────
    // 스프라이트 교체 루프
    // ─────────────────────────────────────────────
    private IEnumerator ChangeLoop()
    {
        while (true)
        {
            // 다음 교체까지 대기
            float wait = Random.Range(minChangInterval, maxChangeInterval);
            yield return new WaitForSeconds(wait);

            if (npcSprites == null || npcSprites.Count < 2) continue;

            // 중복 없는 다음 스프라이트 선택
            int nextIndex = _currentIndex;
            while (nextIndex == _currentIndex)
                nextIndex = Random.Range(0, npcSprites.Count);
            _currentIndex = nextIndex;

            yield return StartCoroutine(FlipTo(npcSprites[_currentIndex]));
        }
    }

    // ─────────────────────────────────────────────
    // X축 360° 회전 + 스프라이트 교체
    // ─────────────────────────────────────────────
    private IEnumerator FlipTo(Sprite nextSprite)
    {
        _isFlipping = true;

        float halfDur = flipDuration * 0.5f;
        float elapsed = 0f;

        // 1단계: 0° → 90° (이미지가 납작해지며 사라짐)
        while (elapsed < halfDur)
        {
            elapsed += Time.deltaTime;
            float t     = Mathf.Clamp01(elapsed / halfDur);
            float angle = Mathf.Lerp(0f, 90f, t);
            ApplyYRotation(angle);
            yield return null;
        }

        // 90°에서 스프라이트 교체 (보이지 않는 순간)
        _image.sprite = nextSprite;

        elapsed = 0f;

        // 2단계: 90° → 0° (새 이미지가 납작에서 정면으로 펼쳐짐)
        while (elapsed < halfDur)
        {
            elapsed += Time.deltaTime;
            float t     = Mathf.Clamp01(elapsed / halfDur);
            float angle = Mathf.Lerp(90f, 0f, t);
            ApplyYRotation(angle);
            yield return null;
        }

        // 정확히 원위치
        _rt.localRotation = Quaternion.identity;
        _isFlipping = false;
    }

    private void ApplyYRotation(float yDeg)
    {
        // Y축 회전 = 좌우가 앞뒤로 기울어짐 → 카드 좌우 뒤집기 효과
        _rt.localRotation = Quaternion.Euler(0f, yDeg, 0f);
    }
}
