using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetectTower : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;
    [SerializeField] Enemy me;
    [SerializeField] string towerTag = "Tower";

    Tower tempTower;
    List<Tower> towers = new List<Tower>();


    private void Awake()
    {
        cv.health.onValueChange += healthChanged;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(towerTag))
            return;

        tempTower = other.GetComponent<Tower>();
        tempTower.AddEnemy(me);
        towers.Add(tempTower);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(towerTag))
            return;

        towers.Remove(tempTower);
        other.GetComponent<Tower>().RemoveEnemy(me);
    }

    private void healthChanged(int oldV, int newV)
    {
        if (cv.health.Value <= 0)
            RemoveFromAllTowers();
    }

    private void RemoveFromAllTowers()
    {
        foreach (Tower tower in towers)
            tower.RemoveEnemy(me);
    }
}
