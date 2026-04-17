using System;

// 이 클래스는 어느 AD에도 속하지 않거나, 가장 하위 AD에 둡니다.
public static class AudioEvents
{
    // 볼륨 변경 신호를 보낼 '전광판'입니다.
    public static Action<float> OnBGMVolumeChanged;
    public static Action<float> OnSFXVolumeChanged;
}