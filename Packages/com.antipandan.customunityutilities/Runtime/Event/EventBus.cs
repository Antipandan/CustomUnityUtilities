using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CustomUtility.Events
{
    public static class EventBus<T>
    {
        private static readonly HashSet<IEventBindings<T>> bindings = new HashSet<IEventBindings<T>>();

        /// <summary>
        /// Register an IEventBinding. Handles clearing automatically when a scene unloads
        /// </summary>
        public static void Register(IEventBindings<T> binding)
        {
            HandleClearing();
            bindings.Add(binding);
        }

        /// <summary>
        /// Clear all bindings manually
        /// </summary>
        public static void DeRegisterAll()
        {
            bindings.Clear();
        }

        /// <summary>
        /// Remove an IEventBinding
        /// </summary>
        public static void DeRegister(IEventBindings<T> binding)
        {
            bindings.Remove(binding);
        }

        /// <summary>
        /// Raise all subscribed methods on an IEventBinding
        /// </summary>
        /// <param name="arg">Parameter for callbacks requiring input</param>
        public static void Raise(T arg)
        {
            foreach (IEventBindings<T> binding in bindings)
            {
                binding.PublishOnEvent(arg);
                binding.PublishOnEventNoArgs();
            }
        }

        /// <summary>
        /// Raise all subscribed methods on an IEventBinding which don't take parameters
        /// </summary>
        public static void Raise()
        {
            foreach (IEventBindings<T> binding in bindings)
            {
                binding.PublishOnEventNoArgs();
            }
        }

        private static void HandleClearing()
        {
            SceneManager.sceneUnloaded -= ClearAllBindings;
            SceneManager.sceneUnloaded += ClearAllBindings;
        }

        private static void ClearAllBindings(Scene scene)
        {
            bindings.Clear();
        }
    }
}