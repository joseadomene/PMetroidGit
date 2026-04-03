using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [Header("Valor")]
    public int cantidad;
    [Header("Efectos de Sonido")]
    public AudioClip powerUpSfx;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<AudioSource>().PlayOneShot(powerUpSfx);
            collision.gameObject.GetComponent<ControlJugador>().IncrementarPuntos(cantidad);
            Destroy(gameObject);
        }
    }
}
