using System;
using UnityEngine;

// https://en.wikipedia.org/wiki/Curiously_recurring_template_pattern
/// <summary>
/// Abstract singleton class that ensures only one instance of T exists throughout the application lifetime.
/// </summary>
/// <typeparam name="T">The type to create as a singleton, which must also extend Singleton</typeparam>
/// <remarks>
/// Automatically creates and manages a single global instance via Instance property.
/// Prevents multiple instances from existing by destroying existing instances if Awake detects another singleton of the same type.
/// </remarks>
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    protected static T instance = null;

    /// <summary>
    /// Returns the singleton instance of T, creating it if necessary on first access.
    /// If no existing instance is found, creates a new GameObject with the component added.
    /// </summary>
    /// <returns>The unique static instance of <typeparamref name="T" /> or null initially</returns>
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

    /// <summary>
    /// Overridden initialization method that prevents duplicate instances from being created.
    /// If another instance already exists, destroys this GameObject's reference to ensure only one singleton remains.
    /// </summary>
    protected virtual void Awake()
    {
        if (instance != null && instance != this) Destroy(gameObject);
    }

    /// <summary>
    /// Creates a new GameObject and adds the component T, returning it as the singleton.
    /// Automatically names the singleton with its type name.
    /// </summary>
    /// <returns>The newly created singleton instance of <typeparamref name="T" /></returns>
    private static T CreateInstance()
    {
        T singleton = new GameObject().AddComponent<T>();
        singleton.name = singleton.ToString();
        return singleton;
    }

    /// <summary>
    /// Returns a formatted string representation of the singleton instance for debugging purposes.
    /// Format: "Singleton [TypeName] Auto Generated"
    /// </summary>
    /// <returns>A descriptive string showing the auto-generated singleton type</returns>
    public override string ToString()
    {
        return $"Singleton {typeof(T).Name} Auto Generated";
    }
}