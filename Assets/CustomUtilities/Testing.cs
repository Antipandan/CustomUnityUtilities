using UnityEngine;

public class Testing : MonoBehaviour, ITest
{
    public void Test()
    {
        Debug.Log($"testing");
    }
}