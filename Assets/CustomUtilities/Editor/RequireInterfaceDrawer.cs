using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomUtility.Editor
{
    [CustomPropertyDrawer(typeof(RequireInterface<>))]
    [CustomPropertyDrawer(typeof(RequireInterface<,>))]
    public class RequireInterfaceDrawer : PropertyDrawer
    {
        // cant think of a good way of getting the name of the member variable from the class so hardcoding it
        private const string UnderlyingValueFieldName = "underlyingValue";
        private static GUIStyle labelStyle = new GUIStyle(EditorStyles.label);
        private const int defaultFieldOffsetX = 18;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty underlyingProperty = property.FindPropertyRelative(UnderlyingValueFieldName);
            InterfaceArgs genericArgs = GetArguments(fieldInfo);

            EditorGUI.BeginProperty(position, label, property);

            Object assignedObject = EditorGUI.ObjectField(position, label, underlyingProperty.objectReferenceValue,
                genericArgs.ObjectType, true);

            if (Event.current.type == EventType.Repaint)
            {
                if (genericArgs.InterfaceType != null)
                {
                    Rect contentRect = position;
                    GUIContent content = EditorGUIUtility.TrTextContent($"{genericArgs.InterfaceType.Name}");
                    Vector2 size = labelStyle.CalcSize(content);
                    labelStyle.alignment = TextAnchor.MiddleRight;
                    contentRect.width = size.x;
                    contentRect.x += position.width - contentRect.width - defaultFieldOffsetX - 3f;
                    labelStyle.Draw(contentRect, content, GUIUtility.GetControlID(FocusType.Passive));
                }
            }

            if (assignedObject != null)
            {
                Object obj = null;

                if (assignedObject is GameObject gameObject) obj = gameObject.GetComponent(genericArgs.InterfaceType);
                else if (genericArgs.InterfaceType!.IsAssignableFrom(assignedObject.GetType())) obj = assignedObject;
                if (obj != null)
                {
                    ValidateAndAssignObject(underlyingProperty, obj, obj.name, genericArgs.InterfaceType!.Name);
                }
                else
                {
                    string message =
                        $"Assigned object does not implement required interface '{genericArgs.InterfaceType!.Name}'.";
                    Logging.LogRegularStringMessage(message, ErrorSeverity.Error);
                    underlyingProperty.objectReferenceValue = null;
                }
            }
            else underlyingProperty.objectReferenceValue = null;

            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Retrieves info regarding generics from reference field. Handles IList cases as well
        /// </summary>
        private static InterfaceArgs GetArguments(FieldInfo fieldInfo)
        {
            Type fieldType = fieldInfo.FieldType;

            if (!TryGetTypes(fieldType, out var objectType, out var interfaceType))
            {
                HandleCollections(fieldType, out objectType, out interfaceType);
            }

            return new InterfaceArgs(objectType, interfaceType);
            
        }
        
        private static bool TryGetTypes(Type type, out Type objType, out Type intType)
        {
            objType = null;
            intType = null;

            if (type == null) return false;
            if (!type.IsGenericType) return false;

            Type genericType = type.GetGenericTypeDefinition();
            if (genericType == typeof(RequireInterface<>)) type = type.BaseType;
            if (type == null || type.GetGenericTypeDefinition() != typeof(RequireInterface<,>)) return false;
            Type[] types = type.GetGenericArguments();
            intType = types[0];
            objType = types[1];
            return true;

        }
        
        private static void HandleCollections(Type type, out Type objectType, out Type interfaceType)
        {
            objectType = interfaceType = null;
            Type[] allInterfaces = type.GetInterfaces();
            if (allInterfaces.Length <= 0) return;
            
            Type RequireInterfaceType = null;
            foreach (Type t in allInterfaces)
            {
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IList<>)) RequireInterfaceType = t;
            }

            if (RequireInterfaceType == null) return;
            var elementType = RequireInterfaceType.GetGenericArguments()[0];
            TryGetTypes(elementType, out objectType, out interfaceType);
        }

        private static void ValidateAndAssignObject(SerializedProperty property, Object targetObject,
            string componentNameOrType, string interfaceName = null)
        {
            if (targetObject != null)
            {
                // reference does have the correct Interface implemented
                property.objectReferenceValue = targetObject;
            }
            else
            {
                string message = interfaceName != null ? $"GameObject '{componentNameOrType}'" : "assigned object";

                Debug.LogWarning(
                    $"The {message} does not have a component that implements '{interfaceName}'."
                );
                // remove reference if wrong interface is provided
                property.objectReferenceValue = null;
            }
        }
    }

    // this should maybe be replaced with a class but this isn't a hot path so does it really matter?
    internal readonly struct InterfaceArgs
    {
        private readonly Type objectType;
        private readonly Type interfaceType;

        public InterfaceArgs(Type objectType, Type interfaceType)
        {
            if (!typeof(Object).IsAssignableFrom(objectType))
            {
                Logging.LogRegularStringMessage(
                    $"{nameof(objectType)} needs to be of Type {typeof(Object)}. Current type is {objectType}.", ErrorSeverity.Error);
            }
            if (!interfaceType.IsInterface)
            {
                Logging.LogRegularStringMessage(
                    $"{nameof(interfaceType)} needs to be an interface. Current type is: {interfaceType}", ErrorSeverity.Warning);
            }

            this.objectType = objectType;
            this.interfaceType = interfaceType;
        }
        
        public Type ObjectType
        {
            get => objectType;
        }

        public Type InterfaceType
        {
            get => interfaceType;
        }
    }
}