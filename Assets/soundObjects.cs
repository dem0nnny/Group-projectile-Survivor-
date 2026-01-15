using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundObjects : MonoBehaviour
{
    public float timeLeft;
    public void Play(AudioClip ac, float volume = 1f)
    {
        AudioSource source = GetComponent<AudioSource>();
        source.volume = volume;
        source.PlayOneShot(ac);
        timeLeft = ac.length + 1f;
    }

    public void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0)
            Destroy(gameObject);
    }

}
