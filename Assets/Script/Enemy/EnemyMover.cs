using System.IO;
using UnityEngine;
using UnityEngine.Splines;
using static UnityEngine.GraphicsBuffer;

public class EnemyMover : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] CharacterVariables cv;

    [Header("Settings:")]
    [SerializeField] float speed = 1;
    [SerializeField] Vector2 offset;
    [SerializeField] Vector2 offsetRandomMinMax;

    float pathLength;
    SplineContainer path;

    Vector3 tempPos;
    Vector3 tempTangent;
    Vector3 tempUp;
    Vector3 tempNormal;
    float moveSpeed;


    void Start()
    {
        path = LevelSettings.Instance.Path;

        pathLength = path.Spline.GetLength();

        offset.x = UnityEngine.Random.Range(offsetRandomMinMax.x, offsetRandomMinMax.y);
    }

    void Update()
    {
        if (!cv.isStarted.Value)
            return;

        if (cv.isEnded.Value)
            return;


        cv.pathPosPercent.Value += speed / pathLength * Time.deltaTime;
        if (cv.pathPosPercent.Value > 1f)
            cv.pathPosPercent.Value -= 1f;

        tempPos = path.EvaluatePosition(cv.pathPosPercent.Value);
        tempTangent = path.EvaluateTangent(cv.pathPosPercent.Value);

        tempUp = path.EvaluateUpVector(cv.pathPosPercent.Value);
        tempNormal = Vector3.Cross(tempTangent, tempUp).normalized;

        transform.position = tempPos + (tempNormal * offset.x) + (tempTangent.normalized * offset.y);
        if (tempTangent != Vector3.zero)
            transform.forward = tempTangent.normalized;
    }
}
