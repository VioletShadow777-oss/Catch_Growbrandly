using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class ObjectSpeed : MonoBehaviour
{
    public static ObjectSpeed instance;


    public float baseSpeed;

    public float maxSpeed;
    [Space]
    public float speedIncreamentAmount;
    public float speedIncreamentInterval;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        StartCoroutine(ObjectSpeedIncrease());
    }
    // This Coroutine Will be called from game manager script
    public IEnumerator ObjectSpeedIncrease()
    {
        while (baseSpeed < maxSpeed)
        {
            yield return new WaitForSeconds(speedIncreamentInterval);
            baseSpeed += speedIncreamentAmount;
        }
    }
}
