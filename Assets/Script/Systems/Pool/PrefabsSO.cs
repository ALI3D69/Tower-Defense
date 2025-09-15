using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Prefabs", menuName = "SO/Prefabs")]
public class PrefabsSO : ScriptableObject
{
    public List<GamePrefab> prefabs;

    Dictionary<string, GamePrefab> prefabsDic;


    public void ResetLists(bool fullReset)
    {
        foreach (var item in prefabs)
        {
            item.ResetList(fullReset);
        }
    }

    public GamePrefab GetPrefab(string prefabName)
    {
        if (prefabsDic == null)
            CreateDictionary();

        if (!prefabsDic.ContainsKey(prefabName))
            throw new Exception($"We don't have: \"{prefabName}\"");

        return prefabsDic[prefabName];
    }

    private void CreateDictionary()
    {
        prefabsDic = new Dictionary<string, GamePrefab>();
        foreach (var item in prefabs)
        {
            prefabsDic.Add(item.name, item);
        }
    }
}