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

    /* BGM 볼륨 설정 */
    public void SetBGMVolume(float sliderValue)
    {
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float db = Mathf.Log10(volume) * 20f;
        mainMixer.SetFloat("BGMVolume", db);
    }

    /* SFX 볼륨 설정 */
    public void SetSFXVolume(float sliderValue)
    {
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float db = Mathf.Log10(volume) * 20f;
        mainMixer.SetFloat("SFXVolume", db);
    }
    
}