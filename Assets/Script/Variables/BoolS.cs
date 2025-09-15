using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BoolS : MonoBehaviour
{
    [SerializeField] bool value;

    public Action<bool> onValueChange;


    public bool Value
    {
        get
        {
            return value;
        }
        set
        {
            bool temp = this.value;
            this.value = value;
            ValueChanged(temp != this.value);
        }
    }

    public virtual void ValueChanged(bool v)
    {
        onValueChange?.Invoke(v);
    }
}
