using UnityEngine;
using UnityEngine.Events;

public class ObservableValue<T>
{
    private T _value;
    public event UnityAction<T> Changed;

    public T Value
    {
        get => _value;
        set
        {
            if (!Equals(_value, value))
            {
                _value = value;
                Changed?.Invoke(_value);
            }
        }
    }

    public ObservableValue() { }

    public ObservableValue(T initialValue)
    {
        _value = initialValue;
    }

    public void RemoveAllListeners()
    {
        Changed = null;
    }
}