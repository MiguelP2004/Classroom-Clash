using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;

public class CodigoProfe : MonoBehaviour
{
    public static CodigoProfe instancia;

    [Header("Disparo")]
    public GameObject proyectilPrefab;
    public float cadenciaFuego = 0.5f;

    [Header("Posición según el nivel")]
    public Vector3 posicionNivel1;
    public Vector3 posicionNivel2;
    public Vector3 posicionNivel3;

    [Header("Mejora x2")]
    public Sprite spriteMejorado; 
    public GameObject prefabFlechaMejora;
    public int costeMejora = 70;
    public AudioClip sonidoMejora;
    public float intensidadBrilloMejora = 2.4f;

    [HideInInspector] public bool bloqueadoPorTutorial = false;

    private bool tieneDisparoDoble = false;
    private SpriteRenderer miSpriteRenderer;
    private MaterialPropertyBlock propBlock;
    private static readonly int idColor = Shader.PropertyToID("_Color");
    private Vector3 escalaOriginal;
    private Coroutine rutinaMejora;

    private float fuerzaRetroceso = 0.1f;
    private float tiempoAtras = 0.1f;
    private float tiempoRecuperacion = 0.2f;

    private float temporizadorDisparo;
    private Coroutine rutinaRetroceso;
    private Vector3 posicionOriginal;

    private static bool esperandoSoltarClick = false;
    private bool disparoIniciado = false;

    public static void BloquearDisparoHastaSoltar()
    {
        esperandoSoltarClick = true;
    }

    void Awake()
    {
        if (instancia == null) instancia = this;
        propBlock = new MaterialPropertyBlock();
    }

    void Start()
    {
        switch (MenuPrincipal.nivelElegido)
        {
            case 1:
                transform.position = posicionNivel1;
                break;

            case 2:
                transform.position = posicionNivel2;
                break;

            case 3:
                transform.position = posicionNivel3;
                break;

            default:
                transform.position = posicionNivel1;
                break;
        }
        posicionOriginal = transform.position;
        escalaOriginal = transform.localScale;
        miSpriteRenderer = GetComponent<SpriteRenderer>();
        esperandoSoltarClick = false;
    }

    private void AplicarColorBrillo(Color colorObjetivo)
    {
        if (miSpriteRenderer == null) return;
        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        miSpriteRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(idColor, colorObjetivo);
        miSpriteRenderer.SetPropertyBlock(propBlock);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (ControladorJuego.instancia != null && ControladorJuego.instancia.esGameOver) return;

        if (Mouse.current == null || Camera.main == null) return;

        Vector3 posicionRaton = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direccion = posicionRaton - transform.position;
        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        temporizadorDisparo += Time.deltaTime;

        bool ratonSobreUI = (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());
        bool gestorOcupado = (GestorColocacion.instancia != null && GestorColocacion.instancia.EstaOcupado());
        bool clickPulsado = Mouse.current.leftButton.isPressed;

        if (esperandoSoltarClick)
        {
            if (!clickPulsado)
            {
                esperandoSoltarClick = false;
                disparoIniciado = false;
            }
            else
            {
                return;
            }
        }

        if (!clickPulsado)
        {
            disparoIniciado = false;
            return;
        }

        if (!disparoIniciado)
        {
            if (ratonSobreUI || gestorOcupado || bloqueadoPorTutorial) return;

            disparoIniciado = true;
        }

        if (gestorOcupado || bloqueadoPorTutorial) return;

        if (temporizadorDisparo >= cadenciaFuego)
        {
            Disparar();
            temporizadorDisparo = 0f;
        }
    }

    void Disparar()
    {
        if (proyectilPrefab != null)
        {
            if (!tieneDisparoDoble)
            {
                Instantiate(proyectilPrefab, transform.position, transform.rotation);
            }
            else
            {
                Quaternion rotacion1 = transform.rotation * Quaternion.Euler(0f, 0f, 2f);
                Quaternion rotacion2 = transform.rotation * Quaternion.Euler(0f, 0f, -2f);

                Instantiate(proyectilPrefab, transform.position, rotacion1);
                Instantiate(proyectilPrefab, transform.position, rotacion2);
            }
        }

        if (GestorTutorial.instancia != null) GestorTutorial.instancia.RegistrarDisparoProfe();

        if (rutinaRetroceso != null) StopCoroutine(rutinaRetroceso);
        rutinaRetroceso = StartCoroutine(EfectoRetrocesoVisual());
    }

