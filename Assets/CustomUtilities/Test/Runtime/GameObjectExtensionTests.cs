using System;
using System.Collections;
using CustomUtility;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CustomUtility.Test.Runtime
{
    public sealed class GameObjectExtensionTests
    {
        [UnityTest]
        public IEnumerator TestWithStatic_Enabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithStatic(true);
            
            Assert.IsTrue(changed.gameObject.isStatic, "should be static");
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithStatic_Disabled()
        {
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithStatic(false);
            
            Assert.IsFalse(changed.gameObject.isStatic, "should not be static");
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithLayer_String_MonoBehaviour()
        {
            string layerName = "Water";
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithLayer(layerName);
            Assert.AreEqual(changed.gameObject.layer, LayerMask.NameToLayer(layerName));
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithLayer_String_GameObject()
        {
            string layerName = "Water";
            var obj = new GameObject();
            var changed = obj.WithLayer(layerName);
            Assert.AreEqual(changed.gameObject.layer, LayerMask.NameToLayer(layerName));
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithLayer_Int_MonoBehaviour()
        {
            int index = 4;
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            var changed = obj.WithLayerIndex(index);
            Debug.Log($"water index: {LayerMask.NameToLayer("Water")}");
            Assert.AreEqual(LayerMask.LayerToName(changed.gameObject.layer), "Water", "Should be on Water Layer");
            Object.Destroy(obj);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TestWithLayer_Int_GameObject()
        {
            int index = 4;
            var obj = new GameObject();
            var changed = obj.WithLayerIndex(index);
            Assert.AreEqual(LayerMask.LayerToName(changed.gameObject.layer), "Water", "Should be on Water Layer");
            Object.Destroy(obj);
            yield return null;
        }
    }
}