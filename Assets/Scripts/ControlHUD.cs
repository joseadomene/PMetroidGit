using UnityEngine;
using TMPro;

/// <summary>
/// Gestiona la visualización de datos en tiempo real (Heads-Up Display).
/// Arquitectura: Sigue el principio de "Separación de Incumbencias". Este script solo muestra datos, no los calcula.
/// </summary>
public class ControlHUD : MonoBehaviour
{
    // Usamos SerializeField para verlos en el inspector manteniendo la variable privada (Mejor encapsulamiento)
    [Header("Referencias de Texto")]
    [SerializeField] private TextMeshProUGUI vidasTxt;
    [SerializeField] private TextMeshProUGUI tiempoTxt;
    [SerializeField] private TextMeshProUGUI powerUpsTxt;

    /// <summary>
    /// Actualiza el contador de vidas en la interfaz.
    /// </summary>
    /// <param name="vidas">Cantidad actual de vidas del jugador.</param>
    public void SetVidasTxt(int vidas)
    {
        if (vidasTxt != null) vidasTxt.text = "Vidas: " + vidas;
    }

    /// <summary>
    /// Formatea y muestra el tiempo restante en formato MM:SS.
    /// </summary>
    /// <param name="tiempo">Tiempo total en segundos.</param>
    public void SetTiempoTxt(int tiempo)
    {
        if (tiempoTxt == null) return;

        // Aseguramos que el tiempo no muestre valores negativos en la UI
        int tiempoClamped = Mathf.Max(0, tiempo);
        int segundos = tiempoClamped % 60;
        int minutos = tiempoClamped / 60;

        // "00" asegura que siempre tenga dos dígitos (ej: 05 en lugar de 5)
        tiempoTxt.text = minutos.ToString("00") + ":" + segundos.ToString("00");
    }

    /// <summary>
    /// Actualiza el contador de objetos/PowerUps restantes.
    /// </summary>
    public void SetPowerUpsTxt(int objetos)
    {
        if (powerUpsTxt != null) powerUpsTxt.text = "Objetos: " + objetos;
    }
}