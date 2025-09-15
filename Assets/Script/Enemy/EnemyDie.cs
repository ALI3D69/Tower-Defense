using System;
using UnityEngine;

public class EnemyDie : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;
    [SerializeField] Transform centerT;
    [SerializeField] PrefabsSO prefab;

    [Header("Settings:")]
    [SerializeField] string dieParticleName = "Die Particle";


    private void Awake()
    {
        cv.health.onValueChange += healthChanged;
    }

    private void healthChanged(int oldV, int newV)
    {
        if (cv.health.Value <= 0)
            Die(true);
    }

    public void Die(bool playParticle)
    {
        cv.isEnded.Value = true;

        if (playParticle)
            prefab.GetPrefab(dieParticleName).Create(centerT.position, Quaternion.identity);

        Destroy(this.gameObject);
    }
}
