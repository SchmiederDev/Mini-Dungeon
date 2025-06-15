using UnityEngine;

public class CharacterValues : MonoBehaviour
{
    [SerializeField]
    private float walkingSpeed;
    public float WalkingSpeed => walkingSpeed;

    [SerializeField]
    private float walkingAngularSpeed;
    public float WalkingAngularSpeed => walkingAngularSpeed;

    [SerializeField]
    private float walkingAcceleration;
    public float WalkingAcceleration => walkingAcceleration;

    [SerializeField]
    private float runningSpeed;
    public float RunningSpeed => runningSpeed;

    [SerializeField]
    private float runningAcceleration;
    public float RunningAcceleration => runningAcceleration;

    [SerializeField]
    private float runningAngularSpeed;
    public float RunningAngularSpeed => runningAngularSpeed;
}
