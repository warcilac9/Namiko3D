using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
using System.Collections.Generic;
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer mainAudio;
    public void SetVolume(float sliderAundio)
    {
        mainAudio.SetFloat("MusicVolume", Mathf.Log10(sliderAundio) * 20);
    }
}
