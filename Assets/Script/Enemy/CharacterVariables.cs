using UnityEngine;

public class CharacterVariables : MonoBehaviour
{
    public Variable<bool> isStarted;
    public Variable<bool> isEnded;

    public Variable<int> health;
    public Variable<float> pathPosPercent;
}
