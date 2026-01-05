using UnityEngine;

public class ObjectBase : MonoBehaviour
{
    private float fallingSpeed;


    private void Update()
    {
        ObjectFall();
    }

    // Handles the Falling of the object
    private void ObjectFall()
    {
        fallingSpeed = ObjectSpeed.instance.baseSpeed;
        transform.Translate(transform.up * -fallingSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Sensor"))
        {
            ObjectPooler.Instance.Despawn(transform);
        }
    }
}
