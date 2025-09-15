using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class VariableSO<T>: ScriptableObject, IVariableSO
{
    [SerializeField] protected T value;
    public T Value
    {
        get
        {
            return value;
        }
        set
        {
            T oldValue = this.value;
            this.value = value;
            Save();
            ValueChanged(oldValue, this.value);
        }
    }

    [SerializeField] protected T defaultValue;

    [Space]

    [SerializeField] bool shouldReset = true;
    [SerializeField] bool shouldSave = true;
    [SerializeField] bool shouldLoad = true;

    public Action<T, T> onValueChange;


    public void Save()
    {
        if (shouldSave)
            Saving();
    }

    protected abstract void Saving();

    public void Load()
    {
        if (shouldLoad)
            Loading();
    }

    protected abstract void Loading();

    [ContextMenu("Set Default")]
    public void SetDefault()
    {
        value = defaultValue;

        Save();
    }

    [ContextMenu("Reset")]
    public void Reset()
    {
        if (!shouldReset)
            return;

        PlayerPrefs.DeleteKey(this.name);

        //SetDefault();
    }

    public virtual void ValueChanged(T oldValue, T newValue)
    {
        onValueChange?.Invoke(oldValue, newValue);
    }
}
