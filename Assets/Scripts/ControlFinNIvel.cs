using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControlFinNIvel : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTexto;
    private ControlDatosJuego datosJuego;
    
    // Start is called before the first frame update
    void Start()
    {
        datosJuego = GameObject.Find("DatosJuego").GetComponent<ControlDatosJuego>();
        string mensajeFinal = (datosJuego.Ganado) ? "Has ganado!! " : "Has perdido! ";
        if (datosJuego.Ganado)
        {
            mensajeFinal += "Puntuacion: " + datosJuego.Puntuacion;
        }

        mensajeFinalTexto.text = mensajeFinal;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
