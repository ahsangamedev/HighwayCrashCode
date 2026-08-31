using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;


    public static AudioManager instance;


    [SerializeField] AudioClip buttonSFX;
    [SerializeField] AudioClip mainMenuMusic;
    [SerializeField] AudioClip Level01Music;

    private AudioSource musicSource;
    private AudioSource uiSource;



    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }


        AudioSource[] source = GetComponents<AudioSource>();
        musicSource = source[0];
        uiSource = source[1];

    }


    public void PlayMenuMusic()
    {
        if(musicSource.isPlaying && musicSource.clip == mainMenuMusic)
        {
            return;
        }

        musicSource.clip = mainMenuMusic;
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.2f;
        musicSource.Play();
    }
    public void PlayLevel01Music()
    {
        musicSource.clip = Level01Music;
        musicSource.playOnAwake = true;
        musicSource.loop = true;
        musicSource.volume = 0.2f;
        musicSource.Play();
    }

    public void PlayButtonSound()
    {
        uiSource.volume = 0.7f;
        uiSource.PlayOneShot(buttonSFX);
    }

    public void StopLevel01Music()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }





}
