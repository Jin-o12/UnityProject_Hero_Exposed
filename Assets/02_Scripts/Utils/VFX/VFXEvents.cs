using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 전역 VFX 이벤트를 관리하는 정적 클래스입니다.
/// 어느 스크립트에서든 VFXEvents.이벤트명?.Invoke(...) 형태로 호출할 수 있습니다.
/// </summary>
public static class VFXEvents
{
    // 페이드 인/아웃 (duration, delay, onComplete)
    public static Action<float, float, Action> OnFadeIn;
    public static Action<float, float, Action> OnFadeOut;

    // 날짜 텍스트 연출 (currentDay, onComplete)
    public static Action<int, Action> OnShowDayText;

    // 로딩 진행 표시 (AsyncOperation, onComplete)
    public static Action<UnityEngine.AsyncOperation, Action> OnShowLoadingProgress;

    // 도장 연출 (isPass)
    public static Action<bool> OnPlayStamp;

    // UI 팝업 등장 연출 (canvasGroup, targetRect, onComplete)
    public static Action<UnityEngine.CanvasGroup, UnityEngine.RectTransform, Action> OnPlayPopUp;

    // UI 팝업 닫기 연출 (canvasGroup, targetRect, onComplete)
    public static Action<UnityEngine.CanvasGroup, UnityEngine.RectTransform, Action> OnPlayPopUpClose;

    // 화면 흔들림 연출 (target, duration, strength)
    public static Action<float, float> OnShakeScreen;

    // NPC 걷기 연출 (npcRect, startXOffset, directionX)
    // directionX: 1 = move to positive X (right), -1 = move to negative X (left)
    public static Action<RectTransform, float, float> OnNpcWalkOut;

    // 격벽 내려오기 연출
    public static Action OnPlayBulkhead;

    // NPC 대화 시 튀어오르는 리액션 연출 (npcRect)
    public static Action<RectTransform> OnNpcTalkReaction;

    // NPC 실제 표정(스프라이트) 변경 시 흔들림 연출 (npcRect)
    public static Action<RectTransform> OnNpcExpressionChanged;
}
