/// <summary>
/// UI 상태와 흐름을 총괄하는 코드입니다.
/// UI의 활성화 여부 및 순서를 관리하고 이미지나 텍스트의 값을 바꾸는 작업 등을 수행합니다. 
/// </summary>
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<UIManager>();
            }
            return _instance;
        }
    }

    [Header("Display")]
    [SerializeField] private TMP_Text displayInfo;                  // 화면상의 정보 텍스트

    [Header("NPC Window")]
    [SerializeField] private Image npcFaceImage;                    // npc 초상화 이미지 스프라이트

    [Header("UI Popups Setup")]
    [SerializeField] private UIPopupData[] popupData;          // 모든 UI 팝업
    

    /* 각 UI를 Enum으로 구분하고 Dictionary로 찾아 Stack에 기록하여 UI 흐름을 관리함 */
    public Stack<GameObject> UIflowStack = new Stack<GameObject>(); // UI 흐름을 관리할 Stack
    private Dictionary<UIType, GameObject> UIDictionary = new Dictionary<UIType, GameObject>();

    private void Awake()
    {
        // 인스턴스 생성
        if(_instance==null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // UI 및 UI 팝업 Dictionary에 등록
        foreach(var data in popupData)
        {   
            // 딕셔너리에 없는 UI일 경우에만 실행
            if(!UIDictionary.ContainsKey(data.uiType))
            {
                // 딕셔너리에 UI 정보 추가
                UIDictionary.Add(data.uiType, data.uiObject);
                // 추가와 동시에 해당 UI는 비활성화
                data.uiObject.SetActive(false);
            }
        }
    }

    /* UI 스택에 실행 시킬 UI 추가 */
    public void OpenPopup(UIType _type)
    {
        if(UIDictionary.TryGetValue(_type, out GameObject targetUI))
        {
            targetUI.SetActive(true);
            UIflowStack.Push(targetUI);
        }
        else
        {
            Debug.Log($"{_type} 타입의 UI가 현재 딕셔너리에 없습니다.");
        }
    }

    /* UI 스텍 가장 위의 값을 제거하고 이전 UI 활성화 */
    public void ClosePopup()
    {
        GameObject currentPopup = UIflowStack.Pop();
        currentPopup.SetActive(false);

        if (UIflowStack.Count > 0)
        {
            UIflowStack.Peek().SetActive(true);
        }
    }

    /* 출입 증명서 창 열기 */
    public void OnPermitButton()
    {
        OpenPopup(UIType.Permit);
    }

    /* 현재 실행되고 있는 팝업 창 닫기 */
    public void OnCloseThisPopupButton()
    {
        ClosePopup();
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

/* UI 팝업의 정보를 저장 */
[System.Serializable]
public struct UIPopupData
{
    public UIType uiType;           // ui 타입 지정
    public GameObject uiObject;  // UI 혹은 UI 프리팹 할당
}

/* UI 타입을 지정하고 분류 */
public enum UIType
{
    Permit,         // 출입 허가증
    Menual,         // 종족별 메뉴얼
    Settings        // 환경 설정
}