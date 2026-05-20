using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SoundsSystem : MonoBehaviour
{
    [Header("Audio / 語音")]
    [Tooltip("正常版被打時的音效，有兩個，會隨機撥放")]
    [SerializeField] AudioSource[] Dameged_Normal;
    [Tooltip("魔化版被打時的音效，有兩個，會隨機撥放")]
    [SerializeField] AudioSource[] Dameged_Darkside;
    [Tooltip("正常版打招呼的音效，有四個，會隨機撥放")]
    [SerializeField] AudioSource[] Spawn_Normal;
    [Tooltip("魔化版打招呼的音效，有三個，會隨機撥放")]
    [SerializeField] AudioSource[] Spawn_Darkside;
    [SerializeField] AudioSource Bonk_Sound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAudio(string Type, int RandomResult)
    {
        if (Type == "Dameged_Normal")
            Dameged_Normal[RandomResult].Play();
        if(Type == "Dameged_Darkside")
            Dameged_Darkside[RandomResult].Play();
        if(Type == "Spawn_Normal")
            Spawn_Normal[RandomResult].Play();
        if(Type == "Spawn_Darkside")
            Spawn_Darkside[RandomResult].Play();
        if(Type == "Bonk_Sound")
            Bonk_Sound.Play();
    }
}
