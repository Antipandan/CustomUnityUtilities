using System;
using CustomUtility;
using UnityEngine;
using Random = System.Random;

public class testAudio : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private SoundPlayer player;
    private void OnEnable()
    {
        player = SoundManager.Instance.GetFromPool();
        if (player != null && clip != null)
        {
            player.DefaultConfiguration().PlaySound(clip);
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.StopPlaySound();
        }
    }
}