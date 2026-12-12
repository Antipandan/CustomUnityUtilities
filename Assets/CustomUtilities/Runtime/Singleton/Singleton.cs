using System;
using UnityEngine;

// https://en.wikipedia.org/wiki/Curiously_recurring_template_pattern
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    protected static T instance = null;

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

    protected virtual void Awake()
    {
        if (instance != null && instance != this) Destroy(gameObject);
    }

    private static T CreateInstance()
    {
        T singleton = new GameObject().AddComponent<T>();
        singleton.name = singleton.ToString();
        return singleton;
    }

    public override string ToString()
    {
        return $"Singleton {typeof(T).Name} Auto Generated";
    }
}