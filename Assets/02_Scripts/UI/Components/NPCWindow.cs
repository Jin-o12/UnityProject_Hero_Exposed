using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;

public class NPCWindow : DataConector
{
    [Header("UI Elements")]
    [SerializeField] private Image npcStandingImage; // NPC 스탠딩 이미지 (Canvas - 애니메이션용)

    [Header("World Space Proxy (URP 2D Lit)")]
    [Tooltip("WO_NPC의 SpriteRenderer. 연결 시 Canvas Image를 투명화하고 월드 스프라이트로 표시합니다.")]
    [SerializeField] private SpriteRenderer npcProxyRenderer; // WO_NPC SpriteRenderer

    // 아틀라스 방식의 스프라이트 배열
    private SpriteAtlas loadedAtlas;

    // 현재 적용된 감정 타입을 기억 (SpriteAtlas는 매번 새 인스턴스를 반환하므로 Sprite 참조 비교 불가)
    private EmotionType currentEmotionType = (EmotionType)(-1); // 초기값을 무효한 값으로 설정

    /* NPC 이미지 설정: 세션 데이터 기반 */
    public void SetNPCImage()
    {
        CharacterData npcInfo = GetSessionData().nowNpcInfo; // 현재 NPC 정보 가져오기

        loadedAtlas = Resources.Load<SpriteAtlas>(npcInfo.standingImage);

        if (loadedAtlas == null)
        {
            Debug.LogError("아틀라스를 찾을 수 없습니다! Resources 폴더와 파일명을 확인하세요.");
            return;
        }

        currentEmotionType = (EmotionType)(-1); // NPC가 바뀌면 감정 상태 초기화
        ChangeExpression(EmotionType.Normal);  // 초기 표정 설정
    }

    /* NPC 이미지 설정: 직접 설정 */
    public void SetNPCImage(SpriteAtlas npcImageAtlas)
    {
        // 스텐딩 이미지 업데이트
        loadedAtlas = npcImageAtlas;
        if (loadedAtlas == null)
        {
            Debug.LogError("아틀라스를 찾을 수 없습니다! Resources 폴더와 파일명을 확인하세요.");
            return;
        }
        currentEmotionType = (EmotionType)(-1); // NPC가 바뀌면 감정 상태 초기화
        ChangeExpression(EmotionType.Normal);  // 초기 표정 설정
    }

    /* 감정 표현 변경 */
    public void ChangeExpression(EmotionType emotion)
    {
        string emotionSuffix = emotion switch
        {
            EmotionType.Normal => "00_Normal",
            EmotionType.Angry => "01_Angry",
            EmotionType.Nervous => "02_Nervous",
            _ => "00_Normal"
        };

        // 아틀라스에서 스프라이트를 꺼냅니다. 없으면 첫 번째 스프라이트로 폴백합니다.
        Sprite targetSprite = loadedAtlas != null ? loadedAtlas.GetSprite(emotionSuffix) : null;

        if (targetSprite == null && loadedAtlas != null)
        {
            // 이름 불일치 등으로 못 찾을 때, 아틀라스 내 첫 스프라이트로 폴백
            Sprite[] sprites = new Sprite[loadedAtlas.spriteCount];
            loadedAtlas.GetSprites(sprites);
            if (sprites.Length > 0)
            {
                targetSprite = sprites[0];
                Debug.LogWarning($"'{emotionSuffix}'를 찾지 못해 첫 스프라이트('{targetSprite.name}')로 대체했습니다. 아틀라스 내 스프라이트 이름을 확인하세요.");
            }
            else
            {
                Debug.LogWarning($"아틀라스에 스프라이트가 없습니다: {loadedAtlas.name}");
            }
        }

        if (targetSprite != null)
        {
            bool isExpressionChanged = (currentEmotionType != emotion);

            // ── Canvas Image (애니메이션 드라이버) ──────────────────────────
            // Proxy가 있으면 Canvas Image를 투명화(alpha=0)하여 숨김.
            // RectTransform은 살아있으므로 VFXManager_NPC 애니메이션은 그대로 동작.
            npcStandingImage.enabled = true;
            npcStandingImage.sprite  = targetSprite;
            npcStandingImage.color   = npcProxyRenderer != null
                                       ? new Color(1f, 1f, 1f, 0f)  // 투명 (Proxy 사용)
                                       : Color.white;                // 불투명 (Fallback)

            // ── World Space Proxy (URP 2D Lit) ──────────────────────────────
            if (npcProxyRenderer != null)
            {
                npcProxyRenderer.enabled = true;
                npcProxyRenderer.sprite  = targetSprite;
            }

            currentEmotionType = emotion;

            if (isExpressionChanged)
            {
                VFXEvents.OnNpcExpressionChanged?.Invoke(npcStandingImage.rectTransform);
            }
        }
        else
        {
            npcStandingImage.enabled = false;
            if (npcProxyRenderer != null) npcProxyRenderer.enabled = false;
        }
    }

    /* 대화 시 호출되어 NPC 리액션을 트리거 */
    public void TriggerTalkReaction()
    {
        if (npcStandingImage != null && npcStandingImage.enabled)
        {
            VFXEvents.OnNpcTalkReaction?.Invoke(npcStandingImage.rectTransform);
        }
    }
}
