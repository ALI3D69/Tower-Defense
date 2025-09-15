using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class ParticleDie : MonoBehaviour
{
    [SerializeField] PrefabsSO prefab;
    [SerializeField] GameObject objectToDisable;
    [SerializeField] string PrefabName;


    private void OnParticleSystemStopped()
    {
        prefab.GetPrefab(PrefabName).Destroy(objectToDisable);
    }
}
