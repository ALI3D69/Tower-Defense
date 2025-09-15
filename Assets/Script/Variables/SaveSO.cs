using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Save", menuName = "SO/Save")]
public class SaveSO : ScriptableObject
{
    [Header("Game Data")]
    [SerializeField] List<ScriptableObject> variables;

    private const string lunchGameNumber = "Lunch Game Number";


    public void Initialize()
    {
        CheckFirstTime();

        LoadData();
    }

    public void CheckFirstTime()
    {
        if (PlayerPrefs.GetInt(lunchGameNumber, 0) == 0)
            ResetSave();

        PlayerPrefs.SetInt(lunchGameNumber, PlayerPrefs.GetInt(lunchGameNumber, 0) + 1);
    }

    public void ResetGame()
    {
        PlayerPrefs.DeleteAll();

        Initialize();
    }

    private void LoadData()
    {
        foreach (var item in variables)
            ((IVariableSO)item).Load();
    }


    [ContextMenu("Reset Saves")]
    private void ResetSave()
    {
        PlayerPrefs.DeleteAll();

        foreach (var item in variables)
            ((IVariableSO)item).Reset();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        foreach (var item in variables)
            if (!(item is IVariableSO))
                Debug.LogError($"{item} is not IVariableSO", item);
    }
#endif
}
