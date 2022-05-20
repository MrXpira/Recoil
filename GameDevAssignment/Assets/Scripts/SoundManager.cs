using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public void ChangeVolume(AudioSource audioSource)
    {
        Slider slider = gameObject.GetComponent<Slider>();
        audioSource.volume = slider.value;
    }
}
