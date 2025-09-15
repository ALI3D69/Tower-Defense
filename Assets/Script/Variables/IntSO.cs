using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Int", menuName = "SO/Value/Int")]
[System.Serializable]
public class IntSO : VariableSO<int>
{
    [Space]
    public int min = 0;
    public int max = 10;

    protected override void Saving()
    {
        PlayerPrefs.SetInt(this.name, value);
    }

    protected override void Loading()
    {
        value = PlayerPrefs.GetInt(this.name, defaultValue);
    }

    public int Add(int v)
    {
        value += v;
        Save();

        return value;
    }

    public int Sub(int v)
    {
        if (Have(v))
        {
            value -= v;
            Save();
        }

        return value;
    }

    private bool Have(int v)
    {
        return value >= v;
    }
}
