// 잠시 보류, UI 스크립트 구조에 대한 재정비가 필요함
//
//
// /// <summary>
// /// 메인 화면의 UI를 관리하는 스크립트 입니다.
// /// 메인 화면 UI들의 동작 기능을 구현하고 팝업 활성화 여부 및 순서를 관리합니다.
// /// </summary>
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class MainUIManager : MonoBehaviour
// {
//     [Header("UI Popups Setup")]
//     [SerializeField] private UIPopupData[] popupData;

//     /* 각 UI를 Enum으로 구분하고 Dictionary로 찾아 Stack에 기록하여 UI 흐름을 관리함 */
//     public Stack<GameObject> UIflowStack = new Stack<GameObject>(); // UI 흐름을 관리할 Stack
//     private Dictionary<MainUIType, GameObject> UIDictionary = new Dictionary<MainUIType, GameObject>();

//     private void Awake()
//     {
//         // UI 및 UI 팝업 Dictionary에 등록
//         foreach(var data in popupData)
//         {   
//             // 딕셔너리에 없는 UI일 경우에만 실행
//             if(!UIDictionary.ContainsKey(data.uiType))
//             {
//                 // 딕셔너리에 UI 정보 추가
//                 UIDictionary.Add(data.uiType, data.uiObject);
//                 // 추가와 동시에 해당 UI는 비활성화
//                 data.uiObject.SetActive(false);
//             }
//         }
//     }

//     /* UI 스택에 실행 시킬 UI 추가 */
//     public void OpenPopup(MainUIType _type)
//     {
//         if(UIDictionary.TryGetValue(_type, out GameObject targetUI))
//         {
//             targetUI.SetActive(true);
//             UIflowStack.Push(targetUI);
//         }
//         else
//         {
//             Debug.Log($"{_type} 타입의 UI가 현재 딕셔너리에 없습니다.");
//         }
//     }

//     /* UI 스텍 가장 위의 값을 제거하고 이전 UI 활성화 */
//     public void ClosePopup()
//     {
//         GameObject currentPopup = UIflowStack.Pop();
//         currentPopup.SetActive(false);

//         if (UIflowStack.Count > 0)
//         {
//             UIflowStack.Peek().SetActive(true);
//         }
//     }

//     /* 게임 시작 버튼 */
//     public void OnStartButton()
//     {
//         SceneController.instance.GameSceneLoad();
//     }

//     /* 환경 설정 팝업 버튼 */
//     public void OnSettingButton()
//     {
//         OpenPopup(MainUIType.Settings);
//     }

//     /* 크레딧 팝업 버튼 */
//     public void OnCreditButton()
//     {
//         OpenPopup(MainUIType.Credit);
//     }

//     /* 게임 종료 버튼 */
//     public void OnQuitButton()
//     {
//         SceneController.instance.QuitGame();
//     }

//     /* 현재 실행되고 있는 팝업 창 닫기 */
//     public void OnCloseThisPopupButton()
//     {
//         ClosePopup();
//     }
// }

// /* UI 팝업의 정보를 저장 */
// [System.Serializable]
// public struct UIPopupData
// {
//     public GameUIType uiType;           // ui 타입 지정
//     public GameObject uiObject;  // UI 혹은 UI 프리팹 할당
// }

// public enum MainUIType
// {
//     Settings,       // 환경 설정
//     Credit          // 크레딧
// }