using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoCamara : MonoBehaviour
{

    public float velocidad = 1.2f;

    void Update()
    {
        Vector3 pos = transform.position;
        pos.y += velocidad * Time.deltaTime;
        transform.position = pos;
    }
}
