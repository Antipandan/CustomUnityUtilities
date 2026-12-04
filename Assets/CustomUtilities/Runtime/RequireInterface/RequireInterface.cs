using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomUtility
{
    [Serializable]

    public class RequireInterface<TInterface, TObject> where TObject : Object where TInterface : class
    {
        // dont change name!!!
        [SerializeField, HideInInspector] private TObject underlyingValue;

        public TInterface Value
        {
            get => underlyingValue switch
            {
                null => null,
                TInterface @interface => @interface,
                _ => throw new InvalidOperationException(
                    $"{underlyingValue} needs to implement interface {nameof(TInterface)}.")
            };
            set => underlyingValue = value switch
            {
                null => null,
                TObject newValue => newValue,
                _ => throw new ArgumentException($"{value} needs to be of type {typeof(TObject)}.", string.Empty)
            };
        }

        public TObject UnderlyingValue
        {
            get => underlyingValue;
        }

        public RequireInterface()
        {
        }

        public RequireInterface(TObject target) => underlyingValue = target;

        public RequireInterface(TInterface @interface) => underlyingValue = @interface as TObject;


    }

    [Serializable]
    public class RequireInterface<TInterface> : RequireInterface<TInterface, Object> where TInterface : class
    {
    }
}