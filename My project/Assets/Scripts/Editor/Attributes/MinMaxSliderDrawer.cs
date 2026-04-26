using RaceForTheCure.Attributes;
using UnityEditor;
using UnityEngine;

namespace RaceForTheCure.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer
    {
        private const float field_width = 50f;
        private const float spacing = 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Vector2)
            {
                EditorGUI.LabelField(position, label.text, "MinMaxSlider requires Vector2.");
                return;
            }

            MinMaxSliderAttribute attr = (MinMaxSliderAttribute)attribute;
            Vector2 range = property.vector2Value;

            float labelWidth = EditorGUIUtility.labelWidth;
            float sliderWidth = position.width - labelWidth - field_width * 2f - spacing * 2f;

            Rect labelRect = new Rect(position.x, position.y, labelWidth, position.height);
            Rect minRect = new Rect(position.x + labelWidth, position.y, field_width, position.height);
            Rect sliderRect = new Rect(minRect.xMax + spacing, position.y, sliderWidth, position.height);
            Rect maxRect = new Rect(sliderRect.xMax + spacing, position.y, field_width, position.height);

            EditorGUI.LabelField(labelRect, label);

            EditorGUI.BeginChangeCheck();
            float newMin = EditorGUI.FloatField(minRect, range.x);
            float sMin = range.x;
            float sMax = range.y;
            EditorGUI.MinMaxSlider(sliderRect, ref sMin, ref sMax, attr.Min, attr.Max);
            float newMax = EditorGUI.FloatField(maxRect, range.y);

            if (EditorGUI.EndChangeCheck())
            {
                if (!Mathf.Approximately(newMin, range.x)) sMin = newMin;
                if (!Mathf.Approximately(newMax, range.y)) sMax = newMax;
                sMin = Mathf.Clamp(sMin, attr.Min, sMax);
                sMax = Mathf.Clamp(sMax, sMin, attr.Max);
                property.vector2Value = new Vector2(sMin, sMax);
            }
        }
    }
}
