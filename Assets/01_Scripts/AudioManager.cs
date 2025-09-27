using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicAS;
    public AudioSource sfxAS;
    public static AudioManager instance;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
           
        }
      
    }

    public void PlaySFX(AudioClip sound)
    {
        sfxAS.PlayOneShot(sound);
    }
    public void PlayRandomSFX(AudioClip sound)
    {
        sfxAS.pitch = Random.Range(1.0f, 3.0f);
        sfxAS.PlayOneShot(sound);
    }
}
