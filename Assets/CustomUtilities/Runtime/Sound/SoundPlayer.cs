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

        public float ExtraPlayTimeSeconds
        {
            get => extraPlayTime / 1000f;
        }

        [CanBeNull]
        public AudioSource AudioSource
        {
            get => source;
        }

        protected override void Awake()
        {
            base.Awake();
            AudioClip = audioClip;
            DefaultConfiguration();
        }

        protected override void CheckReferences()
        {
            ReferenceValidator.CheckComponentForNull(ref source, gameObject, nameof(source));
        }
        
        public SoundPlayer DefaultConfiguration()
        {
            source.playOnAwake = false;
            source.pitch = 1f;
            source.volume = 1f;
            extraPlayTime = 0f;
            source.loop = false;
            return this;
        }

        public SoundPlayer WithParent(Transform parent = null)
        {
            this.transform.SetParent(parent);
            return this;
        }

        public SoundPlayer SetSound(AudioClip clip)
        {
            AudioClip = clip;
            return this;
        }

        public void PlaySound(AudioClip clip)
        {
            if (clip == null) return;
            AudioClip = clip;
            soundPlayerCoroutine = StartCoroutine(InternalPlaySound());
        }

        private IEnumerator InternalPlaySound()
        {
            if (soundPlayerCoroutine != null) StopCoroutine(soundPlayerCoroutine);
            // Assume that source will always not be null since there is a requireComponent attribute on this class. Might be dumb!
            source!.Play();
            yield return new WaitForSeconds(audioClip.length + ExtraPlayTimeSeconds);
            ReturnToPool();
        }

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

        public void OnGetObject()
        {
            IPoolable<SoundPlayer>.DefaultOnGetObject(this);
        }

        public void OnReleaseObject()
        {
            IPoolable<SoundPlayer>.DefaultOnReleaseObject(this);
        }

        public void OnDestroyObject()
        {
            IPoolable<SoundPlayer>.DefaultOnDestroyObject(this);
        }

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