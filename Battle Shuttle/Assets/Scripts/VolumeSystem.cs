using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using PlayerPrefs = RedefineYG.PlayerPrefs;
public class VolumeSystem : MonoBehaviour
{
    [SerializeField] private Slider volumeSFX;
    [SerializeField] private Slider volumeOST;
    [SerializeField] private AudioMixerGroup volumeMixerGroup;
    private float sfx, ost;
    [SerializeField] private bool menu;
    private void Start()
    {
        if(PlayerPrefs.HasKey("SFX"))
        {
            volumeSFX.value = PlayerPrefs.GetFloat("SFX");
            volumeOST.value = PlayerPrefs.GetFloat("OST");
        }
        else
        {
            volumeSFX.value = 0.5f;
            volumeOST.value = 0.5f;
        }
        VolumeFunction();
    }
    public void VolumeFunction()
    {
        if (volumeSFX.value > 0.02f) sfx = -30 + volumeSFX.value * 30;
        else sfx = -80;
        if (volumeOST.value > 0.02f) ost = -30 + volumeOST.value * 30;
        else ost = -80;
        volumeMixerGroup.audioMixer.SetFloat("SFX", sfx);
        volumeMixerGroup.audioMixer.SetFloat("OST", ost);
        PlayerPrefs.SetFloat("SFX", volumeSFX.value);
        PlayerPrefs.SetFloat("OST", volumeOST.value);
    }
    private void Update()
    {
        if (Time.timeScale == 0 || menu) VolumeFunction();
    }
}
