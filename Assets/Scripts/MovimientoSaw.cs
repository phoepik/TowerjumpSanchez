using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SawMovement : MonoBehaviour
{
    public float distancia = 5f;
    public float velocidad = 2f;
    private Vector3 posInicial;
    void Start() 
    { 
        posInicial = transform.position; 
    }
    void Update()
    {
        float x = Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = new Vector3(posInicial.x + x, posInicial.y, posInicial.z);
    }
}
