using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class SettingUI : MonoBehaviour
{
    [Header("UI References")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Toggle fullScreenToggle;

    [Header("Gemini API Key")]
    [SerializeField] private TMP_InputField geminiKeyInput;
    [SerializeField] private Button geminiKeyApplyButton;
    [SerializeField] private LocalizeStringEvent geminiKeyNotice;

    private Coroutine geminiKeyValidation;
    private UnityWebRequest geminiKeyRequest;

    // 언어 변경 옵션 드롭다운의 언어 리스트
    private static readonly string[] LocaleCodes = { "ko", "en-US" };

    private void OnEnable()
    {
        if (geminiKeyInput == null || geminiKeyApplyButton == null || geminiKeyNotice == null)
            return;

        geminiKeyApplyButton.onClick.AddListener(ApplyGeminiKey);
        geminiKeyInput.onSubmit.AddListener(SubmitGeminiKey);
        SetGeminiKeyControls(GeminiApiKeyStore.IsSupported);
        RefreshGeminiKeyNotice();
    }

    private void OnDisable()
    {
        if (geminiKeyInput == null || geminiKeyApplyButton == null || geminiKeyNotice == null)
            return;

        geminiKeyApplyButton.onClick.RemoveListener(ApplyGeminiKey);
        geminiKeyInput.onSubmit.RemoveListener(SubmitGeminiKey);

        if (geminiKeyValidation != null)
            StopCoroutine(geminiKeyValidation);

        geminiKeyRequest?.Dispose();
        geminiKeyRequest = null;
        geminiKeyValidation = null;
        geminiKeyInput.SetTextWithoutNotify(string.Empty);
    }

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

    private void SubmitGeminiKey(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            ApplyGeminiKey();
    }

    private void ApplyGeminiKey()
    {
        if (!GeminiApiKeyStore.IsSupported || geminiKeyValidation != null)
            return;

        string apiKey = geminiKeyInput.text.Trim();
        if (apiKey.Length == 0)
        {
            if (GeminiApiKeyStore.TryRemove())
                RefreshGeminiKeyNotice();
            else
                geminiKeyNotice.SetEntry("settings.GeminiKeyStorageFailed");
            return;
        }

        if (apiKey.StartsWith("sk-", StringComparison.Ordinal) || apiKey.Any(ch => ch <= ' ' || ch >= '\u007f'))
        {
            geminiKeyNotice.SetEntry("settings.GeminiKeyRejected");
            return;
        }

        geminiKeyValidation = StartCoroutine(ValidateAndSaveGeminiKey(apiKey));
    }

    private IEnumerator ValidateAndSaveGeminiKey(string apiKey)
    {
        SetGeminiKeyControls(false);
        geminiKeyNotice.SetEntry("settings.GeminiKeyChecking");
        geminiKeyRequest = OpenAIClient.CreateGeminiKeyValidationRequest(apiKey);
        yield return geminiKeyRequest.SendWebRequest();

        bool authenticated = geminiKeyRequest.result == UnityWebRequest.Result.Success;
        long responseCode = geminiKeyRequest.responseCode;
        geminiKeyRequest.Dispose();
        geminiKeyRequest = null;
        geminiKeyValidation = null;
        SetGeminiKeyControls(true);

        if (!authenticated)
        {
            bool rejected = responseCode == 400 || responseCode == 401 ||
                            responseCode == 403 || responseCode == 404;
            geminiKeyNotice.SetEntry(rejected ? "settings.GeminiKeyRejected" : "settings.GeminiKeyCheckFailed");
            yield break;
        }

        if (!GeminiApiKeyStore.TrySave(apiKey))
        {
            geminiKeyNotice.SetEntry("settings.GeminiKeyStorageFailed");
            yield break;
        }

        geminiKeyInput.SetTextWithoutNotify(string.Empty);
        RefreshGeminiKeyNotice();
    }

    private void RefreshGeminiKeyNotice()
    {
        if (!GeminiApiKeyStore.IsSupported)
            geminiKeyNotice.SetEntry("settings.GeminiKeyUnsupported");
        else if (!GeminiApiKeyStore.TryRead(out string key))
            geminiKeyNotice.SetEntry("settings.GeminiKeyReadFailed");
        else
            geminiKeyNotice.SetEntry(key == null ? "settings.SetApiNotice" : "settings.GeminiKeyActive");
    }

    private void SetGeminiKeyControls(bool interactable)
    {
        geminiKeyInput.interactable = interactable;
        geminiKeyApplyButton.interactable = interactable;
    }

    public void SetLanguage(int _index)
    {
        if (_index < 0 || _index >= LocaleCodes.Length)
            return;

        var locale = LocalizationSettings.AvailableLocales
            .GetLocale(new LocaleIdentifier(LocaleCodes[_index]));

        if (locale == null)
        {
            Debug.LogWarning($"등록된 언어를 찾을 수 없습니다. {LocaleCodes[_index]}", this);
            return;
        }

        LocalizationSettings.SelectedLocale = locale;
    }
}
