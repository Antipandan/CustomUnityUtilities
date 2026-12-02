using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EventBus<T>
{
    private static readonly HashSet<IEventBindings<T>> bindings = new HashSet<IEventBindings<T>>();

    public static void Register(IEventBindings<T> binding)
    {
        HandleClearing();
        bindings.Add(binding);
    }

    public static void DeRegisterAll()
    {
        bindings.Clear();
    }

    public static void DeRegister(IEventBindings<T> binding)
    {
        bindings.Remove(binding);
    }

    public static void Raise(T arg)
    {
        foreach (IEventBindings<T> binding in bindings)
        {
            binding.PublishOnEvent(arg);
            binding.PublishOnEventNoArgs();
        }
    }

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