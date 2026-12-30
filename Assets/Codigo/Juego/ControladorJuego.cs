using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

public class ControladorJuego : MonoBehaviour
{
    public static ControladorJuego instancia;

    public float energia = 50f;
    public TextMeshProUGUI textoEnergia; 
    private float tamañoAgrandado = 1.35f;
    private int ultimaEnergiaMostrada = -1;
    public int vidas = 12;
    public TextMeshProUGUI textoVidas;
    public int bajas = 0;
    public TextMeshProUGUI textoBajas;
    public TextMeshProUGUI textoNivel;

    public Camera camaraPrincipal;
    [HideInInspector] public bool camaraBloqueadaPorTutorial = false;
    
    private float velocidadCamara = 7f;
    private float suavizadoCamara = 12f;
    private float margenBorde = 0.15f;
    private float limiteIzquierdo = -5.4f; 
    private float limiteDerecho = 0f;

    private Vector3 posicionObjetivoCamara;

    private Vector3 posicionBaseCamara;
    private float tiempoRestanteTemblor = 0f;
    private float duracionTemblorActual = 0f;
    private float intensidadTemblorActual = 0f;
    private float semillaTemblor = 0f;

    [Header("Pausa y Audio")]
    public GameObject botonPausa; 
    public GameObject panelPausa; 
    public RectTransform panelBarrido; 
    public Slider sliderSonidoFX;
    public Slider sliderMusica;

    [Header("Música")]
    public AudioClip musicaJuego; // Esta es la música inicial (Menú/Tutorial)
    private AudioSource fuenteMusica;
    private float escalaMusicaActual = 0.8f;
    
    private float posicionY_Oculta = 1200f; 
    private float posicionY_Visible = 0f;  
    
    private bool juegoPausado = false;
    private bool animandoBarrido = false;
    private float velocidadBarrido = 0f;

    [Header("Game Over y Transición")]
    public GameObject panelGameOver;
    public GameObject panelTransicion;
    public AudioClip sonidoGameOver;

    [Header("Efecto Nevera")]
    public GameObject panelCongelacion;
    public float duracionFadeCongelacion = 0.5f;
    private Image imagenCongelacion;
    private Color colorBaseCongelacion;
    private Coroutine rutinaCongelacion;
    
    private float duracionFadeOscurecer = 1f;
    private float duracionFadeAclarar = 0.8f;

    public AudioClip pausar;

    [HideInInspector] public bool esGameOver = false;
    [HideInInspector] public bool enTransicion = false;
    [HideInInspector] public bool transicionVictoria = false;
    private Image imagenTransicion;
    
    public static float volumenSFXGuardado = 1f;
    public static float volumenMusicaGuardada = 1f;
    public static bool vieneDeVictoriaBlanca = false;

    private bool haciendoFadeMusica = false;
    private Coroutine corrutinaMusica;

    void Awake()
    {
        if (instancia == null) instancia = this;
        
        AudioListener.pause = false;

        energia = (MenuPrincipal.nivelElegido <= 1) ? 100f : 60f;
        vidas = 12;
        bajas = 0;
        // energia = 10000f; // Para pruebas solo

        ActualizarTextoEnergia();
        ActualizarTextoVidas();
        ActualizarTextoBajas();
        ActualizarTextoNivel();
        
        if (camaraPrincipal == null) camaraPrincipal = Camera.main;
        if (camaraPrincipal != null)
        {
            posicionBaseCamara = camaraPrincipal.transform.position;
            posicionObjetivoCamara = posicionBaseCamara;
        }

        Time.timeScale = 1f;
        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelGameOver != null) panelGameOver.SetActive(false);

        if (panelCongelacion != null)
        {
            imagenCongelacion = panelCongelacion.GetComponent<Image>();
            if (imagenCongelacion != null)
            {
                colorBaseCongelacion = imagenCongelacion.color;
                imagenCongelacion.raycastTarget = false;
            }
            panelCongelacion.SetActive(false);
        }

