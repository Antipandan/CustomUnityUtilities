using CustomUtility.Singleton;
using UnityEngine;
using UnityEngine.Pool;

namespace CustomUtility
{
    public class SoundPlayerManager : CustomSingleton<SoundPlayerManager>
    {
        [SerializeField] private int startingAmount = 5;
        [SerializeField] private RequireInterface<ISoundPlayer, MonoBehaviour> ISoundPlayerPrefab;
        private ObjectPool<ISoundPlayer> soundPlayerPool;

        protected override void Awake()
        {
            base.Awake();
            // soundPlayerPool = new ObjectPool<ISoundPlayer>(() =>)
        }
    }
}