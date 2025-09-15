using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FloatS : MonoBehaviour
{
    [SerializeField] float value;

    public Action<float> onValueChange;


    public float Value
    {
        get
        {
            return value;
        }
        set
        {
            float temp = this.value;
            this.value = value;
            ValueChanged(temp - this.value);
        }
    }

    public virtual void ValueChanged(float v)
    {
        onValueChange?.Invoke(v);
    }
}
