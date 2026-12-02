using System;
using CustomUtility;
using UnityEngine;

public class testDraw3D : MonoBehaviour
{
    [SerializeField] private BoxCollider col;
    private void OnDrawGizmos()
    {
        col.bounds.DrawAABBOutlineGizmo3D(new Vector3(1,1,1));
    }

    private void OnEnable()
    {
        Debug.Log($"enable");
        UnityEngine.Debug.Log(Testdrawbounds.Instance.name);
    }
}
