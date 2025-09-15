using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IVariableSO
{
    public void Save();

    public void Load();

    public void SetDefault();

    public void Reset();
}
