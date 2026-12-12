using UnityEngine;

namespace CustomUtility
{
    public sealed class SoundPlayerFactory : Singleton<SoundPlayerFactory>
    {
        public SoundPlayer CreateSoundPlayer(AudioClip audioClip)
        {
            SoundPlayer soundPlayer = CreateEmptySoundPlayer();
            soundPlayer.AudioClip = audioClip;
            return soundPlayer;
        }

        public SoundPlayer CreateEmptySoundPlayer()
        {
            SoundPlayer player = Instantiate(new GameObject()).AddComponent<SoundPlayer>();
            return player;
        }
    }
}