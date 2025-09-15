using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class LevelSettings : MonoBehaviour
{
    public static LevelSettings Instance;

    [Header("References:")]
    [SerializeField] SplineContainer path;
    public SplineContainer Path { get => path; }
    [SerializeField] BoolSO isInCreateTowerMode;
    [SerializeField] List<TowerPlace> places;

    [Header("Create Enemies:")]
    [SerializeField] Transform enemySpownPoint;
    [SerializeField] PrefabsSO prefab;
    [SerializeField] List<string> enemyPrefabsName;
    [SerializeField] Vector2 creteEnemyMinMaxDelay = new Vector2(0.2f, 1);

    float nextCreateTime;


    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    private void Start()
    {
        InitialTowerPlaces();

        nextCreateTime = Time.time + 3; //first Enemy Time
    }

    private void InitialTowerPlaces()
    {
        isInCreateTowerMode.onValueChange += ChangeCreateTower;

        foreach (var place in places)
            place.gameObject.SetActive(false);
    }

    private void ChangeCreateTower(bool oldV, bool newV)
    {
        foreach (var place in places)
            if (place != null)
                place.gameObject.SetActive(newV);
    }

    private void Update()
    {
        CheckCreateEnemy();
    }

    private void CheckCreateEnemy()
    {
        if (Time.time > nextCreateTime)
        {
            CreateEnemy();
            nextCreateTime = Time.time + UnityEngine.Random.Range(creteEnemyMinMaxDelay.x, creteEnemyMinMaxDelay.y);
        }
    }

    private void CreateEnemy()
    {
        prefab.GetPrefab(GetEnemyName()).Create(enemySpownPoint.position, Quaternion.identity);
    }

    private string GetEnemyName()
    {
        return enemyPrefabsName[UnityEngine.Random.Range(0, enemyPrefabsName.Count)];
    }
}
