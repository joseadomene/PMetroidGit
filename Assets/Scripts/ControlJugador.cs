using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Controlador principal del jugador: Movimiento, Salto, Salud y lógicas de victoria/derrota.
/// Arquitectura: Centraliza las mecánicas, pero delega la persistencia a ControlDatosJuego y la UI a ControlHUD.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // Garantiza que este objeto siempre tenga un Rigidbody2D
public class ControlJugador : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 5f;
    public float multiplicadorVelocidad = 1f;
    private float movimientoHorizontal;

    [Header("Configuración de Salto")]
    public float fuerzaSalto = 10f;
    [SerializeField] private float radioDeteccionSuelo = 0.2f;
    [SerializeField] private Vector3 offsetSuelo = new Vector3(0, -2f, 0);

    [Header("Estado del Jugador")]
    public int numVidas = 3;
    public int tiempoNivel = 60;
    private int puntuacion = 0;
    private bool vulnerable = true;
    private float tiempoInicio;
    private int tiempoEmpleado;

    [Header("Referencias Externas")]
    public ControlHUD hud; // Asignado directamente para evitar GameObject.Find
    private ControlDatosJuego datosJuego;
    private Rigidbody2D fisica;
    private SpriteRenderer sprite;
    private Animator animacion;
    private AudioSource audiosource;

    [Header("Efectos de Sonido")]
    public AudioClip saltoSfx;
    public AudioClip vidaSfx;

    private void Awake()
    {
        // Caché de componentes internos (Más rápido que buscarlos en Start)
        fisica = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animacion = GetComponent<Animator>();
        audiosource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // Localización de Singleton y configuración inicial
        GameObject datosObj = GameObject.Find("DatosJuego");
        if (datosObj) datosJuego = datosObj.GetComponent<ControlDatosJuego>();

        tiempoInicio = Time.time;

        // Inicializamos la UI con los valores actuales
        if (hud) hud.SetVidasTxt(numVidas);
    }

    private void FixedUpdate()
    {
        MoverCuerpo();
        GestionarTiempoYVictoria();
    }

    /// <summary>
    /// Aplica fuerzas físicas para el movimiento y gestiona el volteo del sprite.
    /// </summary>
    private void MoverCuerpo()
    {
        fisica.linearVelocity = new Vector2(movimientoHorizontal * velocidad * multiplicadorVelocidad, fisica.linearVelocity.y);

        if (fisica.linearVelocity.x > 0.1f) sprite.flipX = false;
        else if (fisica.linearVelocity.x < -0.1f) sprite.flipX = true;

        AnimarJugador();
    }

    /// <summary>
    /// Controla el cronómetro y comprueba si quedan PowerUps en la escena.
    /// Optimización: Buscar objetos por Tag es costoso; considera usar un contador centralizado en el futuro.
    /// </summary>
    private void GestionarTiempoYVictoria()
    {
        // Actualizamos contador de PowerUps
        int restantes = GameObject.FindGameObjectsWithTag("PowerUp").Length;
        if (hud) hud.SetPowerUpsTxt(restantes);

        if (restantes == 0) GanarJuego();

        // Gestión del tiempo
        tiempoEmpleado = (int)(Time.time - tiempoInicio);
        int tiempoRestante = tiempoNivel - tiempoEmpleado;

        if (hud) hud.SetTiempoTxt(tiempoRestante);
        if (tiempoRestante <= 0) FinJuego();
    }

    /// <summary>
    /// Cambia los estados de la animación según la velocidad física.
    /// </summary>
    private void AnimarJugador()
    {
        bool enSuelo = TocandoSuelo();
        float velXAbs = Mathf.Abs(fisica.linearVelocity.x);

        if (!enSuelo) animacion.Play("jugadorSaltando");
        else if (velXAbs > 0.1f) animacion.Play("jugadorCorriendo");
        else animacion.Play("jugadorParado");
    }

    public void OnJump()
    {
        if (TocandoSuelo())
        {
            fisica.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            if (audiosource && saltoSfx) audiosource.PlayOneShot(saltoSfx);
        }
    }

    void OnMove(InputValue value)
    {
        movimientoHorizontal = value.Get<Vector2>().x;
    }

    private bool TocandoSuelo()
    {
        // Dibujamos un rayo hacia abajo para detectar el suelo
        RaycastHit2D toca = Physics2D.Raycast(transform.position + offsetSuelo, Vector2.down, radioDeteccionSuelo);
        return toca.collider != null;
    }

    public void QuitarVida()
    {
        if (vulnerable)
        {
            vulnerable = false;
            numVidas--;
            if (hud) hud.SetVidasTxt(numVidas);

            if (numVidas <= 0) FinJuego();
            else
            {
                sprite.color = Color.red;
                if (audiosource && vidaSfx) audiosource.PlayOneShot(vidaSfx);
                Invoke(nameof(HacerVulnerable), 1f);
            }
        }
    }

    /// <summary>
    /// Incrementa la puntuación del jugador. 
    /// Es llamado desde el script ControlPowerUp.
    /// </summary>
    /// <param name="cantidad">Puntos a sumar.</param>
    public void IncrementarPuntos(int cantidad)
    {
        puntuacion += cantidad;
        // Opcional: Si quieres que el HUD se actualice inmediatamente al coger un objeto
        // Aunque ahora mismo lo haces en el FixedUpdate, esto es más eficiente:
        // if (hud) hud.SetPowerUpsTxt(GameObject.FindGameObjectsWithTag("PowerUp").Length - 1);
    }

    private void HacerVulnerable()
    {
        vulnerable = true;
        sprite.color = Color.white;
    }

    public void GanarJuego()
    {
        puntuacion = (numVidas * 100) + Mathf.Max(0, tiempoNivel - tiempoEmpleado);
        if (datosJuego)
        {
            datosJuego.Puntuacion = puntuacion;
            datosJuego.Ganado = true;
        }
        SceneManager.LoadScene("FinNivel");
    }

    public void FinJuego()
    {
        if (datosJuego) datosJuego.Ganado = false;
        SceneManager.LoadScene("FinNivel");
    }
}