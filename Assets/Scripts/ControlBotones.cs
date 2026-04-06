using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestiona las acciones de los botones de los menús y el flujo de escenas.
/// Arquitectura: Este script actúa como un 'Bridge' entre la UI de Unity y el SceneManager.
/// </summary>
public class ControlBotones : MonoBehaviour
{
    /// <summary>
    /// Carga la escena del primer nivel.
    /// Tip: Es mejor usar una variable o un Enum si el nombre del nivel cambia a menudo.
    /// </summary>
    public void OnBotonJugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    /// <summary>
    /// Carga la escena de créditos.
    /// </summary>
    public void OnBotonCreditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    /// <summary>
    /// Carga el menú principal.
    /// </summary>
    public void OnBotonMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    /// <summary>
    /// Cierra la aplicación. 
    /// Nota: Solo funciona en builds ejecutables (.exe, .apk), no en el Editor de Unity.
    /// </summary>
    public void OnBotonSalir()
    {
        // Añadimos una directiva de preprocesamiento para que también funcione el botón salir en el editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}