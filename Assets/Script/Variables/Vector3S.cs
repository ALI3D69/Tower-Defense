using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vector3S : MonoBehaviour
{
    [SerializeField] Vector3 value;

    public Action onValueChange;


    public Vector3 Value
    {
        get
        {
            return value;
        }
        set
        {
            this.value = value;
            ValueChanged();
        }
    }

    public virtual void ValueChanged()
    {
        onValueChange?.Invoke();
    }
}
