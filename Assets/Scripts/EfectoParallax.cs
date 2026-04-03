using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EfectoParallax : MonoBehaviour
{
    public float efectoParallax;
    private Transform camaraTransform;
    private Vector3 ultimaPosicionCamara;
    
    // Start is called before the first frame update
    void Start()
    {
        camaraTransform = Camera.main.transform;
        ultimaPosicionCamara = camaraTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        Vector3 movimientoFondo = camaraTransform.position - ultimaPosicionCamara;
        transform.position += new Vector3(movimientoFondo.x * efectoParallax, movimientoFondo.y, 0);
        ultimaPosicionCamara = camaraTransform.position;
    }
}
