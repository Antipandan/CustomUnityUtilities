using System;
using CustomUtility;
using UnityEngine;
using Random = System.Random;

public class testAudio : CustomMonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private SoundPlayer player;
    protected override void OnEnable()
    {
        player = SoundManager.Instance.GetFromPool();
        if (player != null && clip != null)
        {
            player.DefaultConfiguration().PlaySound(clip);
        }
    }

    protected override void OnDisable()
    {
        if (player != null)
        {
            player.StopPlaySound();
        }
    }
}