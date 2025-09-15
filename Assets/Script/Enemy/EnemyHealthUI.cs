using System;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(5)]
public class EnemyHealthUI : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;
    [SerializeField] Slider slider;


    private void Awake()
    {
        cv.health.onValueChange += healthChanged;
    }

    private void Start()
    {
        slider.maxValue = cv.health.Value;
        slider.value = cv.health.Value;
    }

    private void healthChanged(int oldV, int newV)
    {
        slider.value = newV;
    }
}
