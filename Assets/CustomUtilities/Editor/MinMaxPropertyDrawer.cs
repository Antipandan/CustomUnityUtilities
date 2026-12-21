using System;
using CustomUtility;
using UnityEditor;
using UnityEngine;

namespace CustomUtility.Editor
{
    [CustomPropertyDrawer(typeof(MinMax))]
    public class MinMaxPropertyDrawer : PropertyDrawer
    {
        private const string xValue = "x";
        private const string yValue = "y";

        /// <summary>
        /// Renders the custom min-max slider UI in the Unity inspector.
        /// Displays two values (x and y) with a MinMaxSlider, respecting minimum and maximum constraints.
        /// </summary>
        /// <param name="position">The Rect where the property should be rendered</param>
        /// <param name="property">The SerializedProperty containing x and y values</param>
        /// <param name="label">The GUIContent label for the property</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            MinMax underlyingAttribute = (MinMax)attribute;
            
            EditorGUI.BeginProperty(position, label, property);
            SanityCheck(position, underlyingAttribute);
            
            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (property.propertyType)
            {
                case SerializedPropertyType.Vector2:
                    HandleFloatCase(label, position, property, underlyingAttribute);
                    break;
                case SerializedPropertyType.Vector2Int:
                    HandleIntCase(label, position, property, underlyingAttribute);
                    break;
                default:
                    throw new ArgumentOutOfRangeException($"Couldn't find appropriate type");
            }
            
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Validates that the MinMax attribute is present and performs sanity checks.
        /// Displays error message if the attribute cannot be found.
        /// </summary>
        /// <param name="position">The Rect for where to place the label or error message</param>
        /// <param name="underlyingAttribute">The MinMax attribute from the property</param>
        private void SanityCheck(Rect position, MinMax underlyingAttribute)
        {
            if (underlyingAttribute == null)
            {
                EditorGUI.LabelField(position, "unable to find required attribute!");
            }
        }

        /// <summary>
        /// Handles drawing a min-max slider UI when both x and y values are floats.
        /// Displays two horizontal float fields with a MinMaxSlider between them,
        /// respecting the minimum and maximum constraints from the underlying attribute.
        /// </summary>
        /// <param name="label">The GUIContent label for the property</param>
        /// <param name="position">The Rect where the UI should be rendered</param>
        /// <param name="property">The SerializedProperty containing x and y properties</param>
        /// <param name="underlyingAttribute">The MinMax attribute with Min and Max constraints</param>
        private void HandleFloatCase(GUIContent label, Rect position, SerializedProperty property, MinMax underlyingAttribute)
        {
            SerializedProperty xProp = property.FindPropertyRelative(xValue);
            SerializedProperty yProp = property.FindPropertyRelative(yValue);
            
            float min = underlyingAttribute.Min;
            float max = underlyingAttribute.Max;
            float x = xProp.floatValue;
            float y = yProp.floatValue;
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(position.width / 2f));
            
            EditorGUI.BeginChangeCheck();
            x = EditorGUILayout.FloatField(x, GUILayout.Width(40f), GUILayout.MinWidth(30f));
            EditorGUILayout.MinMaxSlider(ref x, ref y, min, max);
            y = EditorGUILayout.FloatField(y, GUILayout.Width(40f), GUILayout.MinWidth(30f));
            
            EditorGUILayout.EndHorizontal();
            
            if (EditorGUI.EndChangeCheck())
            {
                xProp.floatValue = x;
                yProp.floatValue = y;
            }
        }

        /// <summary>
        /// Handles drawing a min-max slider UI when both x and y values are ints.
        /// Displays two horizontal integer fields with a MinMaxSlider between them,
        /// clamping values to valid int range while respecting attribute constraints.
        /// </summary>
        /// <param name="label">The GUIContent label for the property</param>
        /// <param name="position">The Rect where the UI should be rendered</param>
        /// <param name="property">The SerializedProperty containing x and y integer properties</param>
        /// <param name="underlyingAttribute">The MinMax attribute with Min and Max constraints</param>
        private static void HandleIntCase(GUIContent label, Rect position, SerializedProperty property, MinMax underlyingAttribute)
        {
            Vector2Int underlyingValue = property.vector2IntValue;
            
            float x = underlyingValue.x;
            float y = underlyingValue.y;
            
            int min = Math.Max((int)underlyingAttribute.Min, Int32.MinValue);
            int max = Math.Min((int)underlyingAttribute.Max, Int32.MaxValue);
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(position.width / 2f));
            
            x = EditorGUILayout.IntField((int)x, GUILayout.Width(40f));
            
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.MinMaxSlider(ref x, ref y, min, max);
            y = EditorGUILayout.IntField((int)y, GUILayout.Width(40f));
            
            EditorGUILayout.EndHorizontal();
            
            if (EditorGUI.EndChangeCheck())
            {
                underlyingValue.x = (int)x;
                underlyingValue.y = (int)y;
                property.vector2IntValue = underlyingValue;
            }
        }
    }
}