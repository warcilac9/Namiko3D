using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioMixer musicVolume;

    [SerializeField]
    private AudioMixer masterVolume;

    public void SetMusicVolume(float sliderAudio)
    {
        musicVolume.SetFloat("MusicVolume", Mathf.Log10(sliderAudio) * 20);
    }

    public void SetMasterVolume(float sliderAudio)
    {
        masterVolume.SetFloat("MasterVolume", Mathf.Log10(sliderAudio) * 20);
    }
}
