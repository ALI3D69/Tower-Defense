using System;
using UnityEngine;

public class EnemyHitCastle : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;
    [SerializeField] EnemyDie die;

    [Header("Settings:")]
    [SerializeField] float reachPercent = 0.99f;
    [SerializeField] int damage = 10;


    private void Awake()
    {
        cv.pathPosPercent.onValueChange += OnPercentChange;
    }

    private void OnPercentChange(float oldV, float newV)
    {
        if (newV > reachPercent)
            HitCastleAndDestroy();
    }

    private void HitCastleAndDestroy()
    {
        // ToDo: Hit Castle
        die.Die(false);
    }
}
