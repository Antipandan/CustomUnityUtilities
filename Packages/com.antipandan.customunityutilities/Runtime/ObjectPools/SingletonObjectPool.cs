using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace CustomUtility
{
    public abstract class SingletonObjectPool<T> : CustomSingleton<SingletonObjectPool<T>> where T : Component, IPoolable<Component>
    {
        [Tooltip("The maximum allowed size of an Object Pool. This limit can never be crossed")]
        [SerializeField] [Min(2)] protected int maxCount = 100;
        [Tooltip("How big should be object pool be on awake?")]
        [SerializeField] [Min(1)] protected int initialCapacity = 30;
        [Header("Optional")]
        [Tooltip("Extra callback for when an object is taken from the pool")]
        [SerializeField] protected UnityEvent<T> OnTakeFromPool = new UnityEvent<T>();
        [Tooltip("Extra callback for when an object is released back to the pool")]
        [SerializeField] protected UnityEvent<T> OnReturnedToPool = new UnityEvent<T>();
        [Tooltip("Extra callback for when an object is destroyed")]
        [SerializeField] protected UnityEvent<T> OnDestroyedPoolItem = new UnityEvent<T>();
        protected ObjectPool<T> poolableObjects = null;
        protected bool hasBeenAcessed = false;
        
        /// <summary>
        /// Gets the internal ObjectPool instance, creating it if null with initial capacity.
        /// </summary>
        /// <returns>The current <see cref="ObjectPool{T}" /> instance</returns>
        public ObjectPool<T> PoolableObjects
        {
            get
            {
                if (poolableObjects == null) Reallocate(initialCapacity);
                hasBeenAcessed = true;
                return poolableObjects;
            }
        }

        protected override void Awake()
        {
            base.Awake();
            Debug.Log($"initalize pool");
            if (!hasBeenAcessed) InitializePool();
        }

        protected virtual void OnValidate()
        {
            initialCapacity = Math.Clamp(initialCapacity, 1, maxCount - 1);
        }

        /// <summary>
        /// Initializes the ObjectPool with initial capacity and pre-warms it with spinning items.
        /// Called automatically in Awake().
        /// </summary>
        private void InitializePool()
        {
            Reallocate(initialCapacity);
            // WarmupPool(initialCapacity);
        }

        /// <summary>
        /// Pre-spins and releases objects to ensure pool availability from the start.
        /// </summary>
        /// <param name="capacity">Number of items to warm up the pool with</param>
        private void WarmupPool(int capacity)
        {
            T[] spunUpItems = GetFromPool(capacity);
            for (int i = 0; i < capacity; i++)
            {
                poolableObjects.Release(spunUpItems[i]);
            }
        }

        /// <summary>
        /// Callback when an object is retrieved from the pool.
        /// </summary>
        /// <param name="obj">The pooled item retrieved</param>
        protected virtual void OnGetObject(T obj)
        {
            obj.OnGetObject();
            OnTakeFromPool?.Invoke(obj);
        }

        /// <summary>
        /// Callback when a pooled item is returned to the pool.
        /// </summary>
        /// <param name="obj">The pooled item being released</param>
        protected virtual void OnReleaseObject(T obj)
        {
            obj.OnReleaseObject();
            OnReturnedToPool?.Invoke(obj);
        }

        /// <summary>
        /// Callback when a pooled item is destroyed.
        /// </summary>
        /// <param name="obj">The pooled item being destroyed</param>
        protected virtual void OnDestroyObject(T obj)
        {
            obj.OnDestroyObject();
            OnDestroyedPoolItem?.Invoke(obj);
        }
        
        /// <summary>
        /// Creates a new GameObject and adds the pooled type component.
        /// Sets parent to this GameObject's transform.
        /// </summary>
        /// <returns>The created pooled instance T</returns>
        protected virtual T CreatePooledItem()
        {
            GameObject obj = new GameObject();
            obj.transform.SetParent(this.gameObject.transform);
            T item = obj.AddComponent<T>();
            return item;
        }

        /// <summary>
        /// Reconfigures the ObjectPool with a new capacity.
        /// Takes onTake, onRelease, and onDestroy callbacks as parameters.
        /// </summary>
        /// <param name="newCapacity">The new pool capacity to allocate</param>
        public void Reallocate(int newCapacity)
        {
            poolableObjects = new ObjectPool<T>(CreatePooledItem, OnGetObject,
                OnReleaseObject, OnDestroyObject,
                true, newCapacity, maxCount);
        }
        
        /// <summary>
        /// Returns an item to the corresponding pool. If a pool of type T
        /// doesn't exist then a new singleton pool of said type will be created
        /// </summary>
        /// <param name="poolableObject">Object to return</param>
        public virtual void ReturnToPool(T poolableObject)
        {
            PoolableObjects.Release(poolableObject);
            poolableObject.gameObject.transform.SetParent(this.gameObject.transform);
        }
        
        /// <summary>
        /// Get an object from the pool
        /// </summary>
        public virtual T GetFromPool()
        {
            return PoolableObjects.Get();
        }

        /// <summary>
        /// Get several objects from the pool. If the user requests more objects
        /// than what is available, then new objects will be created 
        /// </summary>
        /// <param name="count">Number of objects to get from the pool</param>
        /// <returns>Objects requested from pool</returns>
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