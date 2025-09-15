using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "String", menuName = "SO/Value/String")]
[System.Serializable]
public class StringSO : VariableSO<string>
{

    protected override void Saving()
    {
        PlayerPrefs.SetString(this.name, value);
    }

    protected override void Loading()
    {
        value = PlayerPrefs.GetString(this.name, defaultValue);
    }
}
