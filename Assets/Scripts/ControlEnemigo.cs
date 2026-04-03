using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlEnemigo : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 2f;
    public bool giro;

    private Vector3 siguientePosicion;
    private SpriteRenderer sprite;
    private float posicionXAnterior;

    // Start is called before the first frame update
    void Start()
    {
        siguientePosicion = puntoB.position;
        sprite = GetComponent<SpriteRenderer>();
        posicionXAnterior = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        MoverEnemigo();
        if (giro) FlipEnemigo();
    }

    private void FlipEnemigo()
    {
        //if (posicionXAnterior < transform.position.x) sprite.flipX = true;
        //else sprite.flipX = false;

        sprite.flipX = (posicionXAnterior < transform.position.x) ? true : false;
        posicionXAnterior = transform.position.x;
    }

    private void MoverEnemigo()
    {
        transform.position = Vector3.MoveTowards(transform.position, siguientePosicion, velocidad * Time.deltaTime);
        if (transform.position == siguientePosicion)
        {
            siguientePosicion = (siguientePosicion == puntoA.position) ? puntoB.position : puntoA.position;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //collision.gameObject.GetComponent<ControlJugador>().FinJuego();
            collision.gameObject.GetComponent<ControlJugador>().QuitarVida();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //collision.gameObject.GetComponent<ControlJugador>().FinJuego();
            collision.gameObject.GetComponent<ControlJugador>().QuitarVida();
        }
    }
}
