using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class TransformCopy
    {
        public static void CopyTransform(this Transform source, Transform target)
        {
            source.CopyPosition(target);
            source.CopyRotation(target);
            source.CopyScale(target);
        }

        public static void CopyPosition(this Transform source, Transform target)
        {
            target.position = source.position;
        }

        public static void CopyRotation(this Transform source, Transform target)
        {
            target.rotation = source.rotation;
        }

        public static void CopyScale(this Transform source, Transform target)
        {
            target.localScale = source.localScale;
        }
    }
}