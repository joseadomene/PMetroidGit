using UnityEngine;

/// <summary>
/// Gestiona la patrulla de un enemigo entre dos puntos y el daño al jugador.
/// Arquitectura: Basado en puntos de referencia (Waypoints).
/// </summary>
public class ControlEnemigo : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 2f;
    public bool giro;

    private Vector3 siguientePosicion;
    private SpriteRenderer sprite;
    private float posicionXAnterior;

    void Start()
    {
        // Inicializamos el destino y las referencias
        siguientePosicion = puntoB.position;
        sprite = GetComponent<SpriteRenderer>();
        posicionXAnterior = transform.position.x;
    }

    void Update()
    {
        MoverEnemigo();
        if (giro) FlipEnemigo();
    }

    /// <summary>
    /// Voltea el sprite según la dirección del movimiento.
    /// Mantenimiento: Usa un operador ternario para mayor limpieza.
    /// </summary>
    private void FlipEnemigo()
    {
        // Comparamos posición actual con la del frame anterior para saber la dirección
        sprite.flipX = (posicionXAnterior < transform.position.x);
        posicionXAnterior = transform.position.x;
    }

    /// <summary>
    /// Mueve el enemigo hacia el punto objetivo y cambia de punto al llegar.
    /// </summary>
    private void MoverEnemigo()
    {
        transform.position = Vector3.MoveTowards(transform.position, siguientePosicion, velocidad * Time.deltaTime);

        // Verificamos si ha llegado al punto (usando distancia es más seguro que ==)
        if (Vector3.Distance(transform.position, siguientePosicion) < 0.1f)
        {
            siguientePosicion = (siguientePosicion == puntoA.position) ? puntoB.position : puntoA.position;
        }
    }

    /// <summary>
    /// Detecta colisión física con el jugador.
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GestionarDano(collision.gameObject);
    }

    /// <summary>
    /// Detecta colisión tipo disparador (trigger) con el jugador.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GestionarDano(collision.gameObject);
    }

    /// <summary>
    /// Centraliza la lógica de daño para no repetir código en Collision y Trigger.
    /// Arquitectura: DRY (Don't Repeat Yourself).
    /// </summary>
    private void GestionarDano(GameObject objetoChocado)
    {
        if (objetoChocado.CompareTag("Player"))
        {
            // Intentamos obtener el componente de forma segura
            ControlJugador jugador = objetoChocado.GetComponent<ControlJugador>();
            if (jugador != null)
            {
                jugador.QuitarVida();
            }
        }
    }
}
