// /// <summary>
// /// 인게임 화면의 메인 UI를 관리하는 스크립트 입니다.
// /// 게임 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
// /// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GameUIController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text npcNameInfo; // NPC 정보 표시하는 텍스트
    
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
    public void OnMenualButton()
    {
        UIManager.instance.ShowPopup(UIType.Menual);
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
    }
}
