using System;
using UnityEngine;
using UnityEngine.EventSystems;


public class TowerPlace : MonoBehaviour, IPointerClickHandler
{
    [Header("References:")]
    [SerializeField] Transform t;
    [SerializeField] PrefabsSO prefab;
    [SerializeField] BoolSO isInCreateTowerMode;

    [Header("Settings:")]
    [SerializeField] string towerPrefabName = "Tower";

    Tower tempTower;



    public void OnPointerClick(PointerEventData eventData)
    {
        if (isInCreateTowerMode.Value)
            CreateATowerHere();
    }

    private void CreateATowerHere()
    {
        tempTower = prefab.GetPrefab(towerPrefabName).Create(t.position, GetRandomRot()).GetComponent<Tower>();
        tempTower.initialize();

        isInCreateTowerMode.Value = false;

        Destroy(this.gameObject);
    }

    private Quaternion GetRandomRot()
    {
        return Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);
    }
}
