using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomUtility
{
    public interface IPoolable<out T> where T : MonoBehaviour
    {
        public static void OnGetObject(T obj)
        {
            obj.gameObject.SetActive(true);
        }

        public static void OnReleaseObject(T obj)
        {
            obj.gameObject.SetActive(false);
        }

        public static void OnDestroyObject(T obj)
        {
            Object.Destroy(obj.gameObject);
        }
    }
}