using UnityEngine;
using TMPro;

/// <summary>
/// Muestra los resultados finales de la partida en la escena de fin.
/// </summary>
public class ControlFinNIvel : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTexto;
    private ControlDatosJuego datosJuego;

    void Start()
    {
        // Buscamos el objeto persistente que contiene la puntuación
        GameObject objetoDatos = GameObject.Find("DatosJuego");

        if (objetoDatos != null)
        {
            datosJuego = objetoDatos.GetComponent<ControlDatosJuego>();

            // Construimos el mensaje dinámicamente
            string mensajeFinal = (datosJuego.Ganado) ? "¡Has ganado! " : "¡Has perdido! ";

            if (datosJuego.Ganado)
            {
                mensajeFinal += "\nPuntuación: " + datosJuego.Puntuacion;
            }

            mensajeFinalTexto.text = mensajeFinal;
        }
        else
        {
            mensajeFinalTexto.text = "Error: No se encontraron datos.";
        }
    }
}
