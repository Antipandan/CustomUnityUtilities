using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Singleton factory class that manages creation and lifecycle of <see cref="SoundPlayer" />
    /// instances throughout the application.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="Singleton{T}" /> pattern to ensure only one instance exists at a time. Provides
    /// centralized SoundPlayer initialization via CreateSoundPlayer method.
    /// </remarks>
    public sealed class SoundPlayerFactory : Singleton<SoundPlayerFactory>
    {
        /// <summary>
        /// Creates and returns a configured <see cref="SoundPlayer" /> instance with the specified audio clip.
        /// Automatically sets the AudioClip property during instantiation.
        /// </summary>
        /// <param name="audioClip">The audio clip to assign to the created player</param>
        /// <returns>The new <see cref="SoundPlayer" /> instance ready for playback</returns>
        public SoundPlayer CreateSoundPlayer(AudioClip audioClip)
        {
            SoundPlayer soundPlayer = CreateEmptySoundPlayer();
            soundPlayer.AudioClip = audioClip;
            return soundPlayer;
        }

        /// <summary>
        /// Creates an empty <see cref="SoundPlayer" /> instance without pre-configured properties.
        /// </summary>
        /// <returns>The newly created <see cref="SoundPlayer" /> instance ready for further configuration</returns>
        public SoundPlayer CreateEmptySoundPlayer()
        {
            SoundPlayer player = Instantiate(new GameObject()).AddComponent<SoundPlayer>();
            return player;
        }
    }
}