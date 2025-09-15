using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Variable<T> 
{
    [SerializeField] T value;
    [SerializeField] T defaultValue;

    public bool Initialized;
    public Action<T, T> onValueChange; 


    public T Value
    {
        get
        {
            return value;
        }
        set
        {
            Initialized = true;
            T oldValue = this.value;
            this.value = value;
            ValueChanged(oldValue, this.value);
        }
    }

    public T DefaultValue
    {
        get
        {
            return defaultValue;
        }
        set
        {
            defaultValue = value;
        }
    }

    public virtual void ValueChanged(T oldValue, T newValue)
    {
        onValueChange?.Invoke(oldValue, newValue);
    }

    public void SetToDefault(bool callChange)
    {
        if (callChange)
            ValueChanged(value, defaultValue);
        value = defaultValue;

    }
}
