using UnityEngine;
using System;
using Random = System.Random;

namespace CustomUtility
{
    public static class Vector3Extensions
    {

        /// <summary>
        /// Randomizes a Vector3 between an interval
        /// </summary>
        /// <param name="min">Minimum values</param>
        /// <param name="max">Maximum values</param>
        /// <param name="rand">System.Random reference. Can be left null</param>
        public static Vector3 RandomizeVector(this Vector3 min, Vector3 max, Random rand = null)
        {
            rand ??= new Random();
            float randX = rand.RangeFloat(min.x, max.x);
            float randY = rand.RangeFloat(min.y, max.y);
            float randZ = rand.RangeFloat(min.z, max.z);
            return new Vector3(randX, randY,  randZ);
        }

        /// <summary>
        /// Randomizes a Vector3 between an interval
        /// </summary>
        /// <param name="currentVector">Useless. Only used to call the extension method</param>
        /// <param name="min">Minimum values</param>
        /// <param name="max">Maximum values</param>
        /// <param name="rand">System.Random reference. Can be left null</param>
        public static Vector3 RandomizeVector(this Vector3 currentVector, Vector3 min, Vector3 max, Random rand = null)
        {
            rand ??= new Random();
            float randX = rand.RangeFloat(min.x, max.x);
            float randY = rand.RangeFloat(min.y, max.y);
            float randZ = rand.RangeFloat(min.z, max.z);
            return new Vector3(randX, randY,  randZ);
        }
        
        /// <summary>
        /// Clamps the X, Y and Z value of a Vector3. min parameter establishes the min values for the Vector3.
        /// Max establishes the max value for the Vector3.
        /// </summary>
        /// <param name="vector">Vector2 to clamp</param>
        /// <param name="min">Minimum values</param>
        /// <param name="max">Maximum values</param>
        public static Vector3 Clamp(this Vector3 vector, Vector3 min, Vector3 max)
        {
            float x = Mathf.Clamp(vector.x, min.x, max.x);
            float y = Mathf.Clamp(vector.y, min.y, max.y);
            float z = Mathf.Clamp(vector.z, min.z, max.z);
            return new Vector3(x, y, z);
        }
        
        
        /// <summary>
        /// Create new vector where every component is lhs / rhs e.g new vector3(1/vector.x)...
        /// </summary>
        /// <param name="rhs">Vector that is the denominatoer</param>
        /// <param name="lhs">Scalar value that is the nominator</param>
        public static Vector3 Divide(this Vector3 rhs, float lhs)
        {
            return new Vector3(lhs / rhs.x, lhs / rhs.y, lhs / rhs.z);
        }

        /// <summary>
        /// Multiply one Vector3 with another e.g Vector3 * Vector3 = x * x, y * y, z * z
        /// </summary>
        public static Vector3 Multiply(this Vector3 lhs, Vector3 rhs = default)
        {
            return new Vector3(lhs.x * rhs.x, lhs.y * rhs.y, lhs.z * rhs.z);
        }

        /// <summary>
        /// Multiply one Vector3 by another e.g Vector3 * Vector3 = x + x *= x, y + y *= y, z + z *= z
        /// </summary>
        public static Vector3 MultiplyWith(this Vector3 lhs, Vector3 rhs)
        {
            return new Vector3(lhs.x + (lhs.x * rhs.x), lhs.y + (lhs.y * rhs.y), lhs.z + (lhs.z * rhs.z));
        }
    }
}