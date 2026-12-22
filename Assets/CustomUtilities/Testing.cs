using CustomUtility;
using UnityEngine;

public class Testing : MonoBehaviour, ITest
{
    [SerializeField] private nonInterface objectToTest;
    public void Test()
    {
        Debug.Log($"testing");
    }
}