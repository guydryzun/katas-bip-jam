using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class soundManager : MonoBehaviour
{
    [SerializeField] private List<AudioClip> musicClips = new List<AudioClip>(), sfxClips = new List<AudioClip>();
    [SerializeField] public AudioSource wind, voice, main, sfx;
    public string playing = "wind";
    public double musicVolume = 0.5, sfxVolume = 0.5;
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        voice.clip = musicClips[0];
        main.clip = musicClips[1];
        wind.clip = musicClips[2];
        wind.Play();
    }

    public void playMusicClip(int clipIndex)
    {
        if (clipIndex == 0)
        {
            if (playing == "wind")
            {
                voice.Play();
                playing = "voice";
                wind.mute = true;
            }
            else if (playing == "voice")
            {
                voice.mute = true;
                playing = "voice mute";
            }
            else if (playing == "voice mute")
            {
                playing = "voice";
                voice.mute = false;
            }
        }
        else if (clipIndex == 1)
        {
            voice.mute = true;
            main.Play();
            playing = "main";
        }
    }

    public void playSfxClip(int clipIndex)
    {
        sfx.PlayOneShot(sfxClips[clipIndex]);
    }
}
