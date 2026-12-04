using UnityEngine;

namespace CustomUtilities
{
    public class Testing : MonoBehaviour, ITest
    {
        public void Test()
        {
            Debug.Log($"testing");
        }
    }
}