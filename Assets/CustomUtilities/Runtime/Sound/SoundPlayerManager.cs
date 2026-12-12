using System;
using System.Collections.Generic;
using CustomUtility.Singleton;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;

namespace CustomUtility
{
    public sealed class SoundPlayerManager : CustomSingleton<SoundPlayerManager>
    {
        [SerializeField] [Min(2)] private int maxCount = 1000;
        [SerializeField] [Min(1)] private int initialCapacity = 30;
        private ObjectPool<SoundPlayer> soundPlayerPool;
        
        public ObjectPool<SoundPlayer> SoundPlayerPool
        {
            get
            {
                if (soundPlayerPool == null) Reallocate(initialCapacity);
                return soundPlayerPool;
            }
        }

        public void ReturnToPool(SoundPlayer player)
        {
            SoundPlayerPool.Release(player);
        }

        [CanBeNull]
        public SoundPlayer GetFromPool()
        {
            SoundPlayer player = SoundPlayerPool.Get();
            player.transform.SetParent(gameObject.transform);
            return player;
        }

        public IEnumerable<SoundPlayer> GetMultipleFromPool(uint desiredAmount)
        {
            for (int i = 0; i < Math.Min(desiredAmount, soundPlayerPool.CountAll); i++)
            {
                yield return soundPlayerPool.Get();
            }
        }

        protected override void Awake()
        {
            base.Awake();
            Reallocate(initialCapacity);
        }

        public void Reallocate(int newCapacity)
        {
            soundPlayerPool = new ObjectPool<SoundPlayer>(ISoundPlayer.CreateEmptySoundPlayer,
                IPoolable<SoundPlayer>.OnGetObject, IPoolable<SoundPlayer>.OnReleaseObject,
                IPoolable<SoundPlayer>.OnDestroyObject, true, newCapacity, maxCount);
        }
        
    }
}