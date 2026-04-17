using UnityEngine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

/// <summary>
/// DOTween의 UI 모듈이 ASMDEF 구조 내에서 정상 참조되지 않을 때를 대비한 백업용 확장 메서드
/// VFXManager_Scene 등에서 CanvasGroup.DOFade()를 직관적으로 사용할 수 있게 함
/// </summary>
public static class DOTweenUIExtensions
{
    public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration)
    {
        TweenerCore<float, float, FloatOptions> t = DOTween.To(() => target.alpha, x => target.alpha = x, endValue, duration);
        t.SetTarget(target);
        return t;
    }

    public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(this RectTransform target, Vector2 endValue, float duration)
    {
        TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To(() => target.anchoredPosition, x => target.anchoredPosition = x, endValue, duration);
        t.SetTarget(target);
        return t;
    }

    public static TweenerCore<float, float, FloatOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration)
    {
        TweenerCore<float, float, FloatOptions> t = DOTween.To(
            () => target.anchoredPosition.x, 
            x => 
            {
                Vector2 pos = target.anchoredPosition;
                pos.x = x;
                target.anchoredPosition = pos;
            }, 
            endValue, duration);
        t.SetTarget(target);
        return t;
    }

    public static TweenerCore<float, float, FloatOptions> DOAnchorPosY(this RectTransform target, float endValue, float duration)
    {
        TweenerCore<float, float, FloatOptions> t = DOTween.To(
            () => target.anchoredPosition.y, 
            y => 
            {
                Vector2 pos = target.anchoredPosition;
                pos.y = y;
                target.anchoredPosition = pos;
            }, 
            endValue, duration);
        t.SetTarget(target);
        return t;
    }
}
