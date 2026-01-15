using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundFunction : MonoBehaviour
{
    public AudioClip[] audioClips;
    public static soundFunction Instance;
    public GameObject soundObjectPrefab;
    // Start is called before the first frame update
    private void Awake()
    {
        Instance = this;
    }

    public void PlaySound(int soundIndex, float volume = 1f)
    {
        GameObject soundObject = Instantiate(soundObjectPrefab);
        soundObject.GetComponent<soundObjects>().Play(audioClips[soundIndex], volume);

    }
}
