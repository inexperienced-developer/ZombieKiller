using UnityEngine;

namespace RaceForTheCure.Attributes
{
    /// <summary>
    /// Renders a Vector2 field as a min/max range slider in the Inspector.
    /// x = min, y = max, both clamped to [Min, Max].
    /// </summary>
    public class MinMaxSliderAttribute : PropertyAttribute
    {
        public readonly float Min;
        public readonly float Max;

        public MinMaxSliderAttribute(float min, float max)
        {
            Min = min;
            Max = max;
        }
    }
}
