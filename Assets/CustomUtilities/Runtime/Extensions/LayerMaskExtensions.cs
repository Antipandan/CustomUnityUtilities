using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility
{
    public static class LayerMaskExtensions
    {
        private const int removalMaskValue = 1 << 31;

        /// <summary>
        /// Checks if a layer is present inside another LayerMask.
        /// </summary>
        /// <param name="mask">Mask to check</param>
        /// <param name="exponent">Exponent used to check for a specific layer. 
        /// Only accepts values in the range of 0 - 31. Will return false if exponent falls outside.</param>
        public static bool HasLayerExponent(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return false;
            return (mask & (1 << exponent)) != 0;       
        }

        /// <summary>
        /// Checks if a layer is present inside another LayerMask.
        /// </summary>
        /// <param name="mask">Mask to check</param>
        /// <param name="exponent">Exponent used to check for a specific layer. 
        /// Only accepts values in the range of 0 - 31. Will return false if exponent falls outside.</param>
        public static bool HasLayerExponent(this LayerMask mask, int exponent = 0)
        {
            return mask.value.HasLayerExponent(exponent);
        }

        /// <summary>
        /// Checks if a specific layer is present inside the given LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask to inspect</param>
        /// <param name="value">The layer value to check (e.g., 5 for "Enemy" or 1 for "Player")</param>
        /// <returns><c>true</c> if the layer is set in the mask; otherwise <c>false</c></returns>
        public static bool HasLayer(this LayerMask mask, int value = 0)
        {
            return (mask.value & value) != 0;
        }

        /// <summary>
        /// Checks if a specific layer is present inside the given LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask to inspect</param>
        /// <param name="maskValue">A LayerMask object containing one or more layers to check against</param>
        /// <returns><c>true</c> if any layer from maskValue is set in the given mask; otherwise <c>false</c></returns>
        public static bool HasLayer(this LayerMask mask, LayerMask maskValue)
        {
            return mask.HasLayer(maskValue.value);
        }

        /// <summary>
        /// Adds one or more layers to a layerMask
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="exponent">The exponent value for the layer bit (range 0-31)</param>
        /// <returns>The modified int LayerMask with the new layer added</returns>
        public static int AddLayerExponent(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return mask;
            return mask | (1 << exponent);
        }

        /// <summary>
        /// Adds a specific layer value to the LayerMask's internal value.
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="value">The integer layer value to add (e.g., 2 for "Enemy" or 10 for "Ground")</param>
        /// <returns>The modified int LayerMask with the new layer added</returns>
        public static int AddLayer(this LayerMask mask, int value = 0)
        {
            return mask.value.AddLayer(value);
        }

        /// <summary>
        /// Adds a whole LayerMask to an integer representation.
        /// </summary>
        /// <param name="mask">The integer LayerMask to modify</param>
        /// <param name="maskValue">Another LayerMask containing layer bits to combine</param>
        /// <returns>The modified int with all combined layer bits</returns>
        public static int AddLayer(this int mask, LayerMask maskValue)
        {
            return mask | maskValue.value;
        }

        /// <summary>
        /// Adds an exponent value to a LayerMask's internal representation.
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="exponent">The exponent value for the layer bit (range 0-31)</param>
        /// <returns>The modified LayerMask with the new layer added</returns>
        public static int AddLayerExponent(this LayerMask mask, int exponent = 0)
        {
            return mask.value.AddLayerExponent(exponent);
        }

        /// <summary>
        /// Removes a layer from an integer LayerMask using bitwise AND NOT operation.
        /// </summary>
        /// <param name="mask">The integer LayerMask to modify</param>
        /// <param name="removalMask">The layer value or mask to remove (must be a power of 2 for clean removal)</param>
        /// <returns>The modified int LayerMask with the specified layers cleared</returns>
        public static int RemoveLayer(this int mask, int removalMask)
        {
            return mask & ~removalMask;
        }

        /// <summary>
        /// Removes a layer from a LayerMask using the underlying value's RemoveLayer method.
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="removalMask">A LayerMask containing layers to be removed (must use RemoveLayer on target)</param>
        /// <returns>The modified LayerMask with the specified layers cleared</returns>
        public static int RemoveLayer(this LayerMask mask, LayerMask removalMask)
        {
            return mask.value.RemoveLayer(removalMask.value);
        }

        /// <summary>
        /// Gets the exponent value of the most significant bit in an integer representation.
        /// </summary>
        /// <param name="mask">The integer LayerMask with active layer bits set</param>
        /// <returns>The index of the highest-set bit (e.g., 5 for "Enemy" or 10 for "Ground")</returns>
        public static int GetMostSignificantBitExponent(this int mask)
        {
            return (int)MathF.Log10(mask);
        }

        /// <summary>
        /// Gets the exponent value of the most significant bit in a LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask with one or more active layer bits set</param>
        /// <returns>The index of the highest-set bit as an integer exponent (e.g., 5 for "Enemy" or 10 for "Ground")</returns>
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