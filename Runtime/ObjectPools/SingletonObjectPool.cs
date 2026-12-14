using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace CustomUtility
{
    public abstract class SingletonObjectPool<T> : CustomSingleton<SingletonObjectPool<T>> where T : Component, IPoolable<Component>
    {
        [SerializeField] [Min(2)] protected int maxCount = 100;
        [SerializeField] [Min(1)] protected int initialCapacity = 30;
        [Header("Optional")]
        [SerializeField] protected UnityEvent<T> OnTakeFromPool = new UnityEvent<T>();
        [SerializeField] protected UnityEvent<T> OnReturnedToPool = new UnityEvent<T>();
        [SerializeField] protected UnityEvent<T> OnDestroyedPoolItem = new UnityEvent<T>();
        protected ObjectPool<T> poolableObjects = null;
        
        public ObjectPool<T> PoolableObjects
        {
            get
            {
                if (poolableObjects == null) Reallocate(initialCapacity);
                return poolableObjects;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            InitializePool();
        }

        protected virtual void OnValidate()
        {
            initialCapacity = Math.Clamp(initialCapacity, 1, maxCount - 1);
        }

        private void InitializePool()
        {
            Reallocate(initialCapacity);
            WarmupPool(initialCapacity);
        }

        private void WarmupPool(int capacity)
        {
            T[] spunupItems = GetFromPool(capacity);
            for (int i = 0; i < capacity; i++)
            {
                poolableObjects.Release(spunupItems[i]);
            }
        }

        protected virtual void OnGetObject(T obj)
        {
            obj.OnGetObject();
            OnTakeFromPool?.Invoke(obj);
        }

        protected virtual void OnReleaseObject(T obj)
        {
            obj.OnReleaseObject();
            OnReturnedToPool?.Invoke(obj);
        }

        protected virtual void OnDestroyObject(T obj)
        {
            obj.OnDestroyObject();
            OnDestroyedPoolItem?.Invoke(obj);
        }
        
        protected virtual T CreatePooledItem()
        {
            GameObject obj = new GameObject();
            obj.transform.SetParent(this.gameObject.transform);
            T item = obj.AddComponent<T>();
            return item;
        }

        public void Reallocate(int newCapacity)
        {
            poolableObjects = new ObjectPool<T>(CreatePooledItem, OnGetObject,
                OnReleaseObject, OnDestroyObject,
                true, newCapacity, maxCount);
        }
        
        public virtual void ReturnToPool(T poolableObject)
        {
            PoolableObjects.Release(poolableObject);
            poolableObject.gameObject.transform.SetParent(this.gameObject.transform);
        }

        public virtual T GetFromPool()
        {
            return PoolableObjects.Get();
        }

        public virtual T[] GetFromPool(int count)
        {
            T[] items = new T[count];
            for (int i = 0; i < count; i++)
            {
                items[i] = PoolableObjects.Get();
            }
            return items;
        }
    }
}