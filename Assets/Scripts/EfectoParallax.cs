using UnityEngine;

/// <summary>
/// Crea una ilusión de profundidad moviendo el fondo a una velocidad distinta a la cámara.
/// Arquitectura: Se ejecuta en LateUpdate para asegurar que la cámara ya se ha movido.
/// </summary>
public class EfectoParallax : MonoBehaviour
{
    [Tooltip("0 = no se mueve, 1 = se mueve a la misma velocidad que la cámara")]
    [Range(0f, 1f)]
    public float efectoParallax;

    private Transform camaraTransform;
    private Vector3 ultimaPosicionCamara;

    void Start()
    {
        // Guardamos la referencia de la cámara principal
        if (Camera.main != null)
        {
            camaraTransform = Camera.main.transform;
            ultimaPosicionCamara = camaraTransform.position;
        }
    }

    /// <summary>
    /// El Parallax debe calcularse después de que la cámara se mueva en el Update/FixedUpdate.
    /// </summary>
    private void LateUpdate()
    {
        if (camaraTransform == null) return;

        // Calculamos cuánto se ha movido la cámara desde el frame anterior
        Vector3 movimientoCamara = camaraTransform.position - ultimaPosicionCamara;

        // Aplicamos solo una fracción de ese movimiento a este objeto (el fondo)
        // Mantenemos el movimiento en Y igual al de la cámara si queremos que el fondo suba/baje con ella
        transform.position += new Vector3(movimientoCamara.x * efectoParallax, movimientoCamara.y, 0);

        // Actualizamos la posición para el siguiente frame
        ultimaPosicionCamara = camaraTransform.position;
    }
}