        if (panelBarrido != null)
        {
            Vector2 pos = panelBarrido.anchoredPosition;
            pos.y = posicionY_Oculta;
            panelBarrido.anchoredPosition = pos;
            panelBarrido.gameObject.SetActive(false);
        }
        if (botonPausa != null) botonPausa.SetActive(true);

        if (panelTransicion != null)
        {
            imagenTransicion = panelTransicion.GetComponent<Image>();
            panelTransicion.SetActive(true);
            if (imagenTransicion != null)
            {
                imagenTransicion.color = new Color(0f, 0f, 0f, 1f);
            }
        }
    }

    void Start()
    {
        escalaMusicaActual = 0.8f;

        if (musicaJuego != null)
        {
            fuenteMusica = gameObject.AddComponent<AudioSource>();
            fuenteMusica.clip = musicaJuego;
            fuenteMusica.loop = true;
            fuenteMusica.playOnAwake = false;
            fuenteMusica.spatialBlend = 0f;
            fuenteMusica.volume = volumenMusicaGuardada * escalaMusicaActual;
            fuenteMusica.ignoreListenerPause = true; 
            fuenteMusica.Play();
        }

        if (sliderSonidoFX != null)
        {
            sliderSonidoFX.value = volumenSFXGuardado;
            sliderSonidoFX.onValueChanged.AddListener(CambiarVolumenFX);
        }

        if (sliderMusica != null)
        {
            sliderMusica.value = volumenMusicaGuardada;
            sliderMusica.onValueChanged.AddListener(CambiarVolumenMusica);
        }

        StartCoroutine(RutinaAclararTransicionInicial());
    }

    void Update()
    {
        if (!juegoPausado)
        {
            ManejarCamara();
        }

        if (panelBarrido != null && animandoBarrido)
        {
            float objetivoY = juegoPausado ? posicionY_Visible : posicionY_Oculta;
            Vector2 posActual = panelBarrido.anchoredPosition;
            
            posActual.y = Mathf.SmoothDamp(posActual.y, objetivoY, ref velocidadBarrido, 0.1f, Mathf.Infinity, Time.unscaledDeltaTime);
            panelBarrido.anchoredPosition = posActual;

            if (Mathf.Abs(posActual.y - objetivoY) < 1f)
            {
                posActual.y = objetivoY;
                panelBarrido.anchoredPosition = posActual;

                if (!juegoPausado) 
                {
                    panelBarrido.gameObject.SetActive(false);
                }
                animandoBarrido = false;
            }
        }

        if (textoEnergia != null)
        {
            textoEnergia.transform.localScale = Vector3.Lerp(textoEnergia.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 15f);
        }

        if (textoVidas != null)
        {
            textoVidas.transform.localScale = Vector3.Lerp(textoVidas.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 15f);
        }

        if (textoBajas != null)
        {
            textoBajas.transform.localScale = Vector3.Lerp(textoBajas.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 15f);
        }
    }

    public void MostrarEfectoCongelacion()
    {
        if (panelCongelacion == null || imagenCongelacion == null) return;

        if (rutinaCongelacion != null) StopCoroutine(rutinaCongelacion);
        rutinaCongelacion = StartCoroutine(RutinaFadeCongelacion());
    }

    private IEnumerator RutinaFadeCongelacion()
    {
        panelCongelacion.SetActive(true);
        imagenCongelacion.color = colorBaseCongelacion;

        float tiempo = 0f;
        while (tiempo < duracionFadeCongelacion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionFadeCongelacion);
            float alphaSuave = Mathf.SmoothStep(colorBaseCongelacion.a, 0f, t);

            imagenCongelacion.color = new Color(
                colorBaseCongelacion.r,
                colorBaseCongelacion.g,
                colorBaseCongelacion.b,
                alphaSuave
            );
            yield return null;
        }

        imagenCongelacion.color = new Color(
            colorBaseCongelacion.r,
            colorBaseCongelacion.g,
            colorBaseCongelacion.b,
            0f
        );
        panelCongelacion.SetActive(false);
        rutinaCongelacion = null;
    }

    public void CambiarVolumenFX(float nuevoValor)
    {
        volumenSFXGuardado = nuevoValor;
    }

    public void CambiarVolumenMusica(float nuevoValor)
    {
        volumenMusicaGuardada = nuevoValor;
        
        if (fuenteMusica != null && !haciendoFadeMusica)
        {
            fuenteMusica.volume = volumenMusicaGuardada * escalaMusicaActual;
        }
    }

    public void CambiarMusicaFondo(AudioClip nuevaMusica)
    {
        if (fuenteMusica == null || nuevaMusica == null) return;
        if (corrutinaMusica != null) StopCoroutine(corrutinaMusica);
        corrutinaMusica = StartCoroutine(RutinaCambioMusica(nuevaMusica));
    }

    private IEnumerator RutinaCambioMusica(AudioClip nuevaMusica)
    {
        float tiempoFadeOut = 1.5f;
        float tiempoFadeIn = 1.5f;
        
        haciendoFadeMusica = true;

        float tiempo = 0f;
        while (tiempo < tiempoFadeOut)
        {
            tiempo += Time.unscaledDeltaTime;
            float volObjetivoAnterior = volumenMusicaGuardada * escalaMusicaActual;
            fuenteMusica.volume = Mathf.Lerp(volObjetivoAnterior, 0f, tiempo / tiempoFadeOut);
            yield return null;
        }
        if (GestorTutorial.instancia != null && nuevaMusica == GestorTutorial.instancia.musicaGameplay)
        {
            escalaMusicaActual = 0.5f; // Gameplay más bajito
        }
        else
        {
            escalaMusicaActual = 0.8f; // Tutorial y menús normales
        }

        fuenteMusica.clip = nuevaMusica;
        fuenteMusica.Play();
        
        tiempo = 0f;
        while (tiempo < tiempoFadeIn)
        {
            tiempo += Time.unscaledDeltaTime;
            float volObjetivoNuevo = volumenMusicaGuardada * escalaMusicaActual;
            fuenteMusica.volume = Mathf.Lerp(0f, volObjetivoNuevo, tiempo / tiempoFadeIn);
            yield return null;
        }
        
        fuenteMusica.volume = volumenMusicaGuardada * escalaMusicaActual; 
        haciendoFadeMusica = false;
    }

    public void IniciarSecuenciaVictoria(AudioClip clipVictoria)
    {
        if (enTransicion || esGameOver || transicionVictoria) return;

        if (corrutinaMusica != null) StopCoroutine(corrutinaMusica);
        haciendoFadeMusica = false;
        if (fuenteMusica != null) fuenteMusica.Stop();

        enTransicion = true;
        transicionVictoria = true; 
        
        if (GestorColocacion.instancia != null) GestorColocacion.instancia.CancelarAccion();
        if (GestorTutorial.instancia != null && GestorTutorial.instancia.profe != null)
        {
            GestorTutorial.instancia.profe.bloqueadoPorTutorial = true;
        }
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        int progresoActual = Mathf.Max(4, PlayerPrefs.GetInt("NivelActual", 4));
        PlayerPrefs.SetInt("NivelActual", progresoActual);
        PlayerPrefs.Save();

        if (clipVictoria != null)
        {
            GameObject audioVictoria = new GameObject("Sonido_Victoria");
            AudioSource fuente = audioVictoria.AddComponent<AudioSource>();
            fuente.clip = clipVictoria;
            fuente.spatialBlend = 0f;
            fuente.volume = volumenSFXGuardado;
            fuente.ignoreListenerPause = true;
            fuente.Play();
            Destroy(audioVictoria, clipVictoria.length + 0.2f);
        }

        StartCoroutine(RutinaTransicionVictoriaBlanca());
    }

    private IEnumerator RutinaTransicionVictoriaBlanca()
    {
        yield return new WaitForSecondsRealtime(7f);

        float duracionBlancoLento = duracionFadeOscurecer * 3f;

        if (panelTransicion != null && imagenTransicion != null)
        {
            panelTransicion.SetActive(true);
            Color c = new Color(1f, 1f, 1f, 0f);
            imagenTransicion.color = c;

            float tiempo = 0f;
            while (tiempo < duracionBlancoLento)
            {
                tiempo += Time.unscaledDeltaTime;
                c.a = Mathf.Clamp01(tiempo / duracionBlancoLento);
                imagenTransicion.color = c;
                yield return null;
            }

            c.a = 1f;
            imagenTransicion.color = c;
        }

        yield return new WaitForSecondsRealtime(1f);

        vieneDeVictoriaBlanca = true;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        AsyncOperation operacionCarga = SceneManager.LoadSceneAsync("MenuPrincipal");
        while (!operacionCarga.isDone)
        {
            yield return null;
        }
    }

    public void SacudirCamara(float intensidad = 0.18f, float duracion = 0.25f)
    {
        if (esGameOver || enTransicion) return;

        intensidadTemblorActual = Mathf.Max(intensidadTemblorActual, intensidad);
        duracionTemblorActual = Mathf.Max(duracion, 0.01f);
        tiempoRestanteTemblor = Mathf.Max(tiempoRestanteTemblor, duracionTemblorActual);
        semillaTemblor = Random.Range(0f, 100f);
    }

    private void ManejarCamara()
    {
        if (camaraPrincipal == null || Mouse.current == null) return;

        if (!camaraBloqueadaPorTutorial && (!enTransicion || transicionVictoria))
        {
            Vector2 posRaton = Mouse.current.position.ReadValue();
            float anchoPantalla = Screen.width;
            float altoPantalla = Screen.height; 

            if (posRaton.y < (altoPantalla * 0.8f) && posRaton.y > (altoPantalla * 0.2f))
            {
                if (posRaton.x < anchoPantalla * margenBorde)
                {
                    posicionObjetivoCamara.x -= velocidadCamara * Time.deltaTime; 
                }
                else if (posRaton.x > anchoPantalla * (1f - margenBorde))
                {
                    posicionObjetivoCamara.x += velocidadCamara * Time.deltaTime;
                }
            }

            posicionObjetivoCamara.x = Mathf.Clamp(posicionObjetivoCamara.x, limiteIzquierdo, limiteDerecho);
        }

        float posXAnterior = posicionBaseCamara.x;
        posicionBaseCamara.x = Mathf.Lerp(posicionBaseCamara.x, posicionObjetivoCamara.x, Time.deltaTime * suavizadoCamara);

        Vector3 offsetTemblor = Vector3.zero;
        if (tiempoRestanteTemblor > 0f)
        {
            tiempoRestanteTemblor -= Time.deltaTime;
            if (tiempoRestanteTemblor <= 0f)
            {
                tiempoRestanteTemblor = 0f;
                intensidadTemblorActual = 0f;
            }
            else
            {
                float progreso = Mathf.Clamp01(tiempoRestanteTemblor / duracionTemblorActual);
                float decaimiento = progreso * progreso; // Impacto seco al inicio y frenado suave
                float tiempoRuido = Time.time * 42f;

                float offsetX = (Mathf.PerlinNoise(semillaTemblor, tiempoRuido) - 0.5f) * 2f;
                float offsetY = (Mathf.PerlinNoise(semillaTemblor + 37.1f, tiempoRuido) - 0.5f) * 2f;
                float golpeInicialY = -0.45f * decaimiento * progreso;

                offsetTemblor = new Vector3(offsetX, offsetY + golpeInicialY, 0f) * (intensidadTemblorActual * decaimiento);
            }
        }

        camaraPrincipal.transform.position = posicionBaseCamara + offsetTemblor;

        float desplazamiento = Mathf.Abs(posicionBaseCamara.x - posXAnterior);
        if (!camaraBloqueadaPorTutorial && desplazamiento > 0.001f && GestorTutorial.instancia != null)
        {
            GestorTutorial.instancia.RegistrarMovimientoCamara(desplazamiento);
        }
    }

    public void AlternarPausa()
    {
        CodigoProfe.BloquearDisparoHastaSoltar();

        if (esGameOver || enTransicion) return;

        if (juegoPausado) ReanudarJuego();
        else
        {
            if (pausar != null)
            {
                GameObject audioTemporal = new GameObject("Sonido_Pausa");
                AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();

                fuenteAudio.clip = pausar;
                fuenteAudio.spatialBlend = 0f;
                fuenteAudio.volume = volumenSFXGuardado;
                fuenteAudio.ignoreListenerPause = true;

                fuenteAudio.Play();
                Destroy(audioTemporal, pausar.length + 0.1f);
            }

            PausarJuego();
        }
    }

    private void PausarJuego()
    {
        juegoPausado = true;
        Time.timeScale = 0f; 

        tiempoRestanteTemblor = 0f;
        intensidadTemblorActual = 0f;
        if (camaraPrincipal != null) camaraPrincipal.transform.position = posicionBaseCamara;
        
        if (fuenteMusica != null)
        {
            fuenteMusica.Pause();
        }

        AudioListener.pause = true; 

        if (botonPausa != null) botonPausa.SetActive(false);
        if (panelPausa != null) panelPausa.SetActive(true); 
        
        if (panelBarrido != null)
        {
            panelBarrido.gameObject.SetActive(true);
            Vector2 pos = panelBarrido.anchoredPosition;
            pos.y = posicionY_Oculta;
            panelBarrido.anchoredPosition = pos;
            
            velocidadBarrido = 0f; 
            animandoBarrido = true;
        }
    }

    private void ReanudarJuego()
    {
        juegoPausado = false;
        Time.timeScale = 1f; 
        
        if (fuenteMusica != null)
        {
            fuenteMusica.UnPause();
        }

        AudioListener.pause = false;

        if (panelPausa != null) panelPausa.SetActive(false); 
        if (botonPausa != null) botonPausa.SetActive(true);
        if (panelBarrido != null) 
        {
            velocidadBarrido = 0f;
            animandoBarrido = true; 
        }
    }

    public int ObtenerEnergiaEntera()
    {
        return Mathf.FloorToInt(energia + 0.0001f);
    }

    public void SumarEnergia(float cantidad)
    {
        energia += cantidad;
        EfectoCambioEnergia();
    }

    public void GastarEnergia(float cantidad)
    {
        energia -= cantidad;
        if (energia < 0f) energia = 0f;
        EfectoCambioEnergia();
    }

    public bool PuedeComprar(float coste) { return (energia + 0.0001f) >= coste; }

    private void EfectoCambioEnergia()
    {
        int nuevaEnergiaEntera = ObtenerEnergiaEntera();
        if (nuevaEnergiaEntera != ultimaEnergiaMostrada)
        {
            ultimaEnergiaMostrada = nuevaEnergiaEntera;
            if (textoEnergia != null)
            {
                textoEnergia.text = ultimaEnergiaMostrada.ToString();
                textoEnergia.transform.localScale = new Vector3(tamañoAgrandado, tamañoAgrandado, 1f);
            }
        }
    }

    private void ActualizarTextoEnergia()
    {
        ultimaEnergiaMostrada = ObtenerEnergiaEntera();
        if (textoEnergia != null) textoEnergia.text = ultimaEnergiaMostrada.ToString();
    }

    public void RestarVida(int cantidad)
    {
        if (esGameOver) return;

        vidas -= cantidad;
        if (vidas < 0) vidas = 0;
        EfectoCambioVidas();

        if (vidas == 0)
        {
            ActivarGameOver();
        }
    }

    private void EfectoCambioVidas()
    {
        if (textoVidas != null)
        {
            textoVidas.text = vidas.ToString();
            textoVidas.transform.localScale = new Vector3(tamañoAgrandado, tamañoAgrandado, 1f);
        }
    }

    private void ActualizarTextoVidas()
    {
        if (textoVidas != null) textoVidas.text = vidas.ToString();
    }

    public void SumarBaja()
    {
        if (esGameOver) return;

        bajas++;
        EfectoCambioBajas();
    }

    private void EfectoCambioBajas()
    {
        if (textoBajas != null)
        {
            textoBajas.text = bajas.ToString();
            textoBajas.transform.localScale = new Vector3(tamañoAgrandado, tamañoAgrandado, 1f);
        }
    }

    private void ActualizarTextoBajas()
    {
        if (textoBajas != null) textoBajas.text = bajas.ToString();
    }
    private void ActualizarTextoNivel()
    {
        if (textoNivel != null)
        {
            textoNivel.text = "NIVEL <color=#51DBFF>" + MenuPrincipal.nivelElegido + "</color>";
        }
    }

    private void ActivarGameOver()
    {
        esGameOver = true;

        tiempoRestanteTemblor = 0f;
        intensidadTemblorActual = 0f;
        if (camaraPrincipal != null) camaraPrincipal.transform.position = posicionBaseCamara;
        
        if (fuenteMusica != null) fuenteMusica.Pause();
        AudioListener.pause = true; 

        if (botonPausa != null) botonPausa.SetActive(false);

        if (GestorColocacion.instancia != null) GestorColocacion.instancia.CancelarAccion();

        if (panelGameOver != null) panelGameOver.SetActive(true);

        if (sonidoGameOver != null)
        {
            GameObject audioTemporal = new GameObject("Sonido_GameOver");
            AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();

            fuenteAudio.clip = sonidoGameOver;
            fuenteAudio.spatialBlend = 0f;
            fuenteAudio.ignoreListenerPause = true;
            fuenteAudio.volume = volumenSFXGuardado; 

            fuenteAudio.Play();
            Destroy(audioTemporal, sonidoGameOver.length + 0.1f);
        }
    }

    private void BloquearBotonPulsado()
    {
        if (EfectoBoton.ultimoBotonPulsado != null)
        {
            EfectoBoton.ultimoBotonPulsado.forzadoActivo = true;
        }
        else if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
        {
            EfectoBoton ef = EventSystem.current.currentSelectedGameObject.GetComponent<EfectoBoton>();
            if (ef != null) ef.forzadoActivo = true;
        }
    }

    public void ReiniciarPartida()
    {
        if (enTransicion) return;
        BloquearBotonPulsado();
        StartCoroutine(RutinaOscurecerYCargarEscena(SceneManager.GetActiveScene().name));
    }

    public void VolverAlMenu()
    {
        if (enTransicion) return;
        BloquearBotonPulsado();
        StartCoroutine(RutinaOscurecerYCargarEscena("MenuPrincipal"));
    }

    private IEnumerator RutinaOscurecerYCargarEscena(string nombreEscena)
    {
        enTransicion = true;

        if (panelTransicion != null && imagenTransicion != null)
        {
            panelTransicion.SetActive(true);
            Color c = new Color(0f, 0f, 0f, 0f);
            imagenTransicion.color = c;

            float tiempo = 0f;
            while (tiempo < duracionFadeOscurecer)
            {
                tiempo += Time.unscaledDeltaTime;
                c.a = Mathf.Clamp01(tiempo / duracionFadeOscurecer);
                imagenTransicion.color = c;
                yield return null;
            }

            c.a = 1f;
            imagenTransicion.color = c;
        }

        yield return new WaitForSecondsRealtime(0.5f);

        Time.timeScale = 1f;
        AudioListener.pause = false;
        AsyncOperation operacionCarga = SceneManager.LoadSceneAsync(nombreEscena);
        
        while (!operacionCarga.isDone)
        {
            yield return null;
        }
    }

    private IEnumerator RutinaAclararTransicionInicial()
    {
        enTransicion = true;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        if (panelTransicion != null && imagenTransicion != null)
        {
            Color c = new Color(0f, 0f, 0f, 1f);
            imagenTransicion.color = c;

            float tiempo = 0f;
            while (tiempo < duracionFadeAclarar)
            {
                tiempo += Time.unscaledDeltaTime;
                c.a = 1f - Mathf.Clamp01(tiempo / duracionFadeAclarar);
                imagenTransicion.color = c;
                yield return null;
            }

            c.a = 0f;
            imagenTransicion.color = c;
            panelTransicion.SetActive(false);
        }
        enTransicion = false;
    }
}