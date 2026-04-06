// /// <summary>
// /// 인게임 화면의 메인 UI를 관리하는 스크립트 입니다.
// /// 게임 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
// /// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.U2D;

public class GameUIController : DataConector, IPanelBase
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text npcNameInfo; // NPC 정보 표시하는 텍스트
    [SerializeField] private Image npcStandingImage; // NPC 스텐딩 이미지

    [Header("Components")]
    [SerializeField] private MenualPopup menualPopup;

    [Header("Buttons")]
    [SerializeField] private Button permitButton; // 출입 증명서 버튼
    [SerializeField] private Button manualButton; // 메뉴얼 버튼
    
    /// Event ///
    public static Action<bool> OnDecideResult; // 감정 표현 변경 이벤트

    // 아틀라스 방식의 스프라이트 배열
    private SpriteAtlas loadedAtlas;

    private void Start()
    {
        permitButton.onClick.AddListener(((IPanelBase)this).OnPermitButton);
        manualButton.onClick.AddListener(((IPanelBase)this).OnManualButton);
    }

    /* Pass 버튼을 눌렀을 시 */
    public void OnPassButton()
    {
        Debug.Log("Pass 버튼이 눌렸습니다.");
        OnDecideResult?.Invoke(true);
    }

    /* Eject 버튼을 눌렀을 시 */
    public void OnEjectButton()
    {
        OnDecideResult?.Invoke(false);
    }

    /* NPC 정보 업데이트 */
    public void UpdateNPCInfo()
    {
        CharacterData npcInfo = GetSessionData().nowNpcInfo; // 현재 NPC 정보 가져오기
        npcNameInfo.text = $"Name: {npcInfo.idCard.name}\nRace: {npcInfo.idCard.race}\nPosition: {npcInfo.idCard.position}";

        loadedAtlas = Resources.Load<SpriteAtlas>(npcInfo.standingImage); // 스텐딩 이미지 업데이트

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
