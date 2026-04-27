using UnityEngine;
using System.Reflection;

/// <summary>
/// 횃불 불꽃 효과 컨트롤러.
/// 여러 Perlin Noise 주파수를 합성하여 실제 화염처럼 빠르고 불규칙하게 깜빡입니다.
/// Light2D 4개에 각각 붙여서 독립적으로 깜빡이게 합니다.
///
/// [사용 방법]
///  1. 각 Torch_Light_XX GameObject에 이 컴포넌트 추가
///  2. Inspector에서 Min/Max Intensity 조절
///  3. Positions는 WO_LowBG 기준 횃불 위치로 직접 조정
/// </summary>
public class TorchFlicker : MonoBehaviour
{
    [Header("== 밝기 설정 ==")]
    [Tooltip("최소 밝기 (불꽃이 가장 약할 때)")]
    [SerializeField] private float minIntensity = 0.5f;

    [Tooltip("최대 밝기 (불꽃이 가장 강할 때)")]
    [SerializeField] private float maxIntensity = 1.4f;

    [Header("== 깜빡임 특성 ==")]
    [Tooltip("기본 깜빡임 속도 (높을수록 빠름)")]
    [SerializeField] private float baseSpeed = 6f;

    [Tooltip("고주파 잔 떨림 강도 (0 = 없음, 1 = 강함)")]
    [SerializeField] private float highFreqAmount = 0.3f;

    [Tooltip("큰 흔들림 강도 (0 = 없음, 1 = 강함)")]
    [SerializeField] private float lowFreqAmount = 0.7f;

    [Header("== 색상 변화 ==")]
    [Tooltip("기본 횃불 색상 (따뜻한 주황)")]
    [SerializeField] private Color baseColor = new Color(1f, 0.55f, 0.1f, 1f);

    [Tooltip("색상 변화량 (0 = 고정색, 1 = 많이 변함)")]
    [SerializeField] private float colorVariation = 0.15f;

    // 반사를 통한 Light2D 접근 (어셈블리 없이)
    private Component light2D;
    private PropertyInfo intensityProp;
    private PropertyInfo colorProp;

    // 각 인스턴스별 고유 오프셋 (서로 다르게 깜빡이게)
    private float offset1, offset2, offset3;

    private void Start()
    {
        light2D = GetComponent("Light2D") as Component;
        if (light2D == null)
        {
            Debug.LogWarning("[TorchFlicker] " + name + ": Light2D 컴포넌트가 없습니다.");
            enabled = false;
            return;
        }

        var t = light2D.GetType();
        intensityProp = t.GetProperty("intensity");
        colorProp     = t.GetProperty("color");

        // 인스턴스별 고유 난수 오프셋
        offset1 = Random.Range(0f, 100f);
        offset2 = Random.Range(0f, 100f);
        offset3 = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float t = Time.time;

        // 저주파 (큰 흔들): 불꽃의 메인 리듬
        float low  = Mathf.PerlinNoise(t * baseSpeed * 0.4f, offset1);

        // 중주파 (중간 떨림): 불꽃의 주 깜빡임
        float mid  = Mathf.PerlinNoise(t * baseSpeed, offset2);

        // 고주파 (잔 떨림): 불꽃 표면의 빠른 떨림
        float high = Mathf.PerlinNoise(t * baseSpeed * 3.5f, offset3);

        // 세 주파수 합성
        float combined = low  * lowFreqAmount
                       + mid  * (1f - lowFreqAmount - highFreqAmount)
                       + high * highFreqAmount;
        combined = Mathf.Clamp01(combined);

        // Intensity 적용
        if (intensityProp != null)
            intensityProp.SetValue(light2D, Mathf.Lerp(minIntensity, maxIntensity, combined));

        // 색상 변화 (더 밝을수록 약간 노랗게, 어두울수록 빨갛게)
        if (colorProp != null)
        {
            Color c = baseColor;
            c.g = Mathf.Clamp01(baseColor.g + combined * colorVariation);
            colorProp.SetValue(light2D, c);
        }
    }
}
