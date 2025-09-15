using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vector2S : MonoBehaviour
{
    [SerializeField] Vector2 value;

    public Action onValueChange;


    public Vector2 Value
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
