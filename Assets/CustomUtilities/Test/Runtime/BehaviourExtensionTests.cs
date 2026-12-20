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
        public IEnumerator TestWithIsActiveAndEnabled_Disabled()
        {
            var obj = new GameObject("test").AddComponent<testMonobehaviour>();

            var changed = obj.WithIsActiveAndEnabled(false);
            
            Assert.False(changed.isActiveAndEnabled, "monobehaviour should be activated");
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithIsActiveAndEnabled_Enabled()
        {
            var obj = new GameObject("test").AddComponent<testMonobehaviour>();

            var changed = obj.WithIsActiveAndEnabled();
            
            Assert.IsTrue(changed.isActiveAndEnabled, "monobehaviour should be activated");
            Object.Destroy(obj);
            yield return null;
        }
        
    }
}