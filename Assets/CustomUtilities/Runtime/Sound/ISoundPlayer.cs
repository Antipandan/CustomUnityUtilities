using UnityEngine;

namespace CustomUtility
{
    public interface ISoundPlayer
    {
        public AudioClip AudioClip { get; set; }
        
        public AudioSource AudioSource { get; }

        public float Volume
        {
            get => AudioSource != null ? AudioSource.volume : 0f;
            set
            {
                if (AudioSource != null) AudioSource.volume = Mathf.Clamp(value, 0f, 1f);  
            }
        }

        public float Pitch
        {
            get => AudioSource != null ? AudioSource.pitch : 0f;
            set
            {
                if (AudioSource != null) AudioSource.pitch = Mathf.Clamp(value, -3f, 3f);
            }
        }
        
    }
}