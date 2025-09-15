using System.Collections.Generic;
using System;
using UnityEngine;

[Serializable]
public class GamePrefab 
{
    public string name;
    public bool usePool;
    public bool destroyAllInLevelChange;

    [SerializeField] string prefabName;

    List<GameObject> allObjects;
    List<GameObject> availableObjects;

    GameObject tempGO;

    public GameObject Create(Vector3 pos, Quaternion rot)
    {
        if (usePool == true && availableObjects != null && availableObjects.Count > 0)
        {
            if (availableObjects[0].activeSelf == false)
            {
                tempGO = availableObjects[0];
                availableObjects.Remove(tempGO);
                tempGO.transform.SetPositionAndRotation(pos, rot);
                tempGO.SetActive(true);
                return tempGO;
            }
        }

        tempGO = (GameObject)GameObject.Instantiate(Resources.Load(prefabName), pos, rot);
        tempGO.transform.SetPositionAndRotation(pos, rot);
        allObjects.Add(tempGO);
        return tempGO;
    }

    public GameObject Create(Transform parent)
    {
        tempGO = Create(parent.position, parent.rotation);
        tempGO.transform.SetParent(parent);
        return tempGO;
    }

    public void Destroy(GameObject go)
    {
        if (usePool == true)
        {
            go.SetActive(false);
            availableObjects.Add(go);
        }
        else
            GameObject.Destroy(go.gameObject);
    }

    public void ResetList(bool full)
    {
        if (full == true || destroyAllInLevelChange)
        {
            if (allObjects != null)
                foreach (var item in allObjects)
                    if (item != null)
                        GameObject.Destroy(item.gameObject);
            allObjects = new List<GameObject>();
            availableObjects = new List<GameObject>();
        }
        else
        {
            if (allObjects != null)
                foreach (var item in allObjects)
                    if (item != null)
                        Destroy(item);
        }
    }
}
