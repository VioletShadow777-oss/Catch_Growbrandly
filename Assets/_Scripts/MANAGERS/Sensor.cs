using UnityEngine;

public class Sensor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Object"))
        {
            GameManager.instance.HealthDecrease();
        }
    }
}
