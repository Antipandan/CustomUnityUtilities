using System;

namespace CustomUtility.Events
{
    public class EventBinding<T> : IEventBindings<T>
    {
        private event Action<T> onEvent;
        private event Action onEventNoArgs;
        
        event Action<T> IEventBindings<T>.OnEvent { add => onEvent += value; remove => onEvent -= value; }
        event Action IEventBindings<T>.OnEventNoArgs { add => onEventNoArgs += value; remove => onEventNoArgs -= value; }
        
        /// <summary>
        /// Get Action delegate describing all methods that have been subscribed to the event binding
        /// </summary>
        public Action OnEventNoArgsMethods { get => onEventNoArgs;}
        
        /// <summary>
        /// Get Action delegate describing all methods that have been subscribed to the event binding
        /// </summary>
        public Action<T> EventArgsMethods { get => onEvent; }

        public EventBinding(Action<T> @event)
        {
            this.onEvent = @event;
        }

        public EventBinding(Action @event)
        {
            this.onEventNoArgs = @event;
        }

        public EventBinding(Action eventNoArgs, Action<T> @event)
        {
            this.onEvent = @event;
            this.onEventNoArgs = eventNoArgs;
        }

        /// <summary>
        /// Remove one delegate from the binding
        /// </summary>
        /// <param name="delegate">Delegate to remove</param>
        public void RemoveDelegate(Action<T> @delegate)
        {
            onEvent -= @delegate;
        }

        /// <summary>
        /// Adds delegate to an eventbinding. Ensures that the added delegate is the only one in the binding
        /// </summary>
        /// <param name="delegate">Delegate to add</param>
        /// <param name="ensureSingletonDelegate">Should the method ensure that only a single reference to the
        /// given delegate exists in the binding? Per default this is set to true</param>
        public void AddDelegate(Action<T> @delegate, bool ensureSingletonDelegate = true)
        {
            if (ensureSingletonDelegate) RemoveDelegate(@delegate);
            onEvent += @delegate;
        }

        /// <summary>
        /// Remove one delegate from the binding
        /// </summary>
        /// <param name="delegate">Delegate to remove</param>
        public void RemoveDelegate(Action @delegate)
        {
            onEventNoArgs -= @delegate;
        }

        /// <summary>
        /// Adds delegate to an eventbinding. Ensures that the added delegate is the only one in the binding
        /// </summary>
        /// <param name="delegate">Delegate to add</param>
        /// <param name="ensureSingletonDelegate">Should the method ensure that only a single reference to the
        /// given delegate exists in the binding? Per default this is set to true</param>
        public void AddDelegateNoArgs(Action @delegate, bool ensureSingletonDelegate = true)
        {
            if (ensureSingletonDelegate) RemoveDelegate(@delegate);
            onEventNoArgs += @delegate;
        }

        /// <summary>
        /// Execute / publish the delegates stored in the binding. Will only publish the events with no parameters
        /// </summary>
        public void PublishOnEventNoArgs()
        {
            onEventNoArgs?.Invoke();
        }

        /// <summary>
        /// Execute / publish the delegates stored in the binding. Will only publish the events with parameters
        /// </summary>
        /// <param name="arg">Parameter to send into callback method / function</param>
        public void PublishOnEvent(T arg)
        {
            onEvent?.Invoke(arg);
        }
    }
}
