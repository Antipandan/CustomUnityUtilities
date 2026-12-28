using System;
using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Abstract utility class that extends MonoBehaviour with virtual methods for common initialization patterns.
    /// </summary>
    /// <remarks>
    /// Designed to simplify implementation of lifecycle methods like Awake, OnEnable, and OnDisable.
    /// Subclass this to implement your own initialization and event management logic.
    /// </remarks>
    public abstract class CustomMonoBehaviour : MonoBehaviour
    {
        
        /// <summary>
        /// Custom initialization hook that calls CheckReferences().
        /// Override this method in subclasses for custom setup logic after Unity initializes the component.
        /// </summary>
        protected virtual void Awake() 
        {
            CheckReferences();
        }

        /// <summary>
        /// Called when the component is enabled or re-enabled by Unity.
        /// Calls SubscribeEvents() to set up event management during activation.
        /// Override this method in subclasses for custom initialization during enable phase.
        /// </summary>
        protected virtual void OnEnable()
        {
            SubscribeEvents();
        }

        /// <summary>
        /// Called when the component is disabled or will be destroyed by Unity.
        /// Calls UnsubscribeEvents() to clean up event management during disable phase.
        /// Override this method in subclasses for custom cleanup logic during disable phase.
        /// </summary>
        protected virtual void OnDisable()
        {
            UnsubscribeEvents();
        }

        /// <summary>
        /// Custom hook for validating object references during initialization.
        /// Override this method in subclasses to check component availability.
        /// </summary>
        protected virtual void CheckReferences() { }

        /// <summary>
        /// Subscribes events and sets up event management logic.
        /// Implemented by default before OnDisable to clean up subscriptions.
        /// Override this method in subclasses to subscribe to specific events.
        /// </summary>
        protected virtual void SubscribeEvents()
        {
            UnsubscribeEvents();
        }

        /// <summary>
        /// Unsubscribes from events and cleans up event management logic.
        /// Implemented by default before OnDisable to prevent memory leaks.
        /// Override this method in subclasses to unsubscribe from specific events.
        /// </summary>
        protected virtual void UnsubscribeEvents() { }
    }
}