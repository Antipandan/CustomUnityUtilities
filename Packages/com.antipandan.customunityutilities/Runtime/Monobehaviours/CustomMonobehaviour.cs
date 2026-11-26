using System;
using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Custom implementation of Monobehaviour that contains virtual methods that I often find myself using
    /// </summary>
    public abstract class CustomMonobehaviour : MonoBehaviour
    {
        protected virtual void Awake()
        {
            CheckReferences();
        }

        protected virtual void OnEnable()
        {
            SubscribeEvents();
        }

        protected virtual void Start()
        {
            
        }

        protected virtual void OnDisable()
        {
            UnsubscribeEvents();
        }

        protected virtual void CheckReferences()
        {
            
        }

        protected virtual void SubscribeEvents()
        {
            UnsubscribeEvents();
        }

        protected virtual void UnsubscribeEvents()
        {
            
        }
    }
}