using UnityEngine;
using UnityEngine.UI;

public class SettingUI : MonoBehaviour
{
    [Header("UI References")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Toggle fullScreenToggle;

    private void Start()
    {
        // 1. 저장된 데이터 불러오기
        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 0.75f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        bool isFull = PlayerPrefs.GetInt("IsFullScreen", 1) == 1;

        // 2. UI 초기 상태 설정
        bgmSlider.value = savedBGM;
        sfxSlider.value = savedSFX;
        fullScreenToggle.isOn = isFull;

        // 3. 시작하자마자 현재 값으로 신호 쏘기 (초기 볼륨 적용)
        ApplyAllSettings();

        // 4. UI 이벤트 연결
        bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        fullScreenToggle.onValueChanged.AddListener(OnFullScreenToggle);
    }

    private void OnBGMChanged(float value)
    {
        AudioEvents.OnBGMVolumeChanged?.Invoke(value);
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    private void OnSFXChanged(float value)
    {
        AudioEvents.OnSFXVolumeChanged?.Invoke(value);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    private void OnFullScreenToggle(bool isFull)
    {
        Screen.fullScreen = isFull;
        PlayerPrefs.SetInt("IsFullScreen", isFull ? 1 : 0);
        Debug.Log("전체 화면 상태: " + isFull);
    }

    private void ApplyAllSettings()
    {
        AudioEvents.OnBGMVolumeChanged?.Invoke(bgmSlider.value);
        AudioEvents.OnSFXVolumeChanged?.Invoke(sfxSlider.value);
        Screen.fullScreen = fullScreenToggle.isOn;
    }
}