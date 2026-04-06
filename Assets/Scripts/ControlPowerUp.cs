using UnityEngine;

/// <summary>
/// Gestiona la recogida de objetos por parte del jugador.
/// Arquitectura: Actúa como un disparador (Trigger) que comunica datos al jugador.
/// </summary>
public class ControlPowerUp : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Puntos que otorga este objeto al recogerlo")]
    public int cantidad = 10;

    [Header("Efectos de Sonido")]
    public AudioClip powerUpSfx;

    /// <summary>
    /// Detecta cuando el jugador entra en el área del objeto.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos si es el jugador mediante el Tag
        if (collision.CompareTag("Player"))
        {
            // Buscamos el componente AudioSource del jugador para reproducir el sonido
            // Esto permite que el sonido suene aunque el PowerUp se destruya al instante
            AudioSource playerAudio = collision.gameObject.GetComponent<AudioSource>();
            if (playerAudio != null && powerUpSfx != null)
            {
                playerAudio.PlayOneShot(powerUpSfx);
            }

            // Accedemos al script del jugador para subir la puntuación
            ControlJugador jugador = collision.gameObject.GetComponent<ControlJugador>();
            if (jugador != null)
            {
                jugador.IncrementarPuntos(cantidad);
            }

            // Eliminamos el objeto de la escena
            Destroy(gameObject);
        }
    }
}
