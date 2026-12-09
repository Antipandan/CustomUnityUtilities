using JetBrains.Annotations;
using UnityEngine;
using Random = System.Random;
namespace CustomUtility
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : CustomMonoBehaviour, ISoundPlayer
    {
        [SerializeField] private AudioClip audioClip;
        [SerializeField] [Range(0f, 999999f)] [Tooltip("Time in milliseconds")] private float extraPlayTime = 0f;
        [SerializeField] [MinMax(0f, 1f)] private Vector2 volumeRange = new Vector2(0f, 1f);
        [SerializeField] [MinMax(-3f, 3f)] private Vector2 pitchRange = new Vector2(-3f, 3f);
        [SerializeField] [HideInInspector] private AudioSource source;
        
        
        public AudioClip AudioClip
        {
            get => audioClip == null ? null : audioClip;
            set
            {
                if (value == null) return;
                audioClip = value;
                if (AudioSource != null) AudioSource.clip = audioClip;
            } 
        }

        [CanBeNull]
        public AudioSource AudioSource
        {
            get => source;
        }

        protected override void CheckReferences()
        {
            base.CheckReferences();
            ReferenceValidator.CheckComponentForNull(ref source, gameObject, nameof(source));
        }

        public void RandomizeValues(Random random)
        {
            if (source == null) return;
            RandomizeVolume(random, true);
            RandomizePitch(random, true);
        }

        public void RandomizeVolume(Random random, bool skipNullCheck = false)
        {
            if (!skipNullCheck && source == null) return;
            source.volume = random.RangeFloat(volumeRange.x, volumeRange.y);
        }

        public void RandomizePitch(Random random, bool skipNullCheck = false)
        {
            if (!skipNullCheck && source == null) return;
            source.pitch = random.RangeFloat(pitchRange.x, pitchRange.y);
        }
    }
}