using System;
using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class ControlJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad;
    public float multiplicadorVelocidad;
    float movimientoHorizontal;
    [Header("Salto")]
    public float fuerzaSalto;
    [Header("Estado")]
    public int puntuacion = 0;
    public int numVidas;
    public int tiempoNivel;
    [Header("HUD")]
    public Canvas canvas;
    [Header("Efectos de Sonido")]
    public AudioClip saltoSfx;
    public AudioClip vidaSfx;
    //public AudioClip powerUpSfx;
    [Header("Debug")]
    public float VelocidadX;
    public float VelocidadY;

    private Rigidbody2D fisica;
    private SpriteRenderer sprite;
    private Animator animacion;
    private bool vulnerable;
    private float tiempoInicio;
    private int tiempoEmpleado;
    private ControlHUD hud;

    private ControlDatosJuego datosJuego;

    private AudioSource audiosource;

    private void Awake()
    {
        audiosource = GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        fisica = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animacion = GetComponent<Animator>();
        hud = canvas.GetComponent<ControlHUD>();
        datosJuego = GameObject.Find("DatosJuego").GetComponent<ControlDatosJuego>();
        vulnerable = true;
        tiempoInicio = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        //AnimarJugador();
        
    }

    private void FixedUpdate()
    {
        fisica.linearVelocity = new Vector2(movimientoHorizontal * velocidad * multiplicadorVelocidad, fisica.linearVelocity.y);
        // Si vamos hacia la derecha
        if(fisica.linearVelocity.x>0) sprite.flipX = false;
        // Si vamos hacia la izquierda
        else if (fisica.linearVelocity.x < 0) sprite.flipX = true;
        VelocidadX = fisica.linearVelocity.x;
        VelocidadY = fisica.linearVelocity.y;

        AnimarJugador();

        hud.SetPowerUpsTxt(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        if (GameObject.FindGameObjectsWithTag("PowerUp").Length == 0)
        {
            GanarJuego();
        }
        tiempoEmpleado = (int)(Time.time - tiempoInicio);
        hud.SetTiempoTxt(tiempoNivel - tiempoEmpleado);
        if (tiempoNivel - tiempoEmpleado < 0)
        {
            FinJuego();
        }

    }

    private void AnimarJugador()
    {
        if (!TocandoSuelo()) animacion.Play("jugadorSaltando");
        else if ((fisica.linearVelocity.x > 1 || fisica.linearVelocity.x < -1) && fisica.linearVelocity.y < 0.01) animacion.Play("jugadorCorriendo");
        else if ((fisica.linearVelocity.x < 0.5 || fisica.linearVelocity.x > -0.5) && fisica.linearVelocity.y < 0.01) animacion.Play("jugadorParado");
        
    }

    void OnMove(InputValue value)
    {
        movimientoHorizontal = value.Get<Vector2>().x;
    }

    public void OnJump()
    {
        if (TocandoSuelo()){
            //fisica.velocity = new Vector2(fisica.velocity.x, fuerzaSalto);
            fisica.AddForce(Vector2.up*fuerzaSalto,ForceMode2D.Impulse);
            audiosource.PlayOneShot(saltoSfx);
        }
        
    }

    private bool TocandoSuelo()
    {
        RaycastHit2D toca = Physics2D.Raycast(transform.position + new Vector3(0,-2f,0), Vector2.down, 0.2f);
        return toca.collider != null;
    }

    public void FinJuego()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //Debug.Log("Fin Juego!");

        datosJuego.Ganado = false;
        SceneManager.LoadScene("FinNivel");
        
    }

    public void IncrementarPuntos(int cantidad)
    {
        puntuacion += cantidad;
    }
    public void QuitarVida()
    {
        if(vulnerable){
            vulnerable = false;
            numVidas--;
            hud.SetVidasTxt(numVidas);
            if (numVidas == 0) FinJuego();
            Invoke("HacerVulnerable", 1f);
            sprite.color = Color.red;
            audiosource.PlayOneShot(vidaSfx);
        }
    }
    private void HacerVulnerable()
    {
        vulnerable = true;
        sprite.color = Color.white;
    }

    private void GanarJuego()
    {
        puntuacion = (numVidas * 100) + (tiempoNivel - tiempoEmpleado);
        Debug.Log("Has ganado!!: " + puntuacion);
        datosJuego.Puntuacion = puntuacion;
        datosJuego.Ganado = true;
        SceneManager.LoadScene("FinNivel");
    }
}