    public void ComprarMejora(EfectoBoton botonQueLlama)
    {
        BloquearDisparoHastaSoltar();

        if (tieneDisparoDoble) return;
        if (ControladorJuego.instancia == null || ControladorJuego.instancia.esGameOver) return;
        if (!ControladorJuego.instancia.PuedeComprar(costeMejora)) return;

        ControladorJuego.instancia.GastarEnergia(costeMejora);
        tieneDisparoDoble = true;

        if (sonidoMejora != null)
        {
            GameObject audioTemporal = new GameObject("Sonido_Mejora");
            AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();

            fuenteAudio.clip = sonidoMejora;
            fuenteAudio.spatialBlend = 0f;
            fuenteAudio.volume = ControladorJuego.volumenSFXGuardado;

            fuenteAudio.Play();
            Destroy(audioTemporal, sonidoMejora.length + 0.1f);
        }

        if (botonQueLlama != null)
        {
            botonQueLlama.forzadoActivo = false;
            botonQueLlama.IniciarCooldown();
            
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }

            StartCoroutine(RutinaBloqueoPermanente(botonQueLlama));
        }

        if (miSpriteRenderer != null && spriteMejorado != null)
        {
            miSpriteRenderer.sprite = spriteMejorado;
        }

        transform.localScale = escalaOriginal;

        if (prefabFlechaMejora != null)
        {
            GameObject flecha = Instantiate(prefabFlechaMejora, transform);
            codigoFlechitaMejora scriptFlecha = flecha.GetComponent<codigoFlechitaMejora>();
            if (scriptFlecha != null)
            {
                scriptFlecha.Inicializar(posicionOriginal, escalaOriginal);
            }
        }

        if (rutinaMejora != null) StopCoroutine(rutinaMejora);
        rutinaMejora = StartCoroutine(EfectoVisualMejora());

        if (GestorTutorial.instancia != null)
        {
            GestorTutorial.instancia.RegistrarMejoraProfe();
        }
    }

    IEnumerator RutinaBloqueoPermanente(EfectoBoton boton)
    {
        yield return new WaitForSeconds(boton.tiempoCooldown);
        if (boton != null)
        {
            boton.compradoPermanente = true;
        }
    }

    IEnumerator EfectoVisualMejora()
    {
        float duracionSubida = 0.2f;
        float duracionBajada = 0.5f;

        Vector3 escalaMax = escalaOriginal * 1.15f;
        Color colorAzulFuerte = new Color(0.45f, intensidadBrilloMejora * 0.73f, intensidadBrilloMejora, 1f);

        float tiempo = 0f;
        while (tiempo < duracionSubida)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, tiempo / duracionSubida);
            transform.localScale = Vector3.Lerp(escalaOriginal, escalaMax, t);
            AplicarColorBrillo(Color.Lerp(Color.white, colorAzulFuerte, t));
            yield return null;
        }

        tiempo = 0f;
        while (tiempo < duracionBajada)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, tiempo / duracionBajada);
            transform.localScale = Vector3.Lerp(escalaMax, escalaOriginal, t);
            AplicarColorBrillo(Color.Lerp(colorAzulFuerte, Color.white, t));
            yield return null;
        }

        transform.localScale = escalaOriginal;
        AplicarColorBrillo(Color.white);
        rutinaMejora = null;
    }

    IEnumerator EfectoRetrocesoVisual()
    {
        float tiempo = 0f;
        Vector3 posAtras = posicionOriginal - (transform.right * fuerzaRetroceso);

        while (tiempo < tiempoAtras)
        {
            tiempo += Time.deltaTime;
            transform.position = Vector3.Lerp(posicionOriginal, posAtras, tiempo / tiempoAtras);
            yield return null;
        }

        tiempo = 0f;

        while (tiempo < tiempoRecuperacion)
        {
            tiempo += Time.deltaTime;
            transform.position = Vector3.Lerp(posAtras, posicionOriginal, tiempo / tiempoRecuperacion);
            yield return null;
        }

        transform.position = posicionOriginal;
        rutinaRetroceso = null;
    }
}