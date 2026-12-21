using System;
using UnityEngine;
using UnityEngine.Audio;

namespace CustomUtility
{
    public static class AudioSourceExtensions
    {
        /// <summary>
        /// Bypasses audio effects from an AudioSource instance using boolean values via <see cref="AudioSource.bypassEffects" />.
        /// Allows you to disable audio processing effects programmatically, which is useful for bypassing reverb or other effects temporarily.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="bypassEffects">If true, all audio effects are bypassed; if false, they remain active.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithBypassEffects(this AudioSource source, bool bypassEffects)
        {
            source.bypassEffects = bypassEffects;
            return source;
        }

        /// <summary>
        /// Bypasses listener audio effects from an AudioSource instance using boolean values via <see cref="AudioSource.bypassListenerEffects" />.
        /// Allows you to disable listener-specific audio processing programmatically, which is useful for excluding spatial sound effects.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="bypassListenerEffects">If true, listener-specific effects are bypassed; if false, they remain active.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithBypassListenerEffects(this AudioSource source, bool bypassListenerEffects)
        {
            source.bypassListenerEffects = bypassListenerEffects;
            return source;
        }

        /// <summary>
        /// Sets the reverb zone mix of an AudioSource instance using float values via <see cref="AudioSource.reverbZoneMix" />.
        /// Allows you to control audio mixing with spatial effects programmatically, which is useful for dynamic room sound.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="reverbZoneMix">The new reverb zone mix value (0.0 = no reverb, 1.0 = maximum reverb)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithBypassReverbZoneMix(this AudioSource source, float reverbZoneMix)
        {
            source.reverbZoneMix = reverbZoneMix;
            return source;
        }

        /// <summary>
        /// Sets the audio clip for an AudioSource instance using AudioClip reference via <see cref="AudioSource.clip" />.
        /// Allows you to assign sound clips programmatically, which is useful for runtime audio switching.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="clip">The new audio clip to play or null to stop playback</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithClip(this AudioSource source, AudioClip clip)
        {
            source.clip = clip;
            return source;
        }
        
        /// <summary>
        /// Sets the Doppler level of an AudioSource instance using float values via <see cref="AudioSource.dopplerLevel" />.
        /// Allows you to control audio frequency shift based on movement programmatically, which is useful for vehicle engine sounds.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="dopplerLevel">The new Doppler level value (0.0 = none, 5.0 = maximum shift)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithDopplerLevel(this AudioSource source, float dopplerLevel)
        {
            source.dopplerLevel = Mathf.Clamp(dopplerLevel, 0f, 5f);
            return source;
        }

        /// <summary>
        /// Sets the gamepad speaker output type for an AudioSource instance using GamepadSpeakerOutputType enum via <see cref="AudioSource.gamepadSpeakerOutputType" />.
        /// Allows you to configure sound output for gamepads programmatically, which is useful for controller-specific audio routing.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="gamepadSpeakerOutput">The new speaker output mode (left, right, center, all)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithGamepadSpeakerOutput(this AudioSource source, GamepadSpeakerOutputType gamepadSpeakerOutput)
        {
            source.gamepadSpeakerOutputType = gamepadSpeakerOutput;
            return source;
        }

        /// <summary>
        /// Ignores listener pause behavior for an AudioSource instance using boolean values via <see cref="AudioSource.ignoreListenerPause" />.
        /// Allows you to control whether audio pauses with the player listener programmatically, which is useful for background music.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="ignoreListenerPause">If true, audio ignores listener pause; if false, it pauses normally.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithIgnoreListenerPause(this AudioSource source, bool ignoreListenerPause)
        {
            source.ignoreListenerPause = ignoreListenerPause;
            return source;
        }

        /// <summary>
        /// Sets the listener volume ignore for an AudioSource instance using boolean values via <see cref="AudioSource.ignoreListenerVolume" />.
        /// Allows you to control whether volume applies relative to the listener programmatically, which is useful for spatial audio configuration.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="ignoreListenerVolume">If true, volume is independent of listener; if false, it's affected.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithListenerVolume(this AudioSource source, bool ignoreListenerVolume)
        {
            source.ignoreListenerVolume =  ignoreListenerVolume;
            return source;
        }

        /// <summary>
        /// Sets the looping behavior of an AudioSource instance using boolean values via <see cref="AudioSource.loop" />.
        /// Allows you to control audio looping programmatically, which is useful for music playback.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="loop">If true, the audio loop mode is set; if false, it stops.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithLoop(this AudioSource source, bool loop)
        {
            source.loop = loop;
            return source;
        }

        /// <summary>
        /// Sets the 3D distance attenuation end point using float values via <see cref="AudioSource.maxDistance" />.
        /// Allows you to configure spatial audio programmatically, which is useful for dynamic environment audio.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="maxDistance">The maximum distance before the sound becomes inaudible (in meters)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithMaxDistance(this AudioSource source, float maxDistance)
        {
            source.maxDistance = maxDistance;
            return source;
        }

        /// <summary>
        /// Sets the 3D distance attenuation behavior using float values via <see cref="AudioSource.minDistance" />.
        /// Allows you to configure spatial audio programmatically, which is useful for dynamic environment audio.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="minDistance">The minimum distance at which attenuation begins (in meters)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithMinDistance(this AudioSource source, float minDistance)
        {
            source.minDistance = minDistance;
            return source;
        }

