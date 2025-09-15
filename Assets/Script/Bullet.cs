using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] Transform t;
    [SerializeField] PrefabsSO prefab;
    [SerializeField] string bulletPrefabName = "Bullet";

    [Header("Settings:")]
    [SerializeField] float speed = 3;
    [SerializeField] float minDistanceMagnitude = 1;

    Enemy targetEnemy;
    int damage;

    Vector3 direction;


    public void Initialize(Enemy enemy, int fireDamage)
    {
        targetEnemy = enemy;
        damage = fireDamage;
    }

    void Update()
    {
        if (targetEnemy == null)
        {
            MyDestroy();
            return;
        }

        direction = targetEnemy.T.position - t.position;

        t.position += speed * Time.deltaTime * direction.normalized;

        if (direction.sqrMagnitude < minDistanceMagnitude)
            HitTarget();
    }

    private void HitTarget()
    {
        targetEnemy.GetComponent<EnemyHealth>().GetDamage(damage);

        MyDestroy();
    }

    private void MyDestroy()
    {
        prefab.GetPrefab(bulletPrefabName).Destroy(this.gameObject);
    }
}
