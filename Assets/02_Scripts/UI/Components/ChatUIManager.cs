/// <summary>
/// 채팅창의 기능을 직접적으로 제어하고 상호작용을 처리하는 스크립트입니다.
/// 플레이어의 입력을 받아 채팅창에 띄우는 역할을 수행하며, AI의 답변 출력 기능도 수행합니다.
/// </summary>
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;

public class ChatUIManager : DataConector
{
    [Header("chat UI")]
    [SerializeField] private TMP_Text chatDisplayText;          // 채팅창 텍스트
    [SerializeField] private TMP_InputField chatInputField;     // 대화를 입력하기 위한 InputField
    [SerializeField] private GameObject bubbleMessage;          // BubbleMessage를 띄우기 위한 패널
    [SerializeField] private TMP_Text bubbleText;
    [SerializeField] private TMP_Text skipHintText;             // "Enter로 넘기기" 안내 문구
    [SerializeField] private float blinkInterval = 1.0f;        // 깜빡임 속도 (인스펙터 조절)
    [SerializeField] private float bubbleMaxWidth = 600;        // 말풍선의 최대 너비
    private int bubbleMessageVersion = 0;                       // 말풍선 취소 토큰 (새 메시지 도착 시 증가)

    [Header("Data")]  
    [SerializeField] private SessionData sessionData;           // 세션 데이터 (대화 기록 포함)
    private List<string> chatHistory;                           // 채팅 기록

    [Header("Audio References")]
    public AudioSource sfxSource;                               // 효과음 재생용 AudioSource
    public AudioClip typingSound;                               // 타이핑 효과음
    public AudioClip[] messageSounds;                           // 메시지 도착 효과음

    /// 상태 변수 /// 
    private bool isWaiting;                                     // 무언가를 기다려 입력이 불가능한 상태인지 체크
    public bool isTyping;                                       // AI가 답변을 타이핑 중인지 여부를 나타내는 변수
    private Coroutine bubbleCoroutine;                          // 말풍선 코루틴 참조 변수
    public bool SetIsWaiting(bool value) => isWaiting = value;  // 외부에서 isWaiting 상태를 설정할 수 있는 Set 함수
    private Coroutine blinkCoroutine;                           // 안내 문구 깜빡임 코루틴 레퍼런스
    public bool isPlayTalkSound;                                // 대화 사운드 재생 여부
    /// 이벤트 ///
    public static Action<string> OnChatUpdated;                 // 채팅이 업데이트 될 때마다 호출되는 이벤트 (감정 상태 전달용) 

    void Awake()
    {
        // 초기 상태에서 안내 문구 비활성화 (Start에서 불리면 연출 시작 후 꺼질 위험이 있음)
        if (skipHintText != null)
            skipHintText.gameObject.SetActive(false);
    }

