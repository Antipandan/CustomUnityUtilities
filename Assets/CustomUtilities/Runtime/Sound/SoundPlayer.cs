using System.Collections;
using System.Runtime.CompilerServices;
using CustomUtility.CopyComponent;
using JetBrains.Annotations;
using UnityEngine;
using Random = System.Random;
namespace CustomUtility
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : CustomMonoBehaviour, ISoundPlayer, IPoolable<SoundPlayer>, ICustomCopy<SoundPlayer>
    {
        [SerializeField] private AudioClip audioClip;
        [SerializeField] [Range(0f, 999999f)] [Tooltip("Time in milliseconds")] private float extraPlayTime = 0f;
        [SerializeField] [MinMax(0f, 1f)] private Vector2 volumeRange = new Vector2(0f, 1f);
        [SerializeField] [MinMax(-3f, 3f)] private Vector2 pitchRange = new Vector2(-3f, 3f);
        [SerializeField] [HideInInspector] private AudioSource source;
        private Coroutine soundPlayerCoroutine = null;

        /// <summary>
        /// The audio clip currently playing in the AudioSource.
        /// Returns null if no clip is assigned or loaded.
        /// </summary>
        /// <returns>The current <see cref="AudioClip" /> or null</returns>
        public AudioClip AudioClip
        {
            get => audioClip == null ? null : audioClip;
            set
            {
                if (value == null) return;
                audioClip = value;
                if (source != null) source.clip = audioClip;
            } 
        }

        /// <summary>
        /// Extra play time in seconds. Used for extending the active time the object
        /// </summary>
        public float ExtraPlayTimeSeconds
        {
            get => extraPlayTime / 1000f;
        }

        /// <summary>
        /// The internal <see cref="UnityEngine.AudioSource" /> component instance.
        /// Guaranteed not to be null due to [RequireComponent](https://docs.unity3d.com/ScriptReference/RequireComponent.html).
        /// </summary>
        /// <returns>The attached <see cref="UnityEngine.AudioSource" /> component</returns>
        [CanBeNull]
        public AudioSource AudioSource
        {
            get => source;
        }

        protected override void Awake()
        {
            CheckReferences();
            AudioClip = audioClip;
            DefaultConfiguration();
        }

        protected override void CheckReferences()
        {
            ReferenceValidator.CheckComponentForNull(ref source, gameObject, nameof(source));
        }
        
        /// <summary>
        /// Applies default sound settings to the AudioSource.
        /// </summary>
        /// <returns>The modified <see cref="SoundPlayer"/> for fluent method chaining (builder pattern)</returns>
        public SoundPlayer DefaultConfiguration()
        {
            source.playOnAwake = false;
            source.pitch = 1f;
            source.volume = 1f;
            extraPlayTime = 0f;
            source.loop = false;
            return this;
        }

        /// <summary>
        /// Sets the audio clip on this <see cref="SoundPlayer" />.
        /// </summary>
        /// <param name="clip">The new audio clip to load</param>
        /// <returns>The modified <see cref="SoundPlayer"/> for fluent method chaining (builder pattern)</returns>
        public SoundPlayer SetSound(AudioClip clip)
        {
            AudioClip = clip;
            return this;
        }

        /// <summary>
        /// Starts the playback of a sound effect.
        /// Automatically handles coroutine management and pool return on completion.
        /// </summary>
        /// <param name="clip">The audio clip to play</param>
        public void PlaySound(AudioClip clip)
        {
            if (clip == null) return;
            AudioClip = clip;
            soundPlayerCoroutine = StartCoroutine(InternalPlaySound());
        }

        /// <summary>
        /// Coroutine wrapper that plays audio from source with additional duration.
        /// Automatically stops existing coroutines and returns to pool on completion.
        /// </summary>
        /// <returns>A coroutine that yields the total play time including extra duration</returns>
        private IEnumerator InternalPlaySound()
        {
            if (soundPlayerCoroutine != null) StopCoroutine(soundPlayerCoroutine);
            // Assume that source will always not be null since there is a requireComponent attribute on this class. Might be dumb!
            source!.Play();
            yield return new WaitForSeconds(audioClip.length + ExtraPlayTimeSeconds);
            ReturnToPool();
        }

        /// <summary>
        /// Stops the current sound playback and returns the player to the pool.
        /// </summary>
        public void StopPlaySound()
        {
            if (soundPlayerCoroutine == null) return;
            StopCoroutine(soundPlayerCoroutine);
            soundPlayerCoroutine = null;
            source.Stop();
            ReturnToPool();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ReturnToPool()
        {
            SoundManager.Instance.ReturnToPool(this);
        }

        /// <summary>
        /// Randomizes the volume and pitch based on configured ranges.
        /// </summary>
        /// <param name="random">An <see cref="System.Random" /> to use for randomization</param>
        public void RandomizeValues(Random random)
        {
            if (source == null) return;
            RandomizeVolume(random, true);
            RandomizePitch(random, true);
        }

        /// <summary>
        /// Randomizes the volume between configured range values.
        /// </summary>
        /// <param name="random">A <see cref="System.Random" /> to use for randomization</param>
        /// <param name="skipNullCheck">If true, skips null check on source component to avoid performance penalty</param>
        public void RandomizeVolume(Random random, bool skipNullCheck = false)
        {
            if (!skipNullCheck && source == null) return;
            source.volume = random.RangeFloat(volumeRange.x, volumeRange.y);
        }

        /// <summary>
        /// Randomizes the pitch between configured range values.
        /// </summary>
        /// <param name="random">An <see cref="System.Random" /> to use for randomization</param>
        /// <param name="skipNullCheck">If true, skips null check on source component to avoid performance penalty</param>
        public void RandomizePitch(Random random, bool skipNullCheck = false)
        {
            if (!skipNullCheck && source == null) return;
            source.pitch = random.RangeFloat(pitchRange.x, pitchRange.y);
        }

        /// <summary>
        /// Called when the <see cref="SoundPlayer" /> is taken from its pool.
        /// </summary>
        public void OnGetObject()
        {
            IPoolable<SoundPlayer>.DefaultOnGetObject(this);
        }

        /// <summary>
        /// Called when the <see cref="SoundPlayer" /> is returned to the pool by another instance or automatically.
        /// </summary>
        public void OnReleaseObject()
        {
            IPoolable<SoundPlayer>.DefaultOnReleaseObject(this);
        }

        /// <summary>
        /// Called when the <see cref="SoundPlayer" /> instance is destroyed from its pool.
        /// </summary>
        public void OnDestroyObject()
        {
            IPoolable<SoundPlayer>.DefaultOnDestroyObject(this);
        }

        /// <summary>
        /// Copies all SoundPlayer and AudioSource properties to a target instance.
        /// Includes both transform and component data for complete replication.
        /// </summary>
        /// <param name="target">The target <see cref="SoundPlayer" /> instance to copy data to</param>
        public void CopyComponent(SoundPlayer target)
        {
            CopyAudioSourceComponent(this.source, target.source);
            target.transform.CopyTransform(transform);
            CopySoundPlayerComponent(this, target);
            return;

            static void CopyAudioSourceComponent(AudioSource audioSource, AudioSource target)
            {
                audioSource.clip = target.clip;
                audioSource.outputAudioMixerGroup = target.outputAudioMixerGroup;
                audioSource.mute = target.mute;
                audioSource.bypassEffects = target.bypassEffects;
                audioSource.bypassListenerEffects = target.bypassListenerEffects;
                audioSource.bypassReverbZones = target.bypassReverbZones;
                audioSource.playOnAwake = target.playOnAwake;
                audioSource.loop = target.loop;
                audioSource.priority = target.priority;
                audioSource.volume = target.volume;
                audioSource.pitch = target.pitch;
                audioSource.panStereo = target.panStereo;
                audioSource.spatialBlend = target.spatialBlend;
                audioSource.reverbZoneMix = target.reverbZoneMix;
                audioSource.rolloffMode = target.rolloffMode;
                audioSource.dopplerLevel = target.dopplerLevel;
                audioSource.spread = target.spread;
                audioSource.minDistance = target.minDistance;
                audioSource.maxDistance = target.maxDistance;
                audioSource.gamepadSpeakerOutputType = target.gamepadSpeakerOutputType;
            }

            static void CopySoundPlayerComponent(SoundPlayer sourcePlayer, SoundPlayer targetPlayer)
            {
                sourcePlayer.source = targetPlayer.source;
                sourcePlayer.extraPlayTime = targetPlayer.extraPlayTime;
                sourcePlayer.volumeRange = targetPlayer.volumeRange;
                sourcePlayer.pitchRange = targetPlayer.pitchRange;
            }
        }

    }
}