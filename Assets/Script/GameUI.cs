using System;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] Image createButtonImg;
    [SerializeField] BoolSO isInCreateTowerMode;


    void Awake()
    {
        isInCreateTowerMode.onValueChange += ChangeCreateTower;

        SetCreateButtonColor();
    }

    private void SetCreateButtonColor()
    {
        createButtonImg.color = isInCreateTowerMode.Value ? Color.green : Color.white;
    }

    private void ChangeCreateTower(bool oldV, bool newV)
    {
        SetCreateButtonColor();
    }

    public void ClickOnCreateButton()
    {
        isInCreateTowerMode.Value = !isInCreateTowerMode.Value;
    }
}
