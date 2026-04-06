using UnityEngine;

/// <summary>
/// Gestiona la lógica inicial del Menú Principal.
/// Arquitectura: Se encarga de configurar el estado del juego al arrancar.
/// </summary>
public class ControlMenu : MonoBehaviour
{
    void Start()
    {
        // Aseguramos que el tiempo del juego esté activo 
        // (por si venimos de una pausa o una escena donde se detuvo).
        Time.timeScale = 1f;

        // Opcional: Desbloquear el cursor si el juego es para PC
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}