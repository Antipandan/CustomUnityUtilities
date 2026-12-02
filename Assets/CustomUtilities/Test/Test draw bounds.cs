using System;
using CustomUtility;
using CustomUtility.Singleton;
using UnityEngine;

public class Testdrawbounds : CustomSingleton<Testdrawbounds>
{
    [SerializeField] private SpriteRenderer rend;

    protected override void Awake()
    {
        base.Awake();
        rend = GetComponent<SpriteRenderer>();
    }
    private void OnDrawGizmos()
    {
        Bounds b = rend.bounds;
        b.DrawAABBOutlineGizmo2D(Vector3.one);
    }
}
