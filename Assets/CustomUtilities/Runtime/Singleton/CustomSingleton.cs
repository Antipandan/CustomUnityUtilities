using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility.Singleton
{
    public abstract class CustomSingleton<T> : CustomMonoBehaviour where T : CustomSingleton<T>
    {
        protected static T instance = null;
        
        public static T Instance
        {
            get
            {
                // ReSharper disable once InvertIf
                if (instance == null)
                {
                    instance = FindAnyObjectByType<T>(findObjectsInactive: FindObjectsInactive.Include);
                    if (instance == null) instance = CreateInstance();
                }

                return instance;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            if (instance != null && instance != this) Destroy(gameObject);
        }

        private static T CreateInstance()
        {
            T singleton = new GameObject().AddComponent<T>();
            singleton.name = singleton.ToString();
            return singleton;
        }

        public override string ToString()
        {
            return $"Singleton {typeof(T).Name} Auto Generated";
        }
    }
}