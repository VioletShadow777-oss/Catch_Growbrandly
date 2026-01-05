using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background_Speed_looping : MonoBehaviour
{
    Material mat;
    float distance;
    [Range(0f, 0.5f)]
    public float speed = 0.2f;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        distance += Time.deltaTime * speed;

        // Use the Modulo operator to wrap the distance value back to 0 
        // the moment it hits or exceeds 1.0. 
        // Example: if distance is 1.2, new distance becomes 0.2
        // This keeps the distance variable perpetually between 0.0 and < 1.0.
        distance = distance % 1f;

        mat.SetTextureOffset("_MainTex", Vector2.right * distance);
    }

}
