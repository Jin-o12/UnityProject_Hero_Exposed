using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class IDCardDisplay : DataConector
{      
    [Header("UI Elements")]
    [SerializeField] private TMP_Text npcNameInfo; // NPC 이름
    [SerializeField] private TMP_Text npcRaceInfo; // NPC 종족
    [SerializeField] private TMP_Text npcPositionInfo; // NPC 위치
    //[SerializeField] private Image npcIdCardImage; // NPC ID 카드 이미지

    public void OnEnable()
    {
        UpdateNPCInfo(); // NPC 정보 업데이트
    }

    /* NPC 정보 업데이트 */
    public void UpdateNPCInfo()
    {
        CharacterData npcInfo = GetSessionData()?.nowNpcInfo; // 현재 NPC 정보 가져오기
        if (npcInfo != null)
        {
            npcNameInfo.text = $"{npcInfo.name}";
            npcRaceInfo.text = $"{npcInfo.race}";
            npcPositionInfo.text = $"{npcInfo.position}";
        }

        // 종족에 따라 다른 ID 카드 이미지를 로드하여 설정하는 기능 추후 추가
        // npcIdCardImage.sprite = Resources.Load<Sprite>($"Data/IDCard/01_Profile");

        // 출입 허가증 업데이트
    }
}
