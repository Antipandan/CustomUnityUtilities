using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomUtility.Editor
{
    /// <summary>
    /// A custom property drawer that draws a regular object field with extra information
    /// regarding which interface is expected to be implemented by the underlying value
    /// </summary>
    [CustomPropertyDrawer(typeof(RequireInterface<>))]
    [CustomPropertyDrawer(typeof(RequireInterface<,>))]
    public class RequireInterfaceDrawer : PropertyDrawer
    {
        // Hardcoded field name for the underlying value (Unity stores it internally with this name)
        private static readonly GUIStyle labelStyle = new GUIStyle(EditorStyles.label);
        private const string UnderlyingValueFieldName = "underlyingValue";
        private const int defaultFieldOffsetX = 18;

        /// <summary>
        /// Renders the property editor UI for RequireInterface attributes in Unity's inspector.
        /// This custom drawer provides enhanced validation that checks if assigned
        /// objects actually implement the required interface.
        /// 
        /// How it works:
        /// - Finds the underlying object reference field and validates its target implements the required interface
        /// - Displays the interface name for visibility
        /// - Automatically updates the property value if a valid object with the correct interface is found
        /// - Logs errors when objects are assigned that don't implement the required interface
        /// </summary>
        /// <param name="position">The Rect where the property should be rendered</param>
        /// <param name="property">The SerializedProperty containing the underlying object reference and type information</param>
        /// <param name="label">The GUIContent label to display in the inspector</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Find the underlying value field that stores the actual object reference
            SerializedProperty underlyingProperty = property.FindPropertyRelative(UnderlyingValueFieldName);
            
            // Retrieve information about the generic type parameters (objectType and interfaceType)
            InterfaceArgs genericArgs = GetArguments(fieldInfo);

            EditorGUI.BeginProperty(position, label, property);

            // Display the object reference field with appropriate UI based on the target type
            Object assignedObject = EditorGUI.ObjectField(position, label, underlyingProperty.objectReferenceValue,
                genericArgs.ObjectType, true);

            // If Unity just repainted (no changes made), show interface information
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

            // If an object is assigned, validate it against the required interface
            if (assignedObject != null)
            {
                Object obj = null;

                // Try to get the component that implements the interface if it's a GameObject
                if (assignedObject is GameObject gameObject) 
                    obj = gameObject.GetComponent(genericArgs.InterfaceType);
                
                // Otherwise, check if the object itself implements the interface
                else if (genericArgs.InterfaceType!.IsAssignableFrom(assignedObject.GetType())) 
                    obj = assignedObject;
                
                if (obj != null)
                {
                    ValidateAndAssignObject(underlyingProperty, obj, obj.name, genericArgs.InterfaceType!.Name);
                }
                else
                {
                    string message = $"Assigned object does not implement required interface '{genericArgs.InterfaceType!.Name}'.";
                    Logging.LogRegularStringMessage(message, ErrorSeverity.Error);
                    underlyingProperty.objectReferenceValue = null;
                }
            }
            else 
                underlyingProperty.objectReferenceValue = null;

            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Extracts the object type and interface type from a FieldInfo's type, handling both simple and generic types.
        /// This is the primary method for parsing the RequireInterface attribute parameters from any class field.
        /// 
        /// Handles these patterns:
        /// - Direct: RequireInterface(IFoo) (objectType = Object, interfaceType = IFoo)
        /// - Two-parameter: RequireInterface(IFoo, TObj) (objectType = TObj, interfaceType = IFoo)
        /// - Collection: IList(IFoo) or any IEnumerable where the element type is a RequireInterface pattern
        /// </summary>
        /// <param name="fieldInfo">The FieldInfo representing the attribute's field definition</param>
        private static InterfaceArgs GetArguments(FieldInfo fieldInfo)
        {
            Type fieldType = fieldInfo.FieldType;

            // Attempt to extract from direct type parameters first
            if (!TryGetTypes(fieldType, out var objectType, out var interfaceType))
            {
                // If that fails, try to handle collection types specially (like IList<IFoo>)
                HandleCollections(fieldType, out objectType, out interfaceType);
            }

            return new InterfaceArgs(objectType, interfaceType);
        }
    
        /// <summary>
        /// Attempts to extract object type and interface type from a generic type definition.
        /// Returns false if the type doesn't match any known RequireInterface pattern.
        /// </summary>
        /// <param name="type">The Type being inspected</param>
        /// <param name="objType">Output parameter: the object type (e.g., typeof(Object))</param>
        /// <param name="intType">Output parameter: the interface type (e.g., IFoo)</param>
        private static bool TryGetTypes(Type type, out Type objType, out Type intType)
        {
            objType = null;
            intType = null;

            if (type == null) return false;
            
            // Generic types only support RequireInterface<> patterns
            if (!type.IsGenericType) return false;

            Type genericType = type.GetGenericTypeDefinition();
            
            // Single parameter case: RequireInterface<IFoo> -> obj=Object, iface=IFoo
            if (genericType == typeof(RequireInterface<>)) 
                type = type.BaseType;
            
            if (type == null || type.GetGenericTypeDefinition() != typeof(RequireInterface<,>)) return false;
            
            // Two-parameter case: RequireInterface<IFoo, Object> -> obj=Object, iface=IFoo
            Type[] types = type.GetGenericArguments();
            intType = types[0];     // First parameter is the interface type
            objType = types[1];      // Second parameter is the object type
            
            return true;
        }

        /// <summary>
        /// Special handling for collection types (IList, IEnumerable) where each element type might be a RequireInterface pattern.
        /// This allows IList(IFoo), List(Bar), and other collection-based properties to work correctly.
        /// </summary>
        /// <param name="type">The Type being inspected (typically a collection interface like IList)</param>
        /// <param name="objectType">Output parameter: the element type</param>
        /// <param name="interfaceType">Output parameter: the interface type within the elements</param>
        private static void HandleCollections(Type type, out Type objectType, out Type interfaceType)
        {
            objectType = interfaceType = null;
            
            // Get all interfaces implemented by this type
            Type[] allInterfaces = type.GetInterfaces();
            
            if (allInterfaces.Length <= 0) return;

            Type RequireInterfaceType = null;
            
            // Look for an element type that is itself a RequireInterface pattern
            foreach (Type t in allInterfaces)
            {
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IList<>)) 
                    RequireInterfaceType = t;
            }

            if (RequireInterfaceType == null) return;
            
            // Extract the element type from IList<T> and recursively process it
            var elementType = RequireInterfaceType.GetGenericArguments()[0];
            TryGetTypes(elementType, out objectType, out interfaceType);
        }

        /// <summary>
        /// Validates that an assigned object actually implements the required interface.
        /// Updates the property with a correct reference if needed, or clears it and logs appropriate errors.
        /// 
        /// This is the core validation logic that ensures user error-prone assignments are caught immediately.
        /// </summary>
        /// <param name="property">The SerializedProperty containing the object reference</param>
        /// <param name="targetObject">The Object being validated (either from GameObject component or direct assignment)</param>
        /// <param name="componentNameOrType">Additional context about the source of the object, if applicable</param>
        /// <param name="interfaceName">Optional interface name for more specific error messages</param>
        private static void ValidateAndAssignObject(SerializedProperty property, Object targetObject,
            string componentNameOrType, string interfaceName = null)
        {
            if (targetObject != null)
            {
                // Reference does have the correct Interface implemented
                property.objectReferenceValue = targetObject;
            }
            else
            {
                string message = interfaceName != null ? $"GameObject '{componentNameOrType}'" : "assigned object";

                Debug.LogWarning(
                    $"The {message} does not have a component that implements '{interfaceName}'."
                );
                // Remove reference if wrong interface is provided
                property.objectReferenceValue = null;
            }
        }
    }

    /// <summary>
    /// A readonly struct that holds information extracted from RequireInterface attribute parameters.
    /// This helps with type validation and provides clear feedback about expected types.
    /// </summary>
    internal readonly struct InterfaceArgs
    {
        private readonly Type objectType;
        private readonly Type interfaceType;

        /// <summary>
        /// Constructs an InterfaceArgs instance from object and interface types.
        /// Validates that the input types meet requirements before storing them.
        /// 
        /// Validates:
        /// - Object type must be assignable from UnityEngine.Object
        /// - Interface type must actually be an interface (not a class)
        /// - Logs clear error/warning messages if validation fails
        /// </summary>
        /// <param name="objectType">The object type (should be <see cref="UnityEngine.Object"/> or derived)</param>
        /// <param name="interfaceType">The interface type to enforce</param>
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

        /// <summary>
        /// Gets the object type stored in this Instance (e.g., typeof(Object) or other Object derivative).
        /// </summary>
        public Type ObjectType
        {
            get => objectType;
        }

        /// <summary>
        /// Gets the interface type stored in this Instance (e.g., IMyInterface or derived interface type).
        /// </summary>
        public Type InterfaceType
        {
            get => interfaceType;
        }
    }
}