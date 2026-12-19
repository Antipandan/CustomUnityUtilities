using System;
using CustomUtility;

namespace CustomUtility.Events
{
    public interface IEventBindings<T>
    {
        public event Action<T> OnEvent 
        {
            add
            {
                ErrorHandling.PreventEnteringPlayMode($"{nameof(OnEventNoArgs)} property" +
                                                      $" has not been implemented. It needs to be implemented!");
                throw new NotImplementedException();
            }
            remove
            {
                ErrorHandling.PreventEnteringPlayMode($"{nameof(OnEventNoArgs)} property" +
                                                      $" has not been implemented. It needs to be implemented!");
                throw new NotImplementedException();
            } 
        }
        public event Action OnEventNoArgs
        {
            add
            {
                ErrorHandling.PreventEnteringPlayMode($"{nameof(OnEventNoArgs)} property" +
                                                      $" has not been implemented. It needs to be implemented!");
                throw new NotImplementedException();
            }
            remove
            {
                ErrorHandling.PreventEnteringPlayMode($"{nameof(OnEventNoArgs)} property" +
                                                      $" has not been implemented. It needs to be implemented!");
                throw new NotImplementedException();
            }
        }

        public Action OnEventNoArgsMethods
        {
            get;
        }

        public Action<T> EventArgsMethods
        {
            get;
        }

        /// <summary>
        /// Does the Event containing delegates of type <see cref="Action{T}"/>> have any subscribed methods?
        /// </summary>
        public bool HasArgs
        {
            get
            {
                Delegate[] methods = EventArgsMethods?.GetInvocationList();
                if (methods == null) return false;
                return methods.Length > 0;
            }
        }

        /// <summary>
        /// Does the Event containing delegates of type <see cref="Action"/>> have any subscribed methods?
        /// </summary>
        public bool HasArgsNoArgs
        {
            get
            {
                Delegate[] methods = OnEventNoArgsMethods?.GetInvocationList();
                if (methods == null) return false;
                return methods.Length > 0;
            }
        }

        /// <summary>
        /// What type is the BindingType of? Gets the compile time Type
        /// </summary>
        public Type BindingType
        {
            get => typeof(T);
        }

        public void PublishOnEvent(T arg);
        
        public void PublishOnEventNoArgs();
    }
}
