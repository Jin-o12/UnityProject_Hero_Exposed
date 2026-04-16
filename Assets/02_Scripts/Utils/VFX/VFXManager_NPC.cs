using UnityEngine;
using DG.Tweening;

public class VFXManager_NPC : MonoBehaviour
{
    public static VFXManager_NPC Instance { get; private set; }

    // 모든 NPC가 공유할 단 하나의 기준점 위치
    private Vector2 originPos;
    // 기준점이 세팅되었는지 확인하는 플래그
    private bool isOriginPosSet = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        // 이벤트에는 매개변수가 하나(RectTransform)인 기본 함수를 연결합니다.
        VFXEvents.OnNpcWalkOut += HandleNpcWalkOut;
    }

    private void OnDisable()
    {
        VFXEvents.OnNpcWalkOut -= HandleNpcWalkOut;
    }
    
    [Header("걷기 설정")]
    [SerializeField] private float moveDistance;
    [SerializeField] private float duration;
    [SerializeField] private float bobbingHeight; 
    [SerializeField] private int steps;            

    public void HandleNpcWalkOut(RectTransform npcRect, float startX)
    {
        npcRect.DOKill();

        // 1. 게임 실행 후 최초 1회에 한해서만 NPC가 있던 원래 자리를 기억합니다.
        if (!isOriginPosSet)
        {
            originPos = npcRect.anchoredPosition;
            isOriginPosSet = true;
            //Debug.Log($"[VFXManager_NPC] 기준점(고향) 설정 완료: {originPos}");
        }

        // 2. 단일 기준점(originPos)에 입력받은 startX(오프셋)를 더해 진짜 시작 위치를 잡습니다.
        float curX = originPos.x + startX;
        float curY = originPos.y;

        // 걷기 시작 전에 NPC를 즉시 이동
        npcRect.anchoredPosition = new Vector2(curX, curY);

        // 3. 목표 X 위치 계산
        float targetX = curX + moveDistance;

        Sequence walkSeq = DOTween.Sequence();

        // X축 이동
        walkSeq.Insert(0, DOTween.To(
            () => curX, 
            x => curX = x, 
            targetX, 
            duration).SetEase(Ease.Linear));

        // Y축 들썩임 (이때도 기준점인 originPos.y를 기준으로 뜁니다)
        float jumpTime = duration / (steps * 2f);
        walkSeq.Insert(0, DOTween.To(
            () => curY, 
            y => curY = y, 
            originPos.y + bobbingHeight, 
            jumpTime)
            .SetLoops(steps * 2, LoopType.Yoyo)
            .SetEase(Ease.OutQuad));

        // 4. 매 프레임 UI 업데이트
        walkSeq.OnUpdate(() => 
        {
            npcRect.anchoredPosition = new Vector2(curX, curY);
        });
    }
}
