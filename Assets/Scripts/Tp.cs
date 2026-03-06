using UnityEngine;

public class Tp : MonoBehaviour
{
    public Transform tp2;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.position = tp2.position;
        }
    }
}