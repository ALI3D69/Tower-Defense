using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;
    [SerializeField] Transform t;
    public Transform T { get => t; }


    void Start()
    {
        cv.isStarted.Value = true;
    }
}
