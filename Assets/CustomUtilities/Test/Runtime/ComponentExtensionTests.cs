using System.Collections;
using CustomUtility;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CustomUtility.Test.Runtime
{
    public sealed class ComponentExtensionTests
    {
        [UnityTest]
        public IEnumerator TestWithTag()
        {
            string newTag = "TestTag";
            var obj = new GameObject().AddComponent<testMonobehaviour>();
            
            var changed = obj.WithTag(newTag);
            
            Assert.AreEqual(newTag, changed.tag, "tags are the same");
            yield return null;
        }
    }
}