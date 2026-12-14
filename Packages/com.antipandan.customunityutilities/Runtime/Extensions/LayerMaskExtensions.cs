using System;
using UnityEngine;

namespace CustomUtility
{
    public static class LayerMaskExtensions
    {
        private const int removalMaskValue = 1 << 31;
        public static bool HasLayer(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return false;
            return (mask & (1 << exponent)) != 0;       
        }
        public static bool HasLayer(this LayerMask mask, int exponent = 0)
        {
            return mask.value.HasLayer(exponent);
        }

        public static int AddLayer(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return mask;
            return mask | (1 << exponent);
        }

        public static int AddLayer(this LayerMask mask, int exponent = 0)
        {
            return mask.value.AddLayer(exponent);
        }

        public static int RemoveLayer(this int mask, int removalMask)
        {
            return mask & ~removalMask;
        }

        public static int RemoveLayer(this LayerMask mask, LayerMask removalMask)
        {
            return mask.value.RemoveLayer(removalMask.value);
        }

        public static int GetMostSignificantBitExponent(this int mask)
        {
            return (int)MathF.Log10(mask);
        }

        public static int GetMostSignificantBitExponent(this LayerMask mask)
        {
            return mask.value.GetMostSignificantBitExponent();
        }

        private static bool IsValidExponent(int exponent)
        {
            return exponent >= 0 && exponent <= 31;
        }
    }
}