using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// NPC 배경 통행인 연출 시스템.
/// WorldUI_BG sorting layer의 SpriteRenderer로 생성되어
/// 횃불(Torch_Light) 조명의 영향을 받는 어두운 실루엣으로 표현됩니다.
///
/// [설정]
///  - Spawner GameObject를 ====WorldObjects==== 아래에 배치
///  - Inspector에서 Npc Sprites 리스트에 캐릭터 스프라이트 등록
///  - Lit Material: WorldUI_Lit.mat 드래그
/// </summary>
public class BackgroundNPCSpawner : MonoBehaviour
{
    [Header("== 스프라이트 ==")]
    [Tooltip("통행인으로 사용할 NPC 스프라이트들")]
    [SerializeField] private List<Sprite> npcSprites = new List<Sprite>();

    [Tooltip("WorldUI_Lit.mat — 조명 영향을 받기 위해 필수")]
    [SerializeField] private Material litMaterial;

    [Header("== 등장 타이밍 ==")]
    [Tooltip("통행인 등장 최소 간격 (초)")]
    [SerializeField] private float minInterval = 10f;

    [Tooltip("통행인 등장 최대 간격 (초)")]
    [SerializeField] private float maxInterval = 35f;

    [Header("== 이동 ==")]
    [Tooltip("통행인 이동 속도 (월드 유닛/초)")]
    [SerializeField] private float minWalkSpeed = 0.4f;
    [SerializeField] private float maxWalkSpeed = 1.1f;

    [Tooltip("화면 왼쪽 끝 X")]
    [SerializeField] private float leftBound = -6.5f;

    [Tooltip("화면 오른쪽 끝 X")]
    [SerializeField] private float rightBound = 6.5f;

    [Header("== 크기 / 위치 ==")]
    [Tooltip("통행인 스케일 (메인 NPC보다 작게)")]
    [SerializeField] private float minScale = 0.28f;
    [SerializeField] private float maxScale = 0.42f;

    [Tooltip("Y 위치 (LowBG 기준 바닥 높이)")]
    [SerializeField] private float walkY = 0.4f;

    [Tooltip("Sorting Layer — WorldUI_BG로 고정")]
    [SerializeField] private string sortingLayerName = "WorldUI_BG";

    [Tooltip("Order in Layer (LowBG=1 보다 높아야 함)")]
    [SerializeField] private int sortingOrder = 5;

    [Header("== 색감 ==")]
    [Tooltip("기본 어두운 실루엣 색상")]
    [SerializeField] private Color silhouetteColor = new Color(0.22f, 0.20f, 0.25f, 0.9f);

    [Tooltip("등장 시 페이드 인/아웃 시간")]
    [SerializeField] private float fadeDuration = 0.6f;

    [Header("== 걷기 애니메이션 ==")]
    [Tooltip("보빙 진폭 (월드 유닛) — 위아래 흔들림")]
    [SerializeField] private float bobAmount = 0.035f;

    [Tooltip("보빙 주파수 (Hz) — 걸음 속도")]
    [SerializeField] private float bobFrequency = 7f;

    private float _nextSpawnTime;
    private Transform _root;

    private void Start()
    {
        // 통행인들을 담을 부모 오브젝트
        var go = new GameObject("BG_NPC_Container");
        go.transform.SetParent(transform, false);
        _root = go.transform;

        ScheduleNext();
    }

    private void Update()
    {
        if (Time.time < _nextSpawnTime) return;

        int count = Random.Range(1, 3); // 1 or 2명
        for (int i = 0; i < count; i++)
            StartCoroutine(SpawnPasserby(i * Random.Range(0.3f, 1.8f)));

        ScheduleNext();
    }

    private void ScheduleNext()
    {
        _nextSpawnTime = Time.time + Random.Range(minInterval, maxInterval);
    }

    private IEnumerator SpawnPasserby(float startDelay)
    {
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);
        if (npcSprites == null || npcSprites.Count == 0) yield break;

        // 방향 결정: 왼→오 or 오→왼
        bool leftToRight = Random.value > 0.5f;
        float startX = leftToRight ? leftBound : rightBound;
        float endX   = leftToRight ? rightBound : leftBound;
        float speed   = Random.Range(minWalkSpeed, maxWalkSpeed);
        float scale   = Random.Range(minScale, maxScale);

        // 스프라이트 랜덤 선택
        Sprite sprite = npcSprites[Random.Range(0, npcSprites.Count)];

        // GameObject 생성
        var go = new GameObject("BG_NPC_Passerby");
        go.transform.SetParent(_root, false);
        go.transform.position = new Vector3(startX, walkY, 0f);
        go.transform.localScale = new Vector3(
            leftToRight ? scale : -scale, // 방향 플립
            scale,
            1f
        );

        // SpriteRenderer 설정
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = sortingOrder;
        if (litMaterial != null) sr.material = litMaterial;

        // 어두운 실루엣 색상
        sr.color = silhouetteColor;

        // 페이드 인
        yield return StartCoroutine(FadeAlpha(sr, 0f, silhouetteColor.a, fadeDuration));

        // 걷기 — 보행 애니메이션과 함께 이동
        float totalDist = Mathf.Abs(endX - startX);
        float elapsed   = 0f;
        float duration  = totalDist / speed;
        float absScale  = scale;
        float timeOffset = Random.Range(0f, Mathf.PI * 2f); // 각 NPC마다 위상 다르게

        while (elapsed < duration)
        {
            float dt = Time.deltaTime;
            elapsed += dt;
            float t  = Mathf.Clamp01(elapsed / duration);

            // X 이동
            float x = Mathf.Lerp(startX, endX, t);

            // 위아래 보빙 (발이 닿았다 떼어지는 리듬)
            float bobPhase = elapsed * bobFrequency * Mathf.PI * 2f + timeOffset;
            float bobY     = Mathf.Abs(Mathf.Sin(bobPhase)) * bobAmount; // 항상 양수 = 위로만 튕김

            go.transform.position = new Vector3(x, walkY + bobY, 0f);

            yield return null;
        }

        // 페이드 아웃
        yield return StartCoroutine(FadeAlpha(sr, silhouetteColor.a, 0f, fadeDuration));

        Destroy(go);
    }

    private IEnumerator FadeAlpha(SpriteRenderer sr, float from, float to, float duration)
    {
        float elapsed = 0f;
        Color c = sr.color;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, elapsed / duration);
            sr.color = c;
            yield return null;
        }
        c.a = to;
        sr.color = c;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // 보행 경로 시각화
        Gizmos.color = new Color(0.8f, 0.5f, 1f, 0.5f);
        Gizmos.DrawLine(new Vector3(leftBound, walkY, 0), new Vector3(rightBound, walkY, 0));
        Gizmos.DrawWireSphere(new Vector3(leftBound, walkY, 0), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(rightBound, walkY, 0), 0.2f);
    }
#endif
}
