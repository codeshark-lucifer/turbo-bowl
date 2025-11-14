using System;
using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Member;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private void Awake()
    {
        if(Instance == null) {
            Instance = this;
        } else if(Instance != this)
        {
            Destroy(this);
        }
    }
    [Serializable]
    public struct Audio
    {
        public string name;
        public AudioClip clip;
    } 

    public List<Audio> audios = new List<Audio>();
    private AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }
    public void Play(string name)
    {
        for(int i = 0; i < audios.Count; i++)
        {
            if(audios[i].name == name)
            {
                source.clip = audios[i].clip;
                source.Play();
            }
        }
    }

}

