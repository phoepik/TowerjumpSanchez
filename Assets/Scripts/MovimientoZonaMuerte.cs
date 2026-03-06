using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoZonaMuerte : MonoBehaviour
{
    // Start is called before the first frame update
    public float velocidad = 1.2f;

    void Update()
    {
        Vector3 pos = transform.position;
        pos.y += velocidad * Time.deltaTime;
        transform.position = pos;
    }
}
