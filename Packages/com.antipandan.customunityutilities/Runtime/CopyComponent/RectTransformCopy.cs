using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public static class RectTransformCopy
    {
        /// <summary>
        /// Copies the value of get / set properties that are present on source type into instance of target of same type
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyRectTransform(this RectTransform source, RectTransform target)
        {
            source.CopyAnchor(target);
            source.CopyTransform(target);
        }

        /// <summary>
        /// Copy anchor of source into target RectTransform
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyAnchor(this RectTransform source, RectTransform target)
        {
            target.anchoredPosition = source.anchoredPosition;
            target.anchorMin = source.anchorMin;
            target.anchorMax = source.anchorMax;
        }

        /// <summary>
        /// Copy Transform of source into target
        /// </summary>
        /// <param name="source">Component to copy from</param>
        /// <param name="target">Component to paste values to</param>
        public static void CopyTransform(this RectTransform source, RectTransform target)
        {
            target.position = source.position;
            target.anchoredPosition = source.anchoredPosition;
            target.rotation = source.rotation;
            target.position = source.position;
        }
    }
}