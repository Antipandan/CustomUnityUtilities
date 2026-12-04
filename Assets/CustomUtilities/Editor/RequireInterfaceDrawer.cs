using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using CustomUtility;
using Object = UnityEngine.Object;

namespace CustomUtility.Editor
{
    [CustomPropertyDrawer(typeof(RequireInterface<>))]
        [CustomPropertyDrawer(typeof(RequireInterface<,>))]

    public class RequireInterfaceDrawer : PropertyDrawer
    {
        // cant think of a good way of getting the name of the member variable from the class so hardcoding it
        const string UnderlyingValueFieldName = "underlyingValue";

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty underlyingProperty = property.FindPropertyRelative(UnderlyingValueFieldName);
            InterfaceArgs args = GetArguments(fieldInfo);

            EditorGUI.BeginProperty(position, label, property);

            Object assignedObject = EditorGUI.ObjectField(position, label, underlyingProperty.objectReferenceValue,
                args.ObjectType, true);

            if (assignedObject != null)
            {
                Object obj = null;

                if (assignedObject is GameObject gameObject) obj = gameObject.GetComponent(args.InterfaceType);
                else if (args.InterfaceType.IsAssignableFrom(assignedObject.GetType())) obj = assignedObject;
                
                if (obj != null) ValidateAndAssignObject(underlyingProperty, obj, obj.name, args.InterfaceType.Name);
                else
                {
                    string message =
                        $"Assigned object does not implement required interface '{args.InterfaceType.Name}'.";
                    Logging.LogRegularStringMessage(message, ErrorSeverity.Warning);
                    underlyingProperty.objectReferenceValue = null;
                }
            }
            else underlyingProperty.objectReferenceValue = null;

            EditorGUI.EndProperty();
        }

        private static InterfaceArgs GetArguments(FieldInfo fieldInfo)
        {
            Type fieldType = fieldInfo.FieldType;

            if (!TryGetTypes(fieldType, out var objectType, out var interfaceType))
            {
                HandleCollections(fieldType, out objectType, out interfaceType);
            }

            return new InterfaceArgs(objectType, interfaceType);
            
        }
        
        private static bool TryGetTypes(Type type, out Type objType, out Type intfType)
        {
            objType = intfType = null;

            if (type == null) return false;
            if (type.IsGenericType != true) return false;

            var genericType = type.GetGenericTypeDefinition();
            if (genericType == typeof(RequireInterface<>)) type = type.BaseType;
            if (type == null || type.GetGenericTypeDefinition() != typeof(RequireInterface<,>)) return false;
            Type[] types = type.GetGenericArguments();
            intfType = types[0];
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
                property.objectReferenceValue = targetObject;
            }
            else
            {
                var message = interfaceName != null
                    ? $"GameObject '{componentNameOrType}'"
                    : "assigned object";

                Debug.LogWarning(
                    $"The {message} does not have a component that implements '{interfaceName}'."
                );
                property.objectReferenceValue = null;
            }
        }
    }

    internal struct InterfaceArgs
    {
        public readonly Type ObjectType;
        public readonly Type InterfaceType;

        public InterfaceArgs(Type objectType, Type interfaceType)
        {
            Debug.Assert(typeof(Object).IsAssignableFrom(objectType),
                $"{nameof(objectType)} needs to be of Type {typeof(Object)}.");
            Debug.Assert(interfaceType.IsInterface, $"{nameof(interfaceType)} needs to be an interface.");

            ObjectType = objectType;
            InterfaceType = interfaceType;
        }
    }
}