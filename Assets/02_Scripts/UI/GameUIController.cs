// /// <summary>
// /// 인게임 화면의 메인 UI를 관리하는 스크립트 입니다.
// /// 게임 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
// /// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.U2D;

public class GameUIController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text npcNameInfo; // NPC 정보 표시하는 텍스트
    [SerializeField] private Image npcStandingImage; // NPC 스텐딩 이미지

    // 아틀라스 방식의 스프라이트 배열
    private SpriteAtlas loadedAtlas;
    
    private void OnEnable()
    {
        // 인물 업데이트 이벤트 구독
        GameManager.instance.OnNPCChanged += UpdateNPCInfo;
    }

    private void OnDisable()
    {
        // 인물 업데이트 이벤트 구독 해제
        GameManager.instance.OnNPCChanged -= UpdateNPCInfo;
    }
    
    /* 출입 증명서 창 열기 */
    public void OnPermitButton()
    {
        UIManager.instance.ShowPopup(UIType.Permit);
    }

    /* 메뉴얼 창 열기 */
    public void OnManualButton()
    {
        UIManager.instance.ShowPopup(UIType.Manual);
    }

    /* 환경 설정 창 열기 */
    public void OnSettingButton()
    {
        UIManager.instance.ShowPopup(UIType.Settings);
    }

    /* Pass 버튼을 눌렀을 시 */
    public void OnPassButton()
    {
        GameManager.instance.DecisionResult(true);
    }

    /* Eject 버튼을 눌렀을 시 */
    public void OnEjectButton()
    {
        GameManager.instance.DecisionResult(false);
    }

    /* NPC 정보 업데이트 */
    public void UpdateNPCInfo()
    {
        CharacterData npcInfo = DataManager.instance.sessionData.nowNpcInfo; // 현재 NPC 정보 가져오기
        npcNameInfo.text = $"Name: {npcInfo.idCard.name}\nRace: {npcInfo.idCard.race}\nPosition: {npcInfo.idCard.position}";
        
        loadedAtlas = Resources.Load<SpriteAtlas>(DataManager.instance.sessionData.nowNpcInfo.standingImage); // 스텐딩 이미지 업데이트
        
        if (loadedAtlas == null)
        {
            Debug.LogError("아틀라스를 찾을 수 없습니다! Resources 폴더와 파일명을 확인하세요.");
            return;
        }
        ChangeExpression("00_Normal");  // 초기 표정 설정
    }

    public void ChangeExpression(string spriteName)
    {
        // 아틀라스에서 원본 파일명으로 스프라이트를 꺼냅니다.
        Sprite targetSprite = loadedAtlas.GetSprite(spriteName);

        if (targetSprite != null)
            npcStandingImage.sprite = targetSprite;
        else
            Debug.LogWarning($"아틀라스 안에 '{spriteName}' 이미지가 없습니다.");
    }
}
