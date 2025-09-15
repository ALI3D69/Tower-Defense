using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;

    [Header("Settings:")]
    [SerializeField] int startHealth = 100;


    void Start()
    {
        cv.health.Value = startHealth;
    }

    public void GetDamage(int damage)
    {
        cv.health.Value -= damage;
    }
}
