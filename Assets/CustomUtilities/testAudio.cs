using System;
using CustomUtility;
using UnityEngine;
using Random = System.Random;

namespace CustomUtilities
{
    public class testAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        private void OnEnable()
        {
            SoundPlayer player = SoundPlayerManager.Instance.GetFromPool();
            if (player != null && clip != null)
            {
                player.RandomizeValues(new Random());
                player.PlaySound(clip);
            }
        }
    }
}