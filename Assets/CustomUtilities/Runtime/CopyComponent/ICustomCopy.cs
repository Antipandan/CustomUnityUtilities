using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    /// <summary>
    /// Abstract interface that defines a standardized way to copy component properties between Unity components.
    /// 
    /// <br/><br/>How it works:<br/>
    /// - This is the base contract for copying functionality across Unity components
    /// - Implementing classes provide methods that can be called with specific source/target parameters
    /// - Works with any Component subclass ( MonoBehaviour, ScriptableObject, etc.)
    /// </summary>
    public interface ICustomCopy<in TComponent> where TComponent : Component
    {
        /// <summary>
        /// Copies all property values from a source component to a target component.
        /// </summary>
        /// <param name="target">The target Component to copy values into</param>
        public void CopyComponent(TComponent target);
    }
}