using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 사운드 매니저 예시
/// </summary>
public class AudioManager : ASingleton<AudioManager>
{
    protected override void Awake()
    {
        base.Awake();
        // 오디오 소스 초기화 등
    }

    public void PlayBGM(int BGMcode)
    {
        Debug.Log($"Playing sound: {BGMcode}");
    }

    public void PlaySFX(int SFXcode)
    {
        Debug.Log($"Playing sound: {SFXcode}");
    }


}
