using System.Collections;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.TestTools;

namespace CustomUtility.Test.Runtime
{
    public sealed class MonoBehaviourExtensionsTests
    {
        [UnityTest]
        public IEnumerator TestWithUseGUILayout_disabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithRunInEditMode(false);
            
            Assert.IsFalse(changed.runInEditMode);
            Object.Destroy(obj);
            yield return null;
        }
        
        [UnityTest]
        public IEnumerator TestWithRunInEditMode_Enabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithRunInEditMode(true);
            
            Assert.IsTrue(changed.runInEditMode);
            Object.Destroy(obj);
            yield return null;
        }
        
        [UnityTest]
        public IEnumerator TestWithUseGUILayout_Disabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithUseGUILayout(false);
            
            Assert.IsFalse(changed.useGUILayout);
            Object.Destroy(obj);
            yield return null;
        }
        
        [UnityTest]
        public IEnumerator TestWithUseGUILayout_Enabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithUseGUILayout(true);
            
            Assert.IsTrue(changed.useGUILayout);
            Object.Destroy(obj);
            yield return null;
        }
    }
}