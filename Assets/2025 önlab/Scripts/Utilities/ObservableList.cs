using System;
using System.Collections.Generic;
using UnityEngine;

public class ObservableList<T> : List<T>
{
    public event UnityEngine.Events.UnityAction Changed;
    
    public void RemoveAllListeners()
    {
        Changed = null;
    }

    public new void Add(T item)
    {
        base.Add(item);
        Changed?.Invoke();
    }

    public new bool Remove(T item)
    {
        var result = base.Remove(item);
        if (result) Changed?.Invoke();
        return result;
    }

    public new void Clear()
    {
        base.Clear();
        Changed?.Invoke();
    }

    public new void Insert(int index, T item)
    {
        base.Insert(index, item);
        Changed?.Invoke();
    }
}