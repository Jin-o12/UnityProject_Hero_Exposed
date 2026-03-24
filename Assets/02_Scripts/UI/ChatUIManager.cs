using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    private static ChatManager _instance;
    public static ChatManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ChatManager>();
            }
            return _instance;
        }
    }

    [Header("chat UI")]
    [SerializeField] private TMP_Text chatDisplayText;              // 채팅창 텍스트
    [SerializeField] private TMP_InputField chatInputField;         // 대화를 입력하기 위한 InputField
    
    /* 채팅 기록 */
    [SerializeField] private List<string> playerChatHistory = new List<string>();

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
    }
    void Start()
    {
        chatInputField.onSubmit.AddListener(OnSubmitChat);
    }

    void Update()
    {
        
    }

    private void OnSubmitChat(string message)
    {       
        // 아무런 입력이 없을 경우나 공백만 있는 경우 입력을 무시
        if(string.IsNullOrWhiteSpace(message))
        {
            // 대신 포커스는 계속 유지
            chatInputField.ActivateInputField();
            return;    
        }

        playerChatHistory.Add(message);

        // 메세지를 채팅창에 추가
        chatDisplayText.text += $"주인공: {message}\n";
        // 입력창 비움
        chatInputField.text = "";
        // 다음 입력에 대비해 포커스는 계속 유지
        chatInputField.ActivateInputField();

    }
}
