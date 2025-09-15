using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntS : MonoBehaviour
{
    [SerializeField] int value;

    public Action<int> onValueChange;


    public int Value
    {
        get
        {
            return value;
        }
        set
        {
            int temp = this.value;
            this.value = value;
            ValueChanged(temp - this.value);
        }
    }

    public virtual void ValueChanged(int v)
    {
        onValueChange?.Invoke(v);
    }
}
