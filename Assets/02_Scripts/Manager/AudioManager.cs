using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Mixer")]
    public AudioMixer mainMixer;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        // 이벤트 구독: 신호가 오면 내 함수를 실행해라!
        AudioEvents.OnBGMVolumeChanged += SetBGMVolume;
        AudioEvents.OnSFXVolumeChanged += SetSFXVolume;
    }

    private void OnDisable()
    {
        // 구독 해제: 오브젝트가 파괴될 때 연결을 끊어줍니다 (메모리 누수 방지)
        AudioEvents.OnBGMVolumeChanged -= SetBGMVolume;
        AudioEvents.OnSFXVolumeChanged -= SetSFXVolume;
    }
    public void SetBGMVolume(float sliderValue)
    {
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float db = Mathf.Log10(volume) * 20f;
    
        // 이 줄을 추가해서 콘솔창에 값이 찍히는지 보세요!
        //Debug.Log($"BGM 볼륨 신호 받음: {sliderValue} -> {db}dB"); 

        mainMixer.SetFloat("BGMVolume", db);
    }

    public void SetSFXVolume(float sliderValue)
    {
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        // "SFXVolume" 이라는 이름 확인!
        //mainMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20f);
    }
    
}