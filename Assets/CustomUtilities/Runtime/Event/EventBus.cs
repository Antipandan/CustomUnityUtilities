using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public static class EventBus<T>
{
    private static readonly Dictionary<Type, IEventBindings<T>> bindings = new Dictionary<Type, IEventBindings<T>>();

    public static void Register(IEventBindings<T> binding)
    {
        HandleClearing();
        if (bindings.TryGetValue(typeof(T), out IEventBindings<T> existingBinding))
        {
            existingBinding.OnEventNoArgs -= binding.OnEventNoArgsMethods;
            existingBinding.OnEvent -= binding.EventArgsMethods;
            
            existingBinding.OnEventNoArgs += binding.OnEventNoArgsMethods;
            existingBinding.OnEvent += binding.EventArgsMethods;
        }
        else bindings.Add(typeof(T), binding); 
    }

    public static void DeRegisterAll()
    {
        bindings.Remove(typeof(T));
    }

    public static void DeRegister(IEventBindings<T> binding)
    {
        if (!bindings.TryGetValue(typeof(T), out IEventBindings<T> existingBinding)) return;
        existingBinding.OnEventNoArgs -= binding.OnEventNoArgsMethods;
        existingBinding.OnEvent -= binding.EventArgsMethods;
    }

    public static void Raise(T arg)
    {
        if (!bindings.TryGetValue(typeof(T), out IEventBindings<T> existingBinding)) return;
        existingBinding.PublishOnEvent(arg);
        existingBinding.PublishOnEventNoArgs();
    }

    public static void Raise()
    {
        if (!bindings.TryGetValue(typeof(T), out IEventBindings<T> existingBinding)) return;
        existingBinding.PublishOnEventNoArgs();
    }
    
    private static void HandleClearing()
    {
        SceneManager.sceneLoaded -= ClearAllBindings;
        SceneManager.sceneLoaded += ClearAllBindings;
    }

    private static void ClearAllBindings(Scene scene, LoadSceneMode mode)
    {
        bindings.Clear();
    }
}