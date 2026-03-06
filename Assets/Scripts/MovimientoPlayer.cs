using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Velocidad;
    public float FuerzaSalto;
    public Vector2 tamannoBox;
    public float distanciaBox;
    public LayerMask capaSuelo;


    Rigidbody2D cuerpo;
    SpriteRenderer sprite;
    Animator animacion;
    float move = 0f;
    bool salto = false;

    public GameControler gameControler;
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        cuerpo = GetComponent<Rigidbody2D>();
        animacion = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && tocaSuelo())
        {
            salto = true;
        }
        Flip();
        AnimUpdate();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("fruta1"))
        {
            Destroy(collision.gameObject);
            gameControler.ObtenerPuntos(5);
        }
        if (collision.CompareTag("fruta2"))
        {
            Destroy(collision.gameObject);
            gameControler.ObtenerPuntos(20);
        }
        if (collision.CompareTag("victoria"))
        {
            gameControler.GameWon();
        }

        if (collision.CompareTag("muerte"))
        {
            gameControler.GameOver();
        }

    }

    void FixedUpdate()
    {
        cuerpo.velocity = new Vector2(move * Velocidad, cuerpo.velocity.y);
        if (salto)
        {
            cuerpo.AddForce(FuerzaSalto * Vector2.up);
            salto = false;
        }

    }

    void AnimUpdate()
    {
        if (move != 0)
        {
            animacion.SetBool("Moving", true);
        }
        else
        {
            animacion.SetBool("Moving", false);
        }

        if (salto)
        {
            animacion.SetBool("Jumping", true);
        }
        else if (animacion.GetBool("Jumping") && tocaSuelo())
        {
            animacion.SetBool("Jumping", false);
        }
    }

    void Flip()
    {
        if (move < 0)
        {
            sprite.flipX = true;
        }
        if (move > 0)
        {
            sprite.flipX = false;
        }
    }

    public bool tocaSuelo()
    {
        if (Physics2D.BoxCast(transform.position, tamannoBox, 0,
        -transform.up, distanciaBox, capaSuelo))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void OnDrawGizmos()
    {
        if (tocaSuelo())
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position - Vector3.up * distanciaBox,
                tamannoBox);
        }
        else
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(transform.position - Vector3.up * distanciaBox,
                tamannoBox);
        }
    }

}
