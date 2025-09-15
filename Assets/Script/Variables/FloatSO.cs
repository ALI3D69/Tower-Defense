using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Float", menuName = "SO/Value/Float")]
[System.Serializable]
public class FloatSO : VariableSO<float>
{
    [Space]
    public float min = 0;
    public float max = 10;

    protected override void Saving()
    {
        PlayerPrefs.SetFloat(this.name, value);
    }

    protected override void Loading()
    {
        value = PlayerPrefs.GetFloat(this.name, defaultValue);
    }

    public float Add(float v)
    {
        value += v;
        Save();

        return value;
    }

    public float Sub(float v)
    {
        if (Have(v))
        {
            value -= v;
            Save();
        }

        return value;
    }

    private bool Have(float v)
    {
        return value >= v;
    }
}