        /// <summary>
        /// Mutes an AudioSource instance using boolean values via <see cref="AudioSource.mute" />.
        /// Allows you to silence audio programmatically, which is useful for runtime muting operations.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="mute">If true, the source is muted; if false, it continues playing.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithMute(this AudioSource source, bool mute)
        {
            source.mute = mute;
            return source;
        }
        
        /// <summary>
        /// Sets the output audio mixer group for an AudioSource instance using AudioMixerGroup reference via <see cref="AudioSource.outputAudioMixerGroup" />.
        /// Allows you to route audio to a specific mixer group programmatically, which is useful for audio mixing control.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="group">The new AudioMixerGroup to output to or null to use default mixing</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithOutputAudioMixerGroup(this AudioSource source, AudioMixerGroup group)
        {
            source.outputAudioMixerGroup = group;
            return source;
        }

        /// <summary>
        /// Sets the stereo pan of an AudioSource instance using float values via <see cref="AudioSource.panStereo" />.
        /// Allows you to control audio stereo panning programmatically, which is useful for 2D positional sound effects.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="stereoPan">The new pan value (0.0 = left, 1.0 = right)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithPanStereo(this AudioSource source, float stereoPan)
        {
            source.panStereo = Mathf.Clamp(stereoPan, 0f, 1f);
            return source;
        }

        /// <summary>
        /// Sets the playback state of an AudioSource instance using boolean values via <see cref="AudioSource.playOnAwake" />.
        /// Allows you to control autoplay behavior programmatically, which is useful for runtime initialization.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="playOnAwake">If true, the audio source plays when the object becomes active.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithPlayOnAwake(this AudioSource source, bool playOnAwake)
        {
            source.playOnAwake = playOnAwake;
            return source;
        }

        /// <summary>
        /// Sets the pitch of an AudioSource instance using float values via <see cref="AudioSource.pitch" />.
        /// Allows you to configure audio pitch programmatically, which is useful for runtime playback adjustments.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="pitch">The new pitch value in relation to 1.0</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithPitch(this AudioSource source, float pitch)
        {
            source.pitch = Mathf.Clamp(pitch, -3f, 3f);
            return source;
        }
        
        /// <summary>
        /// Sets the playback priority of an AudioSource instance using int values via <see cref="AudioSource.priority" />.
        /// Allows you to configure audio mixing priority programmatically, which is useful for audio routing control.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="priority">The new playback priority value (0-256)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithPriority(this AudioSource source, int priority)
        {
            source.priority = Math.Clamp(priority, 0, 256);
            return source;
        }

        /// <summary>
        /// Sets the spatial blend of an AudioSource instance using float values via <see cref="AudioSource.spatialBlend" />.
        /// Allows you to control spatial audio mixing programmatically, which is useful for 3D sound environment configuration.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="spatialBlend">The new blend value (0.0 = monaural, 1.0 = binaural)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithSpatialBlend(this AudioSource source, float spatialBlend)
        {
            source.spatialBlend = Mathf.Clamp(spatialBlend, 0f, 1f);
            return source;
        }

        /// <summary>
        /// Enables the spatial audio processing of an AudioSource instance using boolean values via <see cref="AudioSource.spatialize" />.
        /// Allows you to activate 3D spatial effects programmatically, which is useful for immersive sound design.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="spatialize">If true, spatial processing is enabled; if false, it's disabled.</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithSpatialize(this AudioSource source, bool spatialize)
        {
            source.spatialize = spatialize;
            return source;
        }

        /// <summary>
        /// Sets the audio spread of an AudioSource instance using float values via <see cref="AudioSource.spread" />.
        /// Allows you to control audio spreading programmatically, which is useful for directional sound effects.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="spread">The new spread value (0.0 = no spread, 1.0 = maximum spread)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithSpread(this AudioSource source, float spread)
        {
            source.spread = spread;
            return source;
        }

        /// <summary>
        /// Sets the playback time of an AudioSource instance using float values via <see cref="AudioSource.time" />.
        /// Allows you to pause and seek audio programmatically, which is useful for custom audio control systems.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="time">The new time position in seconds or null to stop playback</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithTime(this AudioSource source, float time)
        {
            source.time = Mathf.Clamp(time, 0f, source.time);
            return source;
        }

        /// <summary>
        /// Sets the time samples for an AudioSource instance using int values via <see cref="AudioSource.timeSamples" />.
        /// Allows you to configure audio playback buffering programmatically, which is useful for smooth seeking.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="timeSamples">The number of time samples for interpolation (positive integer)</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithTimeSamples(this AudioSource source, int timeSamples)
        {
            source.timeSamples = timeSamples;
            return source;
        }
        
        /// <summary>
        /// Sets the volume of an AudioSource instance using float values via <see cref="AudioSource.volume" />.
        /// Allows you to configure audio volume programmatically, which is useful for runtime sound adjustments.
        /// </summary>
        /// <param name="source">The AudioSource instance to modify</param>
        /// <param name="volume">The new volume value between 0 and 1</param>
        /// <returns>The modified AudioSource for fluent method chaining (builder pattern)</returns>
        public static AudioSource WithVolume(this AudioSource source, float volume)
        {
            source.volume = Mathf.Clamp(volume, 0f, 1f);
            return source;
        }
    }
}