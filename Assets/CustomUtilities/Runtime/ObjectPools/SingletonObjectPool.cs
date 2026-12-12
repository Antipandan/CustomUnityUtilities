using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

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

        private void InitializePool()
        {
            T[] items = FindObjectsByType<T>(sortMode: FindObjectsSortMode.None);
            Reallocate(Math.Max(items.Length, initialCapacity));
            if (items.Length == 0) MakeNewItems(initialCapacity);
            else if (items.Length > maxCount)
            {
                AssignExistingItems(maxCount, items);
                DeleteExtraItems(items.Length - maxCount, items);
            }
            else if (items.Length > 0 && items.Length <= initialCapacity)
            {
                int missingItems = initialCapacity - items.Length;
                AssignExistingItems(items.Length, items);
                MakeNewItems(missingItems);
            }
            return;
            
            void MakeNewItems(int nrNewItems)
            {
                for (int _ = 0; _ < nrNewItems; _++)
                {
                    HandleMakingNewItems();         
                }
            }

            void AssignExistingItems(int nrItems, T[] existingItems)
            {
                Debug.Log($"assign existing items");
                for (int i = 0; i < nrItems; i++)
                {
                    T currentItem = existingItems[i];
                    currentItem.transform.SetParent(this.gameObject.transform);
                    currentItem.OnReleaseObject();
                }
            }

            void DeleteExtraItems(int itemsToDelete, T[] extraItems)
            {
                for (int i = 0; i < itemsToDelete; i++)
                {
                    Destroy(extraItems[extraItems.Length - 1 - i].gameObject);
                }
            }
        }

        private void HandleMakingNewItems()
        {
            GameObject obj = new GameObject($"GameObjectPool_{typeof(T).Name}");
            obj.transform.SetParent(this.gameObject.transform);
            T item = obj.AddComponent<T>();
            item.ZeroValues();
            item.OnReleaseObject();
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
        }

        public virtual T GetFromPool()
        {
            return PoolableObjects.Get();
        }

        public virtual T[] GetFromPool(int count)
        {
            int length = Math.Min(count, PoolableObjects.CountAll);
            T[] items = new T[length];
            for (int i = 0; i < length; i++)
            {
                items[i] = PoolableObjects.Get();
            }
            return items;
        }
    }
}