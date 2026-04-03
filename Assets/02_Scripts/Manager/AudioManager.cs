using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    // 어디서든 AudioManager.instance 로 접근할 수 있게 싱글톤 처리
    public static AudioManager instance;

    [Header("Audio Mixer")]
    public AudioMixer mainMixer; // 아까 만든 MainMixer를 여기 넣습니다.

    void Awake()
    {
        // 씬이 넘어가도 오디오 매니저가 파괴되지 않도록 유지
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

    // --- 볼륨 조절 함수 (UI 슬라이더의 0.0 ~ 1.0 값을 받습니다) ---

    public void SetBGMVolume(float sliderValue)
    {
        // 슬라이더 값이 0이면 소리를 완전히 끄기 위해 최소값을 0.0001f로 제한
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        
        // 오디오 믹서는 데시벨(dB) 단위이므로 Log10을 씌워 사람이 듣기 자연스러운 곡선으로 변환합니다.
        mainMixer.SetFloat("BGMVolume", Mathf.Log10(volume) * 20f);
    }

    public void SetSFXVolume(float sliderValue)
    {
        float volume = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        mainMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20f);
    }
}