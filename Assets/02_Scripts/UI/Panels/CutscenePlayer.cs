using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CutscenePlayer : DataConector, IPanelBase
{
    [Header("UI References")]
    public Image imgCutView;
    public TextMeshProUGUI txtScript;
    
    [Header("Extra UI (스킵 & 점멸 텍스트)")]
    public Button btnSkipAll;               
    public TextMeshProUGUI txtClickPrompt;  
    public float blinkSpeed = 2.0f;         
    
    [Header("Audio References")]
    public AudioSource musicSource; 
    public AudioSource sfxSource;   
    public AudioClip typingSound;    
    public AudioClip crashSound;     

    [Header("Cutscene Data")]
    public List<CutData> cuts; 
    public CutSceneType currentSceneType; 

    private int currentCutIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private string currentCutText;
    private bool revealTextWhenLoaded;
    private float typingSpeed = 0.05f;
    
    // 씬이 종료되었는지 체크하는 변수
    private bool isEnding = false; 

    void Start()
    {
        // musicSource가 존재하고, 아직 재생 중이 아닐 때만(예: Inspector에서 직접 할당된 경우) 실행
        if (musicSource != null && !musicSource.isPlaying) 
        {
            musicSource.Play();
            StartCoroutine(FadeInMusic(1.0f)); 
        }
        
        if (btnSkipAll != null)
        {
            btnSkipAll.onClick.AddListener(SkipAllCutscene);
        }

        // 매니저가 이미 재생을 시작한 경우에는 첫 컷을 다시 불러오지 않습니다.
        if (typingCoroutine == null && cuts != null && cuts.Count > 0)
        {
            PlayCut(0);
        }
    }

    public void PlayCutscene(CutsceneStep _cutscene)
    {
        if (_cutscene == null || _cutscene.cutScene == null || _cutscene.cutScene.Count == 0)
        {
            Debug.LogWarning("[CutscenePlayer] 재생할 컷씬 데이터가 없습니다.");
            return;
        }

        // 외부에서 받은 컷씬 데이터로 교체 후 처음부터 재생
        cuts = _cutscene.cutScene;
        currentSceneType = _cutscene.sceneType;
        currentCutIndex = 0;
        isEnding = false;

        // BGM 처리: 새로운 배경음악이 설정되어 있다면 재생
        if (musicSource != null && _cutscene.backgroundMusic != null)
        {
            musicSource.Stop();
            musicSource.clip = _cutscene.backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
            StartCoroutine(FadeInMusic(1.0f));
        }

        PlayCut(0);
    }

    void Update()
    {
        // 씬 종료 처리가 되었으면 마우스나 스페이스바 입력을 완전 무시함
        if (isEnding || cuts == null || cuts.Count == 0) return;

        if (txtClickPrompt != null)
        {
            txtClickPrompt.gameObject.SetActive(!isTyping); 
            
            if (!isTyping)
            {
                Color color = txtClickPrompt.color;
                color.a = 0.2f + Mathf.PingPong(Time.time * blinkSpeed, 0.8f);
                txtClickPrompt.color = color;
            }
        }

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                RevealCurrentCut();
            }
            else
            {
                currentCutIndex++;
                if (currentCutIndex < cuts.Count)
                {
                    PlayCut(currentCutIndex);
                }
                else
                {
                    EndCutscene();
                }
            }
        }
    }

    /* 컷씬 실행 */
    void PlayCut(int index)
    {
        if (cuts == null || cuts.Count <= index) return;
        CutData currentCut = cuts[index];
        
        if (imgCutView != null && currentCut.cutImage != null)
        {
            imgCutView.sprite = currentCut.cutImage;
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            StopTypingSound();
        }

        // 번역문을 불러오는 동안 클릭하면 로드가 끝난 뒤 전체 문장을 표시합니다.
        currentCutText = null;
        revealTextWhenLoaded = false;
        isTyping = true;
        if (txtScript != null) txtScript.text = "";

        typingCoroutine = StartCoroutine(LoadAndTypeCut(currentCut));
    }

    IEnumerator LoadAndTypeCut(CutData cut)
    {
        string text = cut.scriptText;
        var localizedScript = cut.localizedScript;
        if (localizedScript != null && !localizedScript.IsEmpty)
        {
            var entry = LocalizationSettings.StringDatabase.GetTableEntryAsync(
                localizedScript.TableReference, localizedScript.TableEntryReference,
                localizedScript.LocaleOverride, localizedScript.FallbackState);
            if (!entry.IsDone) yield return entry;

            if (entry.Status == AsyncOperationStatus.Succeeded)
            {
                string translation = entry.Result.Entry?.GetLocalizedString(localizedScript.Arguments);
                if (!string.IsNullOrEmpty(translation)) text = translation;
            }
        }

        currentCutText = string.IsNullOrEmpty(text) ? " " : text;
        if (revealTextWhenLoaded)
        {
            FinishTyping();
            yield break;
        }
        
        if (sfxSource != null && typingSound != null)
        {
            sfxSource.clip = typingSound;
            sfxSource.loop = true;
            sfxSource.Play();
        }

        foreach (char letter in currentCutText)
        {
            if (txtScript != null) txtScript.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        FinishTyping();
    }

    private void RevealCurrentCut()
    {
        if (currentCutText == null)
        {
            revealTextWhenLoaded = true;
            return;
        }

        StopCoroutine(typingCoroutine);
        FinishTyping();
    }

    private void FinishTyping()
    {
        if (txtScript != null) txtScript.text = currentCutText;
        StopTypingSound();
        isTyping = false;
        typingCoroutine = null;
    }

    private void StopTypingSound()
    {
        if (sfxSource != null && typingSound != null && sfxSource.clip == typingSound)
        {
            sfxSource.loop = false;
            sfxSource.Stop();
        }
    }

    IEnumerator FadeInMusic(float duration)
    {
        float startVolume = 0;
        musicSource.volume = 0;
        while (musicSource.volume < 0.5f)
        {
            musicSource.volume += startVolume + (Time.deltaTime / duration);
            yield return null;
        }
    }


    public void SkipAllCutscene()
    {
        // 이미 종료 처리가 되었으면 스킵 버튼도 무시
        if (isEnding || cuts == null || cuts.Count == 0) return;

        // 이미 마지막 컷이거나 그 이상을 넘어간 상태라면 (== 를 >= 로 변경)
        if (currentCutIndex >= cuts.Count - 1)
        {
            if (isTyping)
            {
                RevealCurrentCut();
            }
            else 
            {
                EndCutscene();
            }
        }
        else
        {
            // 마지막 컷으로 이동
            currentCutIndex = cuts.Count - 1;
            PlayCut(currentCutIndex);
        }
    }

    void EndCutscene()
    {
        // 씬 이동을 시도하는 즉시 상태를 잠금  
        isEnding = true; 

        if (currentSceneType == CutSceneType.Intro)
        {
            DataConector.RequestLoadGame();
        }
        else
        {
            DataConector.RequestLoadEnd();
        }
    }
}
