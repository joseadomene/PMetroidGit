using UnityEngine;

/// <summary>
/// Gestiona los datos persistentes entre escenas (puntuación y estado de victoria).
/// Arquitectura: Utiliza el patrón Singleton para asegurar que solo exista una instancia.
/// </summary>
public class ControlDatosJuego : MonoBehaviour
{
    private int puntuacion;
    private bool ganado;

    // Propiedades con encapsulamiento. 
    // Mantenimiento: Permiten controlar quién lee o escribe los datos.
    public int Puntuacion { get => puntuacion; set => puntuacion = value; }
    public bool Ganado { get => ganado; set => ganado = value; }

    /// <summary>
    /// Implementación del patrón Singleton en el Awake.
    /// </summary>
    private void Awake()
    {
        // Nueva forma de buscar objetos en Unity 2023+
        // FindObjectsSortMode.None es más rápido porque no le importa el orden en que los encuentre
        ControlDatosJuego[] instancias = Object.FindObjectsByType<ControlDatosJuego>(FindObjectsSortMode.None);

        if (instancias.Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