    void Start()
    {
        // 엔터키 입력 시 채팅 제출 이벤트 리스너 등록
        if (chatInputField != null)
            chatInputField.onSubmit.AddListener(OnSubmitChat);

        // 컴포넌트 초기화
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    /* "Enter로 넘기기" 안내 문구 활성화 및 연출 제어 */
    public void SetSkipHintVisible(bool visible)
    {
        if (skipHintText == null) return;

        if (visible)
        {
            skipHintText.gameObject.SetActive(true);
            if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
            blinkCoroutine = StartCoroutine(BlinkTextCoroutine());
        }
        else
        {
            if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
            skipHintText.gameObject.SetActive(false);
        }
    }

    /* 안내 문구 부드러운 깜빡임 코루틴 */
    private IEnumerator BlinkTextCoroutine()
    {
        Color originalColor = skipHintText.color;

        while (true)
        {
            // Mathf.PingPong을 이용해 0~1 사이를 blinkInterval 주기로 반복
            // Time.unscaledTime을 사용하여 게임 속도(TimeScale)에 영향을 받지 않도록 처리
            float alpha = Mathf.PingPong(Time.unscaledTime / blinkInterval, 1.0f);
            skipHintText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }
    }

    /* AI 채팅 시작을 위한 UI 초기화 */
    public void InitAIChat(SessionData _sessionData)
    {
        // 런타임에 안내 문구(SkipHintText) 자동 찾기 (비활성화 상태 포함)
        if (skipHintText == null)
        {
            TMP_Text[] allTexts = transform.root.GetComponentsInChildren<TMP_Text>(true);
            foreach (var txt in allTexts)
            {
                if (txt.gameObject.name == "SkipHintText")
                {
                    skipHintText = txt;
                    break;
                }
            }
        }

        // 입력 내용 모두 삭제 (채팅창 초기화)
        chatDisplayText.text = "";
        // AI 대기 상태 초기화
        SetIsWaiting(false);
        // 채팅 기록 초기화
        chatHistory = new List<string>();
        // 세션 데이터 초기화
        this.sessionData = _sessionData;
        // 채팅창 활성화
        chatInputField.interactable = true;
        // 대기 애니메이션 초기화
        StartCoroutine(WaitMessageAnimation());
        //말풍선 텍스트 초기화
        bubbleMessage.SetActive(false);
        // 효과음 출력 여부 초기화
        isPlayTalkSound = true;
    }

    /* AI에 대한 응답으로 변한 감정 상태를 반영한 출력 */
    public void UpdateChat()
    {
        // 답변이 도착 했으므로 대기 상태 해제
        SetIsWaiting(false);
        
        // 데이터 유효성 검사
        if (sessionData == null || sessionData.chatHistory == null || sessionData.chatHistory.Count == 0)
        {
            Debug.LogWarning("[ChatUIManager] 업데이트할 채팅 기록이 없습니다.");
            return;
        }

        // 대화 기록에서 가장 최근 메시지 가져오기
        Message latestMessage = sessionData.chatHistory[^1];
        
        // 인덱스 범위 체크
        if (sessionData.npcList == null || sessionData.nowNpcIdx >= sessionData.npcList.Count)
        {
            Debug.LogWarning("[ChatUIManager] 유효하지 않은 NPC 인덱스입니다.");
            return;
        }

        // 현재 NPC 이름 가져오기
        string npcName = sessionData.npcList[sessionData.nowNpcIdx].DisplayName;
        UpdateChatMessage(npcName, latestMessage.Content);
    }

    /* 메세지만 출력하는 경우 */
    public void UpdateChatMessage(string npcName, string message)
    {
        Debug.Log($"[ChatUIManager] {npcName}: {message}");

        // 새로운 메시지를 채팅창에 추가
        chatDisplayText.text += $"{npcName}: {message}\n";
        
        // 버전 증가로 이전 타이핑을 취소 표시
        bubbleMessageVersion++;
        int myVersion = bubbleMessageVersion;
        
        // 현재 타이핑 중인 말풍선이 있다면 중단 및 사운드 정리
        if (bubbleCoroutine != null)
        {
            StopCoroutine(bubbleCoroutine);
            bubbleCoroutine = null;
        }
        if (sfxSource != null)
        {
            sfxSource.Stop();
            sfxSource.loop = false;
        }
        
        // 말풍선 텍스트 초기화 (새로운 메시지를 위해 이전 텍스트 제거) 및 활성화
        if (bubbleText != null) bubbleText.text = "";
        if (bubbleMessage != null) bubbleMessage.SetActive(true);
        
        // 새로운 메세지를 말풍선으로 출력(버전 토큰 전달)
        bubbleCoroutine = StartCoroutine(ShowBubbleMessage(message, myVersion));
        // 메시지 도착 효과음 랜덤하게 재생
        if (sfxSource != null && messageSounds != null && messageSounds.Length > 0 && isPlayTalkSound)
        {
            int randomIndex = UnityEngine.Random.Range(0, messageSounds.Length);
            sfxSource.PlayOneShot(messageSounds[randomIndex]);
        }
    }

    /* 말풍선 메시지 코루틴 */
    IEnumerator ShowBubbleMessage(string message, int version = 0)
    {
        int myVersion = version;
        
        // 말풍선 패널 활성화
        if (bubbleMessage != null) bubbleMessage.SetActive(true);
        
        // 말풍선 텍스트 초기화
        if (bubbleText != null) bubbleText.text = "";
        
        // 타이핑 효과 실행 및 끝날 때까지 대기 (TypeText는 버전 불일치 시 조기종료)
        yield return StartCoroutine(TypeText(message, 0.05f, myVersion));
        
        // 만약 중간에 새로운 메시지가 들어와 버전이 변경되었다면 종료
        if (myVersion != bubbleMessageVersion)
            yield break;
        
        // 타이핑 완료 후 3초 대기
        yield return new WaitForSeconds(3f);
        
        // 대기 중에 새로운 메시지가 들어왔는지 다시 확인
        if (myVersion != bubbleMessageVersion)
            yield break;
        
        // 말풍선 패널 비활성화
        if (bubbleMessage != null) bubbleMessage.SetActive(false);
        
        // 말풍선 텍스트 초기화 (다음 메시지 출력을 위해)
        if (bubbleText != null) bubbleText.text = "";
        
        // 현재 코루틴 참조를 정리 (현재 버전일 때만)
        if (bubbleCoroutine != null) bubbleCoroutine = null;
    }

    /* 타이핑 효과 코루틴 */
    IEnumerator TypeText(string text, float speed, int version = 0)
    {
        isTyping = true;
        //if (bubbleText != null) bubbleText.text = "";
        
        // 타이핑 사운드 시작
        if (sfxSource != null && typingSound != null)
        {
            sfxSource.clip = typingSound;
            sfxSource.loop = true;
            sfxSource.Play();
        }

        foreach (char letter in text.ToCharArray())
        {
            // 취소 토큰 확인: 다른 메시지가 왔다면 조기 종료
            if (version != bubbleMessageVersion)
            {
                if (sfxSource != null)
                {
                    sfxSource.Stop();
                    sfxSource.loop = false;
                }
                isTyping = false;
                yield break;
            }

            if (bubbleText != null)
            {
                bubbleText.text += letter;
                
                // 텍스트 너비 확인 및 최대 너비 초과 시 줄바꿈 처리
                if (IsTextExceedingMaxWidth())
                {
                    // 마지막 문자가 공백이 아니면, 마지막 단어를 다음 줄로 이동
                    if (letter != ' ')
                    {
                        HandleLineBreak();
                    }
                }
            }
            yield return new WaitForSeconds(speed);
        }

        // 타이핑 완료 후 사운드 중지
        if (sfxSource != null)
        {
            sfxSource.Stop();
            sfxSource.loop = false;
        }
        isTyping = false;
    }

    /* 텍스트가 최대 너비를 초과하는지 확인 */
    private bool IsTextExceedingMaxWidth()
    {
        if (bubbleText == null || bubbleText.textInfo == null)
            return false;

        // 선호하는 너비(preferred width) 계산
        bubbleText.ForceMeshUpdate();
        float preferredWidth = bubbleText.GetPreferredValues().x;

        return preferredWidth > bubbleMaxWidth;
    }

    /* 최대 너비 초과 시 줄바꿈 처리 */
    private void HandleLineBreak()
    {
        if (bubbleText == null || string.IsNullOrEmpty(bubbleText.text))
            return;

        string currentText = bubbleText.text;
        int lastSpaceIndex = currentText.LastIndexOf(' ');

        // 현재 줄에서 마지막 공백을 찾아서 그 위치에 줄바꿈 삽입
        if (lastSpaceIndex > 0 && lastSpaceIndex < currentText.Length - 1)
        {
            // 공백 이후의 텍스트를 다음 줄로 이동
            string beforeBreak = currentText.Substring(0, lastSpaceIndex);
            string afterBreak = currentText.Substring(lastSpaceIndex + 1);
            bubbleText.text = beforeBreak + "\n" + afterBreak;
        }
    }

    /* 채팅창 초기화 */
    public void ClearChat()
    {
        if (chatDisplayText != null)
            chatDisplayText.text = "";
    }

    /* 엔터 키 입력시 플레이어가 입력한 채팅 내용을 받아 세션 데이터에 전송*/
    private async void OnSubmitChat(string message)
    {
        if(isWaiting) return; // 대기 중이라면 입력 무시

        // 아무런 입력이 없을 경우나 공백만 있는 경우 입력을 무시
        if(string.IsNullOrWhiteSpace(message) || isWaiting)
        {
            // 대신 포커스는 계속 유지
            chatInputField.ActivateInputField();
            return;    
        }

        Debug.Log($"[ChatUIManager] 플레이어: {message}");

        // 메세지를 채팅창에 추가
        chatDisplayText.text += $"주인공: {message}\n";
        // 입력창 비움
        chatInputField.text = "";
        // 다음 입력에 대비해 포커스는 계속 유지
        chatInputField.ActivateInputField();


        // NPCInteraction에게 플레이어의 채팅 내용 전송 요청
        OnChatUpdated?.Invoke(message); // 플레이어 채팅 전송 내용 업데이트
        
        // AI의 답변을 기다리는 상태로 전환
        isWaiting = true; 
        // 대기 애니메이션 시작
        StartCoroutine(WaitMessageAnimation());
    }

    /* 대기 메시지 애니메이션 코루틴 */
    IEnumerator WaitMessageAnimation()
    {
        // 현재까지의 진짜 채팅 기록(원본)을 임시로 저장해둡니다.
        string originalChat = chatDisplayText.text;
        
        int dotCount = 0;
            
        // AI의 답변이 도착하기 전(isWaitingForAI == true)까지 계속 무한반복
        while (isWaiting)
        {
            // 원본 채팅 텍스트 뒤에 색상 태그가 씌워진 "답변을 기다리는 중..." 텍스트를 붙여서 보여줍니다.
            // new string('.', dotCount)를 사용하면 '.' 문자가 dotCount 개수만큼 반복생성됩니다.
            chatDisplayText.text = originalChat + $"<color=#808080>답변을 기다리는 중{new string('.', dotCount)}</color>\n";
            
            dotCount = (dotCount + 1) % 4; // 0, 1, 2, 3으로 순환 반복
            
            yield return new WaitForSeconds(0.7f); // 0.7초 대기 후 다음 줄 실행
        }
        
        // AI 답변이 도착해서 while문이 종료되면, "기다리는 중" 텍스트가 붙기 전의 원본 텍스트로 되돌려짐
        chatDisplayText.text = chatDisplayText.text.Replace($"<color=#808080>답변을 기다리는 중{new string('.', dotCount)}</color>\n", "");
    }

    public void IsChatDisable(bool value)
    {
        chatInputField.interactable = !value;
    }
}