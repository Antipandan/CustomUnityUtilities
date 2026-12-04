using System;
using CustomUtilities;
using UnityEngine;

namespace CustomUtility
{
    public class Example : MonoBehaviour
    {
        [SerializeField] RequireInterface<ITest, MonoBehaviour> testRequireInterface;

        private void OnEnable()
        {
            testRequireInterface.Value.Test();
        }
    }
}