using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomUtility
{
    /// <summary>
    /// Generic interface requirement class that enforces type constraints at runtime.
    /// </summary>
    /// <typeparam name="TObject">Type of object being stored as a value</typeparam>
    /// <typeparam name="TInterface">The interface that must be implemented by TObject</typeparam>
    /// <remarks>
    /// Uses a single underlyingValue field with null handling. Throws <see cref="InvalidOperationException" /> if the constraint is violated at get time, or <see cref="ArgumentException" /> if passed an invalid type during set.
    /// Useful for ensuring objects are always interface-compliant in Unity components.
    /// </remarks>
    [Serializable]
    public class RequireInterface<TInterface, TObject> where TObject : Object where TInterface : class
    {
        // dont change name!!!
        [SerializeField, HideInInspector] private TObject underlyingValue;

        /// <summary>
        /// The underlying value as an interface, enforcing type constraints.
        /// Returns null if the underlying value is null. Throws exceptions on invalid assignments.
        /// </summary>
        /// <returns>The converted and validated <typeparamref name="TInterface" /> or null</returns>
        public TInterface Value
        {
            get => underlyingValue switch
            {
                null => null,
                TInterface @interface => @interface,
                _ => throw new InvalidOperationException(
                    $"{underlyingValue} needs to implement interface {nameof(TInterface)}.")
            };
            set => underlyingValue = value switch
            {
                null => null,
                TObject newValue => newValue,
                _ => throw new ArgumentException($"{value} needs to be of type {typeof(TObject)}.", string.Empty)
            };
        }

        /// <summary>
        /// The raw object value stored internally without conversion attempts.
        /// Used to access the underlying value directly without interface validation.
        /// </summary>
        /// <returns>The unconverted TObject reference</returns>
        public TObject UnderlyingValue
        {
            get => underlyingValue;
        }

        /// <summary>
        /// Initializes a new instance of RequireInterface with null default value.
        /// </summary>
        public RequireInterface() { }

        /// <summary>
        /// Initializes a new instance with the specified object target.
        /// Stores the TObject directly without type checking.
        /// </summary>
        /// <param name="target">The object to initialize the pool with</param>
        public RequireInterface(TObject target) => underlyingValue = target;

        /// <summary>
        /// Initializes a new instance with the specified interface.
        /// Converts the interface value to its underlying Object type.
        /// </summary>
        /// <param name="interface">The interface instance as input</param>
        public RequireInterface(TInterface @interface) => underlyingValue = @interface as TObject;
        
    }

    /// <summary>
    /// Simplified generic interface requirement class for Object types only.
    /// </summary>
    /// <typeparam name="TInterface">The interface that must be implemented by the value</typeparam>
    /// <remarks>
    /// Inherits from RequireInterface&lt;TInterface, Object&gt;. Provides a simpler API for basic object references with interface validation.
    /// </remarks>
    [Serializable]
    public class RequireInterface<TInterface> : RequireInterface<TInterface, Object> where TInterface : class
    {
        
    }
}