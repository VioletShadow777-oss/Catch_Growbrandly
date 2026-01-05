using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public static ObjectSpawner Instance;

    public Transform[] fallingObjects;
    [Space] 
    private float randXPosition;

    private Vector3 objectPos;
    private int index;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        
    }

    public IEnumerator SpawningCoroutine()
    {
        while (GameManager.instance.isGameOver == false &&
               GameManager.instance. isGameStarted == true)
        {
            // Random Number Generation
            index = Random.Range(0, 101);

            // Defining Position
            RandPos();

            // Object Selection
            ObjectSelection();

            yield return new WaitForSeconds(1);
        }
        

    }


    // Generating Random X position
    private void RandPos()
    {
        randXPosition = Random.Range(-7.7f, 7.7f);
        objectPos = new Vector3(randXPosition, 7f, 0f);
    }

    // Object Selection
    private void ObjectSelection()
    {
        if (index >= 0 && index < 10)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[0], objectPos, Quaternion.identity);
        }
        else if (index >= 10 && index < 20)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[1], objectPos, Quaternion.identity);
        }
        else if (index >= 20 && index < 30)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[2], objectPos, Quaternion.identity);
        }
        else if (index >= 30 && index < 40)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[3], objectPos, Quaternion.identity);
        }
        else if (index >= 40 && index < 50)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[4], objectPos, Quaternion.identity);
        }
        else if (index >= 50 && index < 60)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[5], objectPos, Quaternion.identity);
        }
        else if (index >= 60 && index < 70)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[6], objectPos, Quaternion.identity);
        }
        else if (index >= 70 && index < 80)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[7], objectPos, Quaternion.identity);
        }
        else if (index >= 80 && index < 90)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[8], objectPos, Quaternion.identity);
        }
        else if (index >= 90 && index < 100)
        {
            ObjectPooler.Instance.Spawn(fallingObjects[9], objectPos, Quaternion.identity);
        }
    }
}
