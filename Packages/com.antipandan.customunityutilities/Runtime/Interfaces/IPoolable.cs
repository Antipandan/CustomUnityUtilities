using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Microsoft.CodeAnalysis;
namespace CustomUtility
{
    /// <summary>
    /// Interface that defines the lifecycle methods for objects managed by a pooling system.<br/><br/>
    /// 
    /// How it works:
    /// <br/>- This is used with object pooling to efficiently manage temporary GameObjects/Components in games
    /// <br/>- Pooling systems allow reusing GameObjects instead of constantly creating and destroying them (which saves CPU/GPU)
    /// <br/>- The interface enforces three critical methods that the pool manager will call at different times:
    ///   <br/>- OnGetObject(): Called when a new object is created from the pool or spawned fresh
    ///   <br/>- OnReleaseObject(): Called when an object is reused after being in active state
    ///   <br/>- OnDestroyObject(): Called when the pooled GameObject is destroyed
    ///     
    /// </summary>
    
    public interface IPoolable<out T> where T : Component
    {
        /// <summary>
        /// Called when a new object is created or retrieved from the pool.
        /// This method should initialize the object's state before it's used in gameplay.
        /// 
        /// Pool manager usage scenario:
        /// - Object is created from null to an instantiated GameObject
        /// - Object is "picked up" from the pool and re-initialized
        /// </summary>
        public void OnGetObject();

        /// <summary>
        /// Called when an object transitions from active state back into pooling.
        /// This method prepares the object for potential future reuse.
        /// </summary>
        public void OnReleaseObject();

        /// <summary>
        /// Called when an object in the pool is destroyed and should no longer be reused.
        /// This method handles cleanup that cannot be undone (e.g., resource deallocation).
        /// </summary>
        public void OnDestroyObject();

        /// <summary>
        /// Resets all properties to initial/default values.
        /// This should be implemented by derived classes to restore clean state after reuse.
        /// </summary>
        public void ZeroValues()
        {
            Logging.LogRegularStringMessage($"Method: {nameof(ZeroValues)} should be overriden");
        }

        /// <summary>
        /// Default implementation that activates the GameObject for immediate use.
        /// Override this in derived classes if you need custom initialization behavior.
        /// </summary>
        /// <param name="obj">The T instance to activate</param>
        public static void DefaultOnGetObject(T obj)
        {
            obj.gameObject.SetActive(true);
        }

        /// <summary>
        /// Default implementation that deactivates the GameObject when returned to pool.
        /// Override this in derived classes if you need custom cleanup behavior.
        /// </summary>
        /// <param name="obj">The T instance to deactivate</param>
        public static void DefaultOnReleaseObject(T obj)
        {
            obj.gameObject.SetActive(false);
        }

        /// <summary>
        /// Default implementation that destroys the GameObject if it was created from null.
        /// Override this in derived classes if you need custom destruction behavior.
        /// </summary>
        /// <param name="obj">The T instance to destroy</param>
        public static void DefaultOnDestroyObject(T obj)
        {
            Object.Destroy(obj.gameObject);
        }
    }
}