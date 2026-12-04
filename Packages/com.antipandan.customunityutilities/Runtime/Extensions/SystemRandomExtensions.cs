using System;

namespace CustomUtility
{
    public static class SystemRandomExtensions
    {
        /// <summary>
        /// Gets a random value between an interval
        /// </summary>>
        /// <param name="min">Minimum value</param>
        /// <param name="max">Maximum value</param>
        /// <returns>Value in between min and max</returns>
        public static double Range(this Random random, float min, float max)
        {
            return random.NextDouble() * (max - min) + min;
        }

        /// <summary>
        /// Gets a random value between an interval
        /// </summary>>
        /// <param name="min">Minimum value</param>
        /// <param name="max">Maximum value</param>
        /// <returns>Value in between min and max</returns>
        public static float RangeFloat(this Random random, float min, float max)
        {
            return (float) random.NextDouble() * (max - min) + min;
        }
    }
}