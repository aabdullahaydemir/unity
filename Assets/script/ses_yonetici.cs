using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ses_yonetici : MonoBehaviour
{
    public ses[] sesler;
    private sorular sorular_ses;

    private void Awake()
    {
        foreach(var s in sesler)
        {
            sorular_ses = FindObjectOfType<sorular>();
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetInt("ses_ayar") == 1)
        {
            Play("oyun_sesi");
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play(string name)
    {
        ses s = Array.Find(sesler,Sound=>Sound.name==name);
        s.source.Play();
    }
    public void Stop(string name)
    {
        ses s = Array.Find(sesler, Sound => Sound.name == name);
        s.source.Stop();
    }
}
