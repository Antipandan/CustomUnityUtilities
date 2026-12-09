using UnityEngine;

namespace CustomUtility
{
    public sealed class SoundPlayerFactory
    {
        public ISoundPlayer CreateSoundPlayer(AudioClip audioClip = null)
        {
            SoundPlayer soundPlayer = Object.Instantiate(new GameObject().AddComponent<SoundPlayer>());
            soundPlayer.AudioClip = audioClip;
            return soundPlayer;
        }
    }
}