using System;
using UnityEngine;

namespace CustomUtility
{
    public class MinMax : PropertyAttribute
    {
        private readonly float min;
        private readonly float max;

        public MinMax(float min = -1f, float max = 1f)
        {
            this.min = Mathf.Min(min, max);
            this.max = Mathf.Max(min, max);
        }

        public float Min
        {
            get => min;
        }

        public float Max
        {
            get => max;
        }
    }
}