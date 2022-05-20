using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public Slider slider;
    public void ChangeVolume(AudioSource audioSource)
    {
        audioSource.volume = slider.value;
    }
}
