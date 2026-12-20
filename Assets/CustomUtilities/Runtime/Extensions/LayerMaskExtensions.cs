using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Provides utility methods for checking and manipulating LayerMask instances.
    /// </summary>
    public static class LayerMaskExtensions
    {
        private const int removalMaskValue = 1 << 31;

        /// <summary>
        /// Checks if a layer is present inside another LayerMask.
        /// </summary>
        /// <param name="mask">Mask to check</param>
        /// <param name="exponent">Exponent used to check for a specific layer. 
        /// Only accepts values in the range of 0 - 31. Will return false if exponent falls outside.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasLayerExponent(this LayerMask mask, int exponent = 0)
        {
            return mask.value.HasLayerExponent(exponent);
        }

        /// <summary>
        /// Checks if a layer is present inside the given LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask to inspect</param>
        /// <param name="value">The layer value to check (e.g., 4 for "Enemy" or
        /// 1 for "Player" or 5 for both "Enemy" and "Player")</param>
        /// <returns><c>true</c> if one of the layers is set in the mask; otherwise <c>false</c></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasLayer(this LayerMask mask, int value = 0)
        {
            return (mask.value & value) != 0;
        }

        /// <summary>
        /// Checks if a layer is present inside the given LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask to inspect</param>
        /// <param name="maskValue">The layer value to check (e.g., 4 for "Enemy" or
        /// 1 for "Player" or 5 for both "Enemy" and "Player")</param>
        /// <returns><c>true</c> if one of the layers is set in the mask; otherwise <c>false</c></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasLayer(this LayerMask mask, LayerMask maskValue)
        {
            return mask.HasLayer(maskValue.value);
        }

        /// <summary>
        /// Adds a specific layer value to the LayerMask's internal value.
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="value">The integer layer value to add (e.g., 2 for "Enemy" or 10 for "Ground")</param>
        /// <returns>The modified int LayerMask with the new layer added</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int AddLayer(this int mask, LayerMask maskValue)
        {
            return mask | maskValue.value;
        }
        
        /// <summary>
        /// Adds one or more layers to a layerMask
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="exponent">The exponent value for the layer bit (range 0-31)</param>
        /// <returns>The modified int LayerMask with the new layer added</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int AddLayerExponent(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return mask;
            return mask | (1 << exponent);
        }

        /// <summary>
        /// Adds an exponent value to a LayerMask's internal representation.
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="exponent">The exponent value for the layer bit (range 0-31)</param>
        /// <returns>The modified LayerMask with the new layer added</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int AddLayerExponent(this LayerMask mask, int exponent = 0)
        {
            return mask.value.AddLayerExponent(exponent);
        }

        /// <summary>
        /// Removes one or more layer(s) from an integer LayerMask
        /// </summary>
        /// <param name="mask">The integer LayerMask to modify</param>
        /// <param name="removalMask">The layer value or mask to remove</param>
        /// <returns>The modified int LayerMask with the specified layer(s) cleared</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RemoveLayer(this int mask, int removalMask)
        {
            return mask & ~removalMask;
        }

        /// <summary>
        /// Removes one or more layer(s) from a LayerMask
        /// </summary>
        /// <param name="mask">The LayerMask to modify</param>
        /// <param name="removalMask">A LayerMask containing layer(s) to be removed</param>
        /// <returns>The modified LayerMask with the specified layer(s) cleared</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RemoveLayer(this LayerMask mask, LayerMask removalMask)
        {
            return mask.value.RemoveLayer(removalMask.value);
        }

        /// <summary>
        /// Removes a specific layer bit from the specified mask based on the exponent.
        /// </summary>
        /// <param name="mask">The mask to modify.</param>
        /// <param name="exponent">The index of the bit to remove. Only accepts values in the range of 0 - 31.</param>
        /// <returns>The modified mask with the bit cleared, or the original mask if the exponent is invalid.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RemoveLayerExponent(this int mask, int exponent = 0)
        {
            if (!IsValidExponent(exponent)) return mask;
            return mask & ~(1 << exponent);
        }

        /// <summary>
        /// Removes a specific layer bit from the specified mask based on the exponent.
        /// </summary>
        /// <param name="mask">The mask to modify.</param>
        /// <param name="exponent">The index of the bit to remove. Only accepts values in the range of 0 - 31.</param>
        /// <returns>The modified mask with the bit cleared, or the original mask if the exponent is invalid.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int RemoveLayerExponent(this LayerMask mask, int exponent = 0)
        {
            return mask.value.RemoveLayerExponent(exponent);
        }

        /// <summary>
        /// Gets the exponent value of the most significant bit in an integer representation.
        /// </summary>
        /// <param name="mask">The integer LayerMask with active layer bits set</param>
        /// <returns>The index of the highest-set bit (e.g., 5 for "Enemy" or 10 for "Ground")</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetMostSignificantBitExponent(this int mask)
        {
            return Math.Max((int)Math.Log(mask, 2), 0);
        }

        /// <summary>
        /// Gets the exponent value of the most significant bit in a LayerMask.
        /// </summary>
        /// <param name="mask">The LayerMask with one or more active layer bits set</param>
        /// <returns>The index of the highest-set bit as an integer exponent (e.g., 5 for "Enemy" or 10 for "Ground")</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetMostSignificantBitExponent(this LayerMask mask)
        {
            return mask.value.GetMostSignificantBitExponent();
        }
    
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsValidExponent(int exponent)
        {
            return exponent >= 0 && exponent <= 31;
        }
    }
}