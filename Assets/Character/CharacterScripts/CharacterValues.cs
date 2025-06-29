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

    [SerializeField]
    private int maximumSourcePoints;
    public int MaximumSourcePoints => maximumSourcePoints;

    private int currentSourcePoints;
    public int CurrentSourcePoints => currentSourcePoints;

    private void Awake()
    {
        currentSourcePoints = maximumSourcePoints;
    }

    public bool SpendSourcePoints(int sourcePoints)
    {        
        int newSourceAmount = currentSourcePoints - sourcePoints;
        if (newSourceAmount >= 0)
        {
            currentSourcePoints = newSourceAmount;
            Debug.Log("Source points: " + currentSourcePoints);
            return true;
        }
        return false;
    }
}
