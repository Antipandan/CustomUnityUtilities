using System;
using CustomUtility;

public interface IEventBindings<T>
{
    public event Action<T> OnEvent {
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

    public bool HasArgs
    {
        get
        {
            Delegate[] methods = EventArgsMethods?.GetInvocationList();
            if (methods == null) return false;
            return methods.Length > 0;
        }
    }

    public Type BindingType
    {
        get => typeof(T);
    }

    public void PublishOnEvent(T arg);
    
    public void PublishOnEventNoArgs();
}