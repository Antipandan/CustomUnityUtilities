using System;
using UnityEditor;
using CustomUtility;
using UnityEngine;

public class test : MonoBehaviour
{
    private void Awake()
    {
        Logging.LogNullReferenceError(severity: ErrorSeverity.FatalError);
    }
}