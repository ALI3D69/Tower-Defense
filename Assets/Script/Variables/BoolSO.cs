using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Bool", menuName = "SO/Value/Bool")]
[System.Serializable]
public class BoolSO : VariableSO<bool>
{
    protected override void Saving()
    {
        PlayerPrefs.SetInt(this.name, value ? 1 : 0);
    }

    protected override void Loading()
    {
        value = PlayerPrefs.GetInt(this.name, defaultValue ? 1 : 0) == 1;
    }
}
