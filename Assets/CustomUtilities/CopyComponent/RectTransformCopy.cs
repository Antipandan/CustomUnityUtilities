using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class RectTransformCopy
    {
        public static void CopyRectTransform(this RectTransform source, RectTransform target)
        {
            source.CopyAnchor(target);
            source.CopySize(target);
        }

        public static void CopyAnchor(this RectTransform source, RectTransform target)
        {
            source.anchoredPosition = target.anchoredPosition;
            source.anchorMin = target.anchorMin;
            source.anchorMax = target.anchorMax;
        }

        public static void CopySize(this RectTransform source, RectTransform target)
        {
            source.position = target.position;
            source.rotation = target.rotation;
            source.localScale = target.localScale;
        }
    }
}