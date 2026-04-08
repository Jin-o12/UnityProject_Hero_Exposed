using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;

public class NPCWindow : DataConector
{
    [Header("UI Elements")]
    [SerializeField] private Image npcStandingImage; // NPC 스텐딩 이미지

    // 아틀라스 방식의 스프라이트 배열
    private SpriteAtlas loadedAtlas;

    /* NPC 이미지 설정: 세션 데이터 기반 */
    public void SetNPCImage()
    {
        CharacterData npcInfo = GetSessionData().nowNpcInfo; // 현재 NPC 정보 가져오기

        // 스텐딩 이미지 업데이트
        loadedAtlas = Resources.Load<SpriteAtlas>(npcInfo.standingImage);
        if (loadedAtlas == null)
        {
            Debug.LogError("아틀라스를 찾을 수 없습니다! Resources 폴더와 파일명을 확인하세요.");
            return;
        }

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
            npcStandingImage.enabled = true;
            npcStandingImage.sprite = targetSprite;
        }
        else
        {
            npcStandingImage.enabled = false;
        }
    }
}
