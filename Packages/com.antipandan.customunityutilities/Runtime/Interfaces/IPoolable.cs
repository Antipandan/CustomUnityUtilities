using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Microsoft.CodeAnalysis;
namespace CustomUtility
{
    public interface IPoolable<out T> where T : Component
    {
        public void OnGetObject();

        public void OnReleaseObject();

        public void OnDestroyObject();
        
        public void ZeroValues()
        {
            Logging.LogRegularStringMessage($"Method: {nameof(ZeroValues)} should be overriden");
        }

        public static void DefaultOnGetObject(T obj)
        {
            obj.gameObject.SetActive(true);
        }

        public static void DefaultOnReleaseObject(T obj)
        {
            obj.gameObject.SetActive(false);
        }

        public static void DefaultOnDestroyObject(T obj)
        {
            Object.Destroy(obj.gameObject);
        }
    }
}