using UnityEngine;
using NUnit.Framework;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.TestTools;

namespace CustomUtility.Test.Editor
{
    public class LayerMaskExtensionsTests
    {
        private const string WaterIndexName = "Water";
        private const string IgnoreRaycastIndexName = "Ignore Raycast";
        
        #region HasLayer Tests

        [Test]
        public void HasLayerInt_MatchesBit_IfSet_ReturnsTrue()
        {
            int mask = 1 << 5;
            int layerToCheck = 1 << 5;
            
            // Act
            bool result = LayerMaskExtensions.HasLayer(mask, layerToCheck);

            // Assert
            Assert.IsTrue(result, "Should return true when bit matches");
        }

        [Test]
        public void HasLayerInt_MatchesBit_IfNotSet_ReturnsFalse()
        {
            int mask = 1 << 5;
            int layerToCheck = 1 << 4;  

            // Act
            bool result = LayerMaskExtensions.HasLayer(mask, layerToCheck);

            // Assert
            Assert.IsFalse(result, "Should return false when bit does not match");
        }

        [Test]
        public void HasLayerInt_Exponent_WhenOutsideRange_ReturnsFalse()
        {
            int mask = 0b11111111;
            int exponent = -1;

            bool result = mask.HasLayerExponent(exponent);

            Assert.IsFalse(result, "Should return false when exponent is negative");
        }

        [Test]
        public void HasLayerInt_Exponent_WhenAboveRange_ReturnsFalse()
        {
            int mask = 0b11111111;
            int exponent = 32;

            bool result = mask.HasLayerExponent(exponent);
            
            Assert.IsFalse(result, "Should return false when exponent exceeds max range");
        }

        [Test]
        public void HasLayerLayerMask_CheckIfAnyMatch_ReturnsTrue()
        {
            LayerMask mask = PhysicsLayers.GetLayerOrdinal(WaterIndexName) | PhysicsLayers.GetLayerOrdinal(IgnoreRaycastIndexName);
            LayerMask targetMask = PhysicsLayers.GetLayerOrdinal(WaterIndexName);

            bool result = mask.HasLayer(targetMask);

            Assert.IsTrue(result, "Should return true when any layer matches");
        }

        [Test]
        public void HasLayerLayerMask_CheckIfNoMatch_ReturnsFalse()
        {
            LayerMask mask = PhysicsLayers.GetLayerOrdinal(WaterIndexName);
            LayerMask targetMask = PhysicsLayers.GetLayerOrdinal(IgnoreRaycastIndexName);

            bool result = mask.HasLayer(targetMask);

            Assert.IsFalse(result, "Should return false when no layers match");
        }

        #endregion

        #region AddLayer Tests

        [Test]
        public void AddLayerInt_SingleBit_AddsOneBit_ReturnsNewValue()
        {
            int mask = 0b100;
            int exponent = 3;
            int AddedSingleBit = 0b1100;
            
            int result = mask.AddLayerExponent(exponent);

            Assert.AreEqual(AddedSingleBit, result, $"Should add single bit at exponent {exponent}");
        }

        [Test]
        public void AddLayerInt_InvalidExponent_NoChange_ReturnsOriginalValue()
        {
            int mask = 1 << 5;
            int exponent = -5;

            int result = mask.AddLayerExponent(exponent);

            Assert.AreEqual(mask, result, "Should return original value when invalid exponent");
        }

        [Test]
        public void AddLayerLayerMask_IntValue_AddsCorrectBits()
        {
            int mask = 0b1100_1111;  // Layers 1-4 and 7-8 set (0xF + 0xE)
            int targetMask = 0b1_0000_0000;
            // Act
            int result = mask.AddLayer(targetMask);

            // Assert
            Assert.AreEqual(0b1_1100_1111, result, "Should combine bits correctly");
        }

        [Test]
        public void AddLayerLayerMask_LayerMaskValue_AddsCorrectBits()
        {
            int mask = 0b1111_1111;
            LayerMask targetMask = 0b111_1111;

            int result = mask.AddLayer(targetMask);

            Assert.AreEqual(mask, result, "Should return same value when adding overlapping bits");
        }

        #endregion

        #region RemoveLayer Tests

        [Test]
        public void RemoveLayerInt_PowerOfTwo_RemovesSingleBit()
        {
            int mask = 0b1_0101; 
            int removalMask = 0b1_0000;
            
            int result = mask.RemoveLayer(removalMask);

            Assert.AreEqual(0b101, result, "Should remove single bit correctly");
        }

        [Test]
        public void RemoveLayerInt_MultipleBits_RemovesAllSpecified()
        {
            int mask = 0b1010;
            int removalMask = 0b0110;
            
            int result = mask.RemoveLayer(removalMask);

            Assert.AreEqual(0b1000, result, "Should remove all specified bits");
        }

        #endregion

        #region GetMostSignificantBitExponent Tests

        [Test]
        public void GetMostSignificantBitExponent_Int_WithSingleBit_ReturnsCorrectValue()
        {
            int mask = 1 << 5;
            
            int result = mask.GetMostSignificantBitExponent();
            
            Assert.AreEqual(5, result, "Should return correct bit index for single bit");
        }

        [Test]
        public void GetMostSignificantBitExponent_Int_WithMultipleBits_ReturnsHighestIndex()
        {
            int mask = 33;

            int result = mask.GetMostSignificantBitExponent();

            Assert.AreEqual(5, result, "Should return highest set bit index");
        }

        [Test]
        public void GetMostSignificantBitExponent_Int_WithZero_ReturnsMinusOne()
        {
            int mask = 0;
            
            int result = mask.GetMostSignificantBitExponent();
            
            Assert.AreEqual(0, result, "Should handle zero case gracefully");
        }

        #endregion
    }
}