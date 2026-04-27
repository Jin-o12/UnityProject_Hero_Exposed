using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Canvas 위에서 직접 먼지 파티클을 시뮬레이션합니다.
/// Screen Space Overlay Canvas에서도 완벽하게 작동합니다.
///
/// [사용 방법]
///  1. 전용 Canvas (Sort Order 최상위) 또는 기존 Canvas 최상단 패널에 추가
///  2. Max Particles, Spawn Rate 등 Inspector에서 조절
///  3. Dust Panel이 자동으로 먼지 이미지를 생성 및 풀링
/// </summary>
public class DustParticleUI : MonoBehaviour
{
    [Header("== 먼지 개수 / 생성 ==")]
    [Tooltip("화면에 동시 존재하는 최대 먼지 수")]
    [SerializeField] private int maxParticles = 80;

    [Tooltip("초당 생성 개수")]
    [SerializeField] private float spawnRate = 5f;

    [Header("== 크기 ==")]
    [SerializeField] private float minSize = 2f;
    [SerializeField] private float maxSize = 6f;

    [Header("== 수명 ==")]
    [SerializeField] private float minLifetime = 8f;
    [SerializeField] private float maxLifetime = 20f;

    [Header("== 속도 (픽셀/초) ==")]
    [Tooltip("X 좌우 드리프트")]
    [SerializeField] private float xDriftRange = 18f;

    [Tooltip("Y 상승 속도")]
    [SerializeField] private float minYSpeed = 4f;
    [SerializeField] private float maxYSpeed = 18f;

    [Header("== 투명도 ==")]
    [SerializeField] private float minAlpha = 0.08f;
    [SerializeField] private float maxAlpha = 0.35f;

    [Header("== 색상 ==")]
    [SerializeField] private Color dustColor = new Color(0.95f, 0.92f, 0.85f, 1f);

    // 내부 풀
    private readonly List<DustParticle> _activeParticles = new List<DustParticle>();
    private readonly Queue<Image> _pool = new Queue<Image>();
    private RectTransform _rect;
    private float _spawnTimer;

    private struct DustParticle
    {
        public Image img;
        public RectTransform rt;
        public float lifetime;
        public float elapsed;
        public float peakAlpha;
        public float xSpeed;
        public float ySpeed;
    }

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        // 생성
        if (_activeParticles.Count < maxParticles)
        {
            _spawnTimer += dt;
            float interval = 1f / spawnRate;
            while (_spawnTimer >= interval && _activeParticles.Count < maxParticles)
            {
                _spawnTimer -= interval;
                SpawnDust();
            }
        }

        // 업데이트
        for (int i = _activeParticles.Count - 1; i >= 0; i--)
        {
            var p = _activeParticles[i];
            p.elapsed += dt;

            if (p.elapsed >= p.lifetime)
            {
                ReturnToPool(p.img);
                _activeParticles.RemoveAt(i);
                continue;
            }

            // 이동
            var pos = p.rt.anchoredPosition;
            pos.x += p.xSpeed * dt;
            pos.y += p.ySpeed * dt;
            p.rt.anchoredPosition = pos;

            // 페이드 인 / 아웃
            float t = p.elapsed / p.lifetime;
            float alpha;
            if (t < 0.15f)
                alpha = Mathf.Lerp(0f, p.peakAlpha, t / 0.15f);
            else if (t > 0.8f)
                alpha = Mathf.Lerp(p.peakAlpha, 0f, (t - 0.8f) / 0.2f);
            else
                alpha = p.peakAlpha;

            var c = p.img.color;
            c.a = alpha;
            p.img.color = c;

            _activeParticles[i] = p;
        }
    }

    private void SpawnDust()
    {
        var img = GetFromPool();
        var rt = img.GetComponent<RectTransform>();

        // 크기
        float size = Random.Range(minSize, maxSize);
        rt.sizeDelta = new Vector2(size, size);

        // 화면 하단 랜덤 위치에서 시작
        Rect r = _rect.rect;
        float x = Random.Range(r.xMin, r.xMax);
        float y = Random.Range(r.yMin, r.yMax * 0.7f); // 하단 70% 에서 시작
        rt.anchoredPosition = new Vector2(x, y);

        var p = new DustParticle
        {
            img      = img,
            rt       = rt,
            lifetime = Random.Range(minLifetime, maxLifetime),
            elapsed  = 0f,
            peakAlpha = Random.Range(minAlpha, maxAlpha),
            xSpeed   = Random.Range(-xDriftRange, xDriftRange),
            ySpeed   = Random.Range(minYSpeed, maxYSpeed)
        };

        _activeParticles.Add(p);
    }

    private Image GetFromPool()
    {
        Image img;
        if (_pool.Count > 0)
        {
            img = _pool.Dequeue();
            img.gameObject.SetActive(true);
        }
        else
        {
            var go = new GameObject("Dust", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            img = go.GetComponent<Image>();
            img.raycastTarget = false;

            // 동그란 흰 점 (기본 스프라이트 사용)
            img.color = dustColor;

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
        }
        return img;
    }

    private void ReturnToPool(Image img)
    {
        img.gameObject.SetActive(false);
        _pool.Enqueue(img);
    }

    private void OnDestroy()
    {
        _activeParticles.Clear();
    }
}
