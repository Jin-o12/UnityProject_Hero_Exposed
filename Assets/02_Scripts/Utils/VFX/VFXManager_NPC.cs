using UnityEngine;
using DG.Tweening;

public class VFXManager_NPC : MonoBehaviour
{
    public static VFXManager_NPC Instance { get; private set; }

    // 모든 NPC가 공유할 단 하나의 기준점 위치
    private Vector2 originPos;
    // 기준점이 세팅되었는지 확인하는 플래그
    private bool isOriginPosSet = false;
    
    // Y축 들썩임을 방해하지 않기 위해 X축 고향값을 기억
    private float currentIdleX;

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
        VFXEvents.OnNpcTalkReaction += HandleTalkReactionBounce;
        VFXEvents.OnNpcExpressionChanged += HandleExpressionChangedShake;
    }

    private void OnDisable()
    {
        VFXEvents.OnNpcWalkOut -= HandleNpcWalkOut;
        VFXEvents.OnNpcTalkReaction -= HandleTalkReactionBounce;
        VFXEvents.OnNpcExpressionChanged -= HandleExpressionChangedShake;
    }
    
    [Header("걷기 설정")]
    [SerializeField] private float moveDistance;
    [SerializeField] private float duration;
    [SerializeField] private float bobbingHeight; 
    [SerializeField] private int steps;            

    public void HandleNpcWalkOut(RectTransform npcRect, float startX, float walkDirection)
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
        float targetX = curX + moveDistance * walkDirection;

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

        // 5. 걷기 완료 후, 씬 안으로 걸어 들어온 경우에만 대기(숨쉬기) 애니메이션 실행
        walkSeq.OnComplete(() =>
        {
            // startX가 0이 아닌 경우(보통 -600.0f 등)가 씬 안으로 들어온 상태
            if (Mathf.Abs(startX) > 0.1f)
            {
                PlayNpcIdle(npcRect, targetX, originPos.y);
            }
        });
    }

    [Header("대기(숨쉬기) 설정")]
    [SerializeField] private float idleBobbingHeight = 5f;
    [SerializeField] private float idleDuration = 1.5f;

    private void PlayNpcIdle(RectTransform npcRect, float targetX, float targetY)
    {
        // 걷기 애니메이션 등 기존 진행 중인 트윈을 제거
        npcRect.DOKill();
        
        // 현재 X축 위치를 백업 (흔들림 연출 시 목표 복귀값)
        currentIdleX = targetX;
        
        // 초기 위치 보정
        npcRect.anchoredPosition = new Vector2(targetX, targetY);

        // 부드럽게 위아래로 움직이는 루프 (Y축만 이동)
        npcRect.DOAnchorPosY(targetY + idleBobbingHeight, idleDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    /* 스프라이트 교체 시/대화 시 Y축으로 통통 튀는 연출 */
    private void HandleTalkReactionBounce(RectTransform npcRect)
    {
        // 이미 걷고 있는 중이거나 아직 셋팅되지 않았을 땐 캔슬
        if (!isOriginPosSet || npcRect == null) return;
        
        // 현재 숨쉬기 등 진행 중인 트윈을 취소하여 위치 충돌을 막음
        string shakeId = npcRect.GetInstanceID() + "_bounce";
        npcRect.DOKill();
        DOTween.Kill(shakeId, true); 

        // 대화 시 Y축으로 한번 통통 튀는 시퀀스 생성
        Sequence bounceSeq = DOTween.Sequence();
        bounceSeq.SetId(shakeId);

        float bounceHeight = 15f; 
        float bounceSpd = 0.12f;

        // X축은 유지한 채로, 정위치(origin.y 기반 타겟 Y)에서 위로 살짝 튀었다 복귀
        // 주의: 현재 위치(anchoredPosition.y)에서 뛰면 숨을 들이마신 상태에서 누적되므로, 항상 고정된 기준점 사용
        float startY = originPos.y;
        
        npcRect.anchoredPosition = new Vector2(currentIdleX, startY);

        bounceSeq.Append(npcRect.DOAnchorPosY(startY + bounceHeight, bounceSpd).SetEase(Ease.OutQuad));
        bounceSeq.Append(npcRect.DOAnchorPosY(startY, bounceSpd).SetEase(Ease.InQuad));

        // 튀어오르는 연출이 끝나면 스스로 다시 숨쉬기(Idle) 모드로 부드럽게 복귀
        bounceSeq.OnComplete(() => {
            PlayNpcIdle(npcRect, currentIdleX, startY);
        });
    }

    /* 스프라이트(표정이) 실제로 교체될 때 X축으로 흠칫! 하는 흔들림 연출 */
    private void HandleExpressionChangedShake(RectTransform npcRect)
    {
        if (!isOriginPosSet || npcRect == null) return;
        
        // 이 연출은 X축으로만 작동하므로, 진행 중인 Y축 애니메이션(숨쉬기, 대화 바운스)을 
        // 방해하지 않기 위해 전체 DOKill()을 사용하지 않습니다.
        string shakeId = npcRect.GetInstanceID() + "_shake";
        DOTween.Kill(shakeId, true); // 이전 X축 흔들림만 캔슬

        Sequence shakeSeq = DOTween.Sequence();
        shakeSeq.SetId(shakeId);

        float offset = 10f;       
        float shakeSpd = 0.05f;   

        // DOAnchorPosX를 통해 X축만 건드리므로 Y축(Idle, Bounce)과 동시에 자연스럽게 섞임
        shakeSeq.Append(npcRect.DOAnchorPosX(currentIdleX - offset, shakeSpd).SetEase(Ease.OutQuad));
        shakeSeq.Append(npcRect.DOAnchorPosX(currentIdleX + offset, shakeSpd * 2f).SetEase(Ease.InOutQuad));
        shakeSeq.Append(npcRect.DOAnchorPosX(currentIdleX - offset, shakeSpd * 2f).SetEase(Ease.InOutQuad));
        shakeSeq.Append(npcRect.DOAnchorPosX(currentIdleX + offset, shakeSpd * 2f).SetEase(Ease.InOutQuad));
        shakeSeq.Append(npcRect.DOAnchorPosX(currentIdleX, shakeSpd).SetEase(Ease.InQuad));
    }
}
