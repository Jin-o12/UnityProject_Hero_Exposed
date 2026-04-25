using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RadioController : MonoBehaviour
{
    [Header("Audio Components")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Animator animator;
    
    [Header("Playlist Settings")]
    [Tooltip("등록할 음원 파일들을 여기에 넣으세요.")]
    [SerializeField] private AudioClip[] playlist;
    [SerializeField] private bool autoPlayNext = true;

    [Header("UI Buttons (Optional)")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button playPauseButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button repeatButton; // [추가] 반복 재생 버튼

    private int currentIndex = 0;
    private bool isPaused = false;
    private bool isRepeatMode = false; // [추가] 반복 재생 모드 여부
    private bool isOperating = false; // [추가] 조작 중 중복 클릭 방지
    private float responseDelay = 0.4f; // [추가] 구형 기기 반응 지연 시간

    private void Awake()
    {
        // AudioSource가 할당되지 않았다면 컴포넌트에서 찾아보거나 추가합니다.
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Animator가 할당되지 않았다면 찾아봅니다.
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        
        // 라디오이므로 루프는 끕니다 (수동으로 다음 곡 재생을 위해)
        audioSource.loop = false;
    }

    private void Start()
    {
        if (playlist == null || playlist.Length == 0)
        {
            Debug.LogWarning("Radio: Playlist is empty! Please assign AudioClips in the Inspector.");
            return;
        }

        // [추가] 씬 로드 시 플레이리스트 순서를 무작위로 섞습니다.
        ShufflePlaylist();

        // 버튼 리스너 등록 (지연 시간을 두어 구형 기기 느낌을 냅니다)
        if (prevButton != null) prevButton.onClick.AddListener(() => { StartCoroutine(DelayedAction(PlayPrevious)); DeselectButton(); });
        if (playPauseButton != null) playPauseButton.onClick.AddListener(() => { StartCoroutine(DelayedAction(TogglePlayPause)); DeselectButton(); });
        if (nextButton != null) nextButton.onClick.AddListener(() => { StartCoroutine(DelayedAction(PlayNext)); DeselectButton(); });
        if (repeatButton != null) repeatButton.onClick.AddListener(() => { StartCoroutine(DelayedAction(ToggleRepeatMode)); DeselectButton(); });

        // 버튼 내비게이션 비활성화 (Alt+Tab 등 키보드 간섭 방지)
        SetNavigationNone(prevButton);
        SetNavigationNone(playPauseButton);
        SetNavigationNone(nextButton);
        SetNavigationNone(repeatButton);

        // 모든 곡을 미리 메모리에 로드하여 전환 시 렉 방지
        StartCoroutine(PreloadAllAudioClips());
    }

    /// <summary>
    /// 구형 기기의 반응 속도를 시뮬레이션합니다.
    /// </summary>
    private IEnumerator DelayedAction(System.Action action)
    {
        if (isOperating) yield break;

        isOperating = true;
        yield return new WaitForSeconds(responseDelay);
        action.Invoke();
        isOperating = false;
    }

    /// <summary>
    /// 클릭 후 버튼의 포커스를 해제합니다.
    /// </summary>
    private void DeselectButton()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    /// <summary>
    /// 모든 오디오 클립의 데이터를 미리 로드합니다.
    /// </summary>
    private IEnumerator PreloadAllAudioClips()
    {
        foreach (var clip in playlist)
        {
            if (clip != null && clip.loadState != AudioDataLoadState.Loaded)
            {
                clip.LoadAudioData();
                while (clip.loadState == AudioDataLoadState.Loading)
                {
                    yield return null;
                }
            }
        }

        // 로드가 완료된 후 씬 입장 시 랜덤 재생
        currentIndex = Random.Range(0, playlist.Length);
        PlayCurrentTrack();
    }

    private void Update()
    {
        // 앱이 포커스를 잃었을 때(Alt+Tab 등)는 자동 재생 체크를 하지 않습니다.
        if (!Application.isFocused) return;

        // 곡이 끝났을 때
        if (!audioSource.isPlaying && !isPaused)
        {
            if (isRepeatMode)
            {
                PlayCurrentTrack(); // 현재 곡 다시 재생
            }
            else if (autoPlayNext)
            {
                PlayNext(); // 다음 곡 자동 재생
            }
        }
    }

    /// <summary>
    /// 재생/일시정지 토글
    /// </summary>
    public void TogglePlayPause()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            isPaused = true;
            if (animator != null) animator.speed = 0f; // 애니메이션 일시정지
            Debug.Log("Radio: Paused");
        }
        else
        {
            if (isPaused)
            {
                audioSource.UnPause();
            }
            else
            {
                PlayCurrentTrack();
            }
            isPaused = false;
            if (animator != null) animator.speed = 1f; // 애니메이션 재생
            Debug.Log("Radio: Playing");
        }
    }

    /// <summary>
    /// 다음 곡 재생
    /// </summary>
    public void PlayNext()
    {
        currentIndex = (currentIndex + 1) % playlist.Length;
        PlayCurrentTrack();
    }

    /// <summary>
    /// 이전 곡 재생
    /// </summary>
    public void PlayPrevious()
    {
        currentIndex = (currentIndex - 1 + playlist.Length) % playlist.Length;
        PlayCurrentTrack();
    }

    private void PlayCurrentTrack()
    {
        if (playlist == null || playlist.Length == 0) return;

        audioSource.clip = playlist[currentIndex];
        audioSource.Play();
        isPaused = false;
        
        if (animator != null) animator.speed = 1f; // 새 곡 재생 시 애니메이션 활성화
        
        //Debug.Log($"Radio: Now Playing - {playlist[currentIndex].name}");
    }

    /// <summary>
    /// 반복 재생 모드 토글
    /// </summary>
    public void ToggleRepeatMode()
    {
        isRepeatMode = !isRepeatMode;
        
        // 버튼 색상 피드백 (활성화 시 연두색)
        if (repeatButton != null)
        {
            ColorBlock cb = repeatButton.colors;
            cb.normalColor = isRepeatMode ? new Color(0.7f, 1f, 0.7f) : Color.white;
            cb.selectedColor = isRepeatMode ? new Color(0.7f, 1f, 0.7f) : Color.white;
            repeatButton.colors = cb;
        }

        Debug.Log($"Radio: Repeat Mode {(isRepeatMode ? "ON" : "OFF")}");
    }

    private void SetNavigationNone(Button button)
    {
        if (button == null) return;
        Navigation nav = button.navigation;
        nav.mode = Navigation.Mode.None;
        button.navigation = nav;
    }

    /// <summary>
    /// 플레이리스트의 순서를 무작위로 섞습니다. (Fisher-Yates Shuffle)
    /// </summary>
    private void ShufflePlaylist()
    {
        if (playlist == null || playlist.Length <= 1) return;

        for (int i = 0; i < playlist.Length; i++)
        {
            AudioClip temp = playlist[i];
            int randomIndex = Random.Range(i, playlist.Length);
            playlist[i] = playlist[randomIndex];
            playlist[randomIndex] = temp;
        }
        
        Debug.Log("Radio: Playlist shuffled.");
    }
}

