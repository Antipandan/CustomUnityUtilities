using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CustomUtility.Test.Runtime
{
    public sealed class ObjectExtensionsTests
    {
        [UnityTest]
        public IEnumerator TestWithName_MonoBehaviour()
        {
            string newName = "NewName";
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithName(newName);
            
            Assert.AreEqual(newName, changed.name);
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithName_GameObject()
        {
            string newName = "NewName";
            var obj = new GameObject();
            var changed = obj.WithName(newName);
            
            Assert.AreEqual(newName, changed.name);
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithHideFlag_MonoBehaviour()
        {
            HideFlags flag = HideFlags.DontSave;
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithHideFlags(flag);
            
            Assert.AreEqual(flag, changed.hideFlags, $"Change flag should be set to {flag}");
            Object.Destroy(obj);
            yield return null;
        }
        
        [UnityTest]
        public IEnumerator TestWithHideFlag_GameObject()
        {
            HideFlags flag = HideFlags.DontSave;
            var obj = new GameObject();
            var changed = obj.WithHideFlags(flag);
            
            Assert.AreEqual(flag, changed.hideFlags, $"Change flag should be set to {flag}");
            Object.Destroy(obj);
            yield return null;
        }
    }
}