using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioClip adimSesleri;
    public AudioSource audioSource;
   
    public void Sound1()
    {
        float sesSiddeti = Random.Range(0.8f, 1f);

        audioSource.PlayOneShot(adimSesleri, sesSiddeti);
    }
}
