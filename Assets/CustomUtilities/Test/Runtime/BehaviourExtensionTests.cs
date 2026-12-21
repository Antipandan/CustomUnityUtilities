using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using CustomUtility;
using NUnit.Framework;

namespace CustomUtility.Test.Runtime
{
    public sealed class BehaviourExtensionTests
    {
        [UnityTest]
        public IEnumerator TestWithEnabled_Disabled()
        {
            var obj = new GameObject("test").AddComponent<testMonobehaviour>();

            var changed = obj.WithEnabled(false);
            
            Assert.False(changed.isActiveAndEnabled, "MonoBehaviour should be activated");
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithEnabled_Enabled()
        {
            var obj = new GameObject("test").AddComponent<testMonobehaviour>();

            var changed = obj.WithEnabled(true);
            
            Assert.IsTrue(changed.isActiveAndEnabled, "MonoBehaviour should be activated");
            Object.Destroy(obj);
            yield return null;
        }
        
    }
}