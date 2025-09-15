using System;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    [SerializeField] SaveSO save;
    [SerializeField] PrefabsSO prefab;
    [SerializeField] BoolSO isInCreateTowerMode;



    private void Awake()
    {
        Instance = this;

        ResetVariables();
    }

    private void ResetVariables()
    {
        prefab.ResetLists(true);
        save.Initialize();
        isInCreateTowerMode.Value = false;
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
