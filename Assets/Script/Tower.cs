using PrimeTween;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] PrefabsSO prefab;
    [SerializeField] string bulletPrefabName = "Bullet";
    [SerializeField] Transform firePoint;
    [SerializeField] Transform t;

    [Header("Settings:")]
    [SerializeField] int fireDamage = 50;
    [SerializeField] float fireDelay = 1;
    [SerializeField] TweenSettings<Vector3> scaleUp;

    [Header("Log:")]
    [SerializeField] List<Enemy> enemies;

    Bullet tempBullet;
    float fireTimer;

    bool isStarted;


    public void initialize()
    {
        isStarted = true;

        Tween.Scale(t, scaleUp);
    }

    public void AddEnemy(Enemy enemy)
    {
        enemies.Add(enemy);
    }

    public void RemoveEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);
    }

    void Update()
    {
        if (!isStarted)
            return;

        fireTimer += Time.deltaTime;

        if (enemies.Count <= 0)
            return;

        if (fireTimer >= fireDelay)
        {
            Fire();
            fireTimer = 0f;
        }
    }

    private void Fire()
    {
        tempBullet = prefab.GetPrefab(bulletPrefabName).Create(firePoint.position, Quaternion.identity).GetComponent<Bullet>();
        tempBullet.Initialize(GetEnemy(), fireDamage);
    }

    private Enemy GetEnemy()
    {
        // ToDo: Need better Design

        int index = 0;
        while (enemies.Count > 0 && index < enemies.Count)
        {
            if (enemies[index] == null)
                enemies.RemoveAt(index);
            else
                return enemies[index];

            index++;
        }

        return null;
    }
}
