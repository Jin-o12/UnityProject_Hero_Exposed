// /// <summary>
// /// 인게임 화면의 메인 UI를 관리하는 스크립트 입니다.
// /// 게임 화면 UI들의 동작 기능을 구현하고 특정 이벤트를 UIManager에게 전달합니다.
// /// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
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
}
