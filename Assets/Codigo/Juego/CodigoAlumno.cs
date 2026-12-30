using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class CodigoAlumno : MonoBehaviour
{
    public enum TipoAlumno { Basico, Hielo, Boomerang, Basket, Extintor }

    public GameObject proyectilPrefab;
    public GameObject prefabFlechaMejora;
    public AudioClip sonidoMejora;
    private float velocidadGiro = 6f;

    [Header("Disparo")]
    public float rangoAtaque = 3f;
    public float cadenciaFuego = 1.2f;
    public float danoProyectil = 1f;
    public float zonaImpactoHielo = 0f;
    public int maxImpactosBoomerang = 0;
    public float radioZonaBasket = 0f;
    public float danoAreaBasket = 0f;
    public float duracionAturdimientoBasket = 0f;

    [Header("Extintor")]
    public bool esExtintor = false;
    public ParticleSystem particulasHumoExtintor;
    public AudioClip sonidoExtintor;
    public float anguloConoExtintor = 50f;
    public float danoPorTickExtintor = 0.2f;
    private float duracionRafagaExtintor = 2.3f;
    private float intervaloDanoExtintor = 0.1f;
    private float velocidadRetrocesoExtintor = 60f;

    [Header("Aturdimiento")]
    public GameObject prefabParticulasAturdimiento;
    private Vector2 offsetParticulasAturdimiento = new Vector2(0.3f, 2.0f);

    [Header("Mejora Nivel 2")]
    public float rangoMejorado = 3.5f;
    public float cadenciaMejorada = 1.0f;
    public float danoMejorado = 1.2f;
    public float zonaImpactoHieloMejorada = 0f;
    public int maxImpactosBoomerangMejorado = 0;
    public float radioZonaBasketMejorado = 0f;
    public float danoAreaBasketMejorado = 0f;
    public float duracionAturdimientoBasketMejorada = 0f;
    public float anguloConoExtintorMejorado = 60f;
    public float danoPorTickExtintorMejorado = 0.3f;
    public int costeMejora = 30;

    [Header("Mejora Nivel 3")]
    public float rangoMejoradoNivel3 = 4.0f;
    public float cadenciaMejoradaNivel3 = 0.8f;
    public float danoMejoradoNivel3 = 1.5f;
    public float zonaImpactoHieloMejoradaNivel3 = 0f;
    public int maxImpactosBoomerangNivel3 = 0;
    public float radioZonaBasketNivel3 = 0f;
    public float danoAreaBasketNivel3 = 0f;
    public float duracionAturdimientoBasketNivel3 = 0f;
    public float anguloConoExtintorNivel3 = 70f;
    public float danoPorTickExtintorNivel3 = 0.4f;
    public int costeMejoraNivel3 = 50;

    private float velocidadBrilloSeleccion = 5f;
    private float intensidadBrilloSeleccion = 2.1f;
    private float intensidadBrilloMejora = 2.4f;

    private float fuerzaRetroceso = 0.1f;
    private float tiempoAtras = 0.1f;
    private float tiempoRecuperacion = 0.2f;

    [HideInInspector] public bool estaColocado = false;
    [HideInInspector] public bool seleccionado = false;
    [HideInInspector] public int nivelActual = 1;

    private bool listoParaSeleccionar = false;
    private bool inicializado = false;
    private bool estabaSeleccionado = false;
    private float tiempoCosenoSeleccion = 0f;

    private float tiempoRestanteAturdimiento = 0f;
    private bool estabaAturdido = false;
    private Color colorAturdido = new Color(2.0f, 1.85f, 0.05f, 1f);
    private GameObject instanciaParticulasAturdimiento;
    private ParticleSystem[] sistemasParticulasAturdimiento;
    private bool particulasAturdimientoSonHijo = false;
    private Quaternion rotacionParticulasAturdimiento = Quaternion.Euler(-70f, 0f, 0f);

    private Transform objetivoActual;
    private float temporizadorDisparo;
    private Coroutine rutinaRetroceso;
    private Coroutine rutinaMejora;
    private Coroutine rutinaExtintor;
    private bool disparandoExtintor = false;
    private float anguloBaseApuntado = 0f;
    private float anguloConoInicialExtintor = 50f;
    private float anguloShapeInicialExtintor = 16f;
    private AudioSource fuenteAudioExtintor;

    private Vector3 posicionOriginal;
    private Vector3 escalaOriginal;
    private SpriteRenderer miSpriteRenderer;
    private MaterialPropertyBlock propBlock;
    private static readonly int idColor = Shader.PropertyToID("_Color");
    private codigoFlechitaMejora flechaInstanciada;

    public TipoAlumno ObtenerTipoAlumno()
    {
        if (esExtintor) return TipoAlumno.Extintor;

        if (proyectilPrefab != null)
        {
            CodigoLapiz lapiz = proyectilPrefab.GetComponent<CodigoLapiz>();
            if (lapiz != null)
            {
                if (lapiz.esHielo) return TipoAlumno.Hielo;
                if (lapiz.esBoomerang) return TipoAlumno.Boomerang;
                if (lapiz.esBasket) return TipoAlumno.Basket;
            }
        }
        return TipoAlumno.Basico;
    }

    public bool EstaAlMaximo() => nivelActual >= 3;
    public int ObtenerCosteSiguienteMejora() => (nivelActual == 1) ? costeMejora : costeMejoraNivel3;
    public float ObtenerRangoSiguiente() => (nivelActual == 1) ? rangoMejorado : rangoMejoradoNivel3;
    public float ObtenerCadenciaSiguiente() => (nivelActual == 1) ? cadenciaMejorada : cadenciaMejoradaNivel3;
    public float ObtenerDanoSiguiente() => (nivelActual == 1) ? danoMejorado : danoMejoradoNivel3;
    public float ObtenerZonaHieloSiguiente() => (nivelActual == 1) ? zonaImpactoHieloMejorada : zonaImpactoHieloMejoradaNivel3;
    public int ObtenerMaxImpactosSiguiente() => (nivelActual == 1) ? maxImpactosBoomerangMejorado : maxImpactosBoomerangNivel3;
    public float ObtenerRadioBasketSiguiente() => (nivelActual == 1) ? radioZonaBasketMejorado : radioZonaBasketNivel3;
    public float ObtenerDanoAreaBasketSiguiente() => (nivelActual == 1) ? danoAreaBasketMejorado : danoAreaBasketNivel3;
    public float ObtenerAturdimientoBasketSiguiente() => (nivelActual == 1) ? duracionAturdimientoBasketMejorada : duracionAturdimientoBasketNivel3;
    public float ObtenerAnguloConoExtintorSiguiente() => (nivelActual == 1) ? anguloConoExtintorMejorado : anguloConoExtintorNivel3;
    public float ObtenerDanoTickExtintorSiguiente() => (nivelActual == 1) ? danoPorTickExtintorMejorado : danoPorTickExtintorNivel3;

    void Awake()
    {
        miSpriteRenderer = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
        escalaOriginal = transform.localScale;
        anguloBaseApuntado = transform.eulerAngles.z;

        if (esExtintor)
        {
            anguloConoInicialExtintor = Mathf.Max(1f, anguloConoExtintor);

            if (particulasHumoExtintor == null)
            {
                particulasHumoExtintor = GetComponentInChildren<ParticleSystem>();
            }
            if (particulasHumoExtintor != null)
            {
                anguloShapeInicialExtintor = particulasHumoExtintor.shape.angle;
                particulasHumoExtintor.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        if (prefabParticulasAturdimiento != null && prefabParticulasAturdimiento.transform.IsChildOf(transform))
        {
            particulasAturdimientoSonHijo = true;
            offsetParticulasAturdimiento = (Vector2)(prefabParticulasAturdimiento.transform.position - transform.position);
            instanciaParticulasAturdimiento = prefabParticulasAturdimiento;
            sistemasParticulasAturdimiento = instanciaParticulasAturdimiento.GetComponentsInChildren<ParticleSystem>();

            foreach (ParticleSystem ps in sistemasParticulasAturdimiento)
            {
                if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }

    void OnDestroy()
    {
        if (fuenteAudioExtintor != null)
        {
            Destroy(fuenteAudioExtintor.gameObject);
        }

        if (instanciaParticulasAturdimiento != null && !particulasAturdimientoSonHijo)
        {
            Destroy(instanciaParticulasAturdimiento);
        }
    }

    private void AplicarColorBrillo(Color colorObjetivo)
    {
        if (miSpriteRenderer == null) return;
        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        miSpriteRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(idColor, colorObjetivo);
        miSpriteRenderer.SetPropertyBlock(propBlock);
    }

    public void AplicarAturdimiento(float duracion)
    {
        if (!estaColocado) return;

        // Resetea el contador al completo si ya estaba aturdido (o lo mantiene si tuviera uno mayor)
        tiempoRestanteAturdimiento = Mathf.Max(tiempoRestanteAturdimiento, duracion);

        // Si el extintor estaba en mitad de una ráfaga, la corta al instante
        if (disparandoExtintor)
        {
            if (rutinaExtintor != null)
            {
                StopCoroutine(rutinaExtintor);
                rutinaExtintor = null;
            }

            if (particulasHumoExtintor != null)
            {
                particulasHumoExtintor.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            DetenerSonidoExtintor();

            if (inicializado)
            {
                transform.position = posicionOriginal;
                transform.rotation = Quaternion.Euler(0f, 0f, anguloBaseApuntado);
            }

            disparandoExtintor = false;
        }

        if (rutinaRetroceso != null)
        {
            StopCoroutine(rutinaRetroceso);
            rutinaRetroceso = null;
            if (inicializado) transform.position = posicionOriginal;
        }

        estabaAturdido = true;
        IniciarParticulasAturdimiento();

        if (rutinaMejora == null && !seleccionado && miSpriteRenderer != null)
        {
            AplicarColorBrillo(colorAturdido);
        }
    }

    private void IniciarParticulasAturdimiento()
    {
        if (prefabParticulasAturdimiento == null) return;

        if (instanciaParticulasAturdimiento == null)
        {
            Vector3 centroBase = inicializado ? posicionOriginal : transform.position;
            Vector3 posSpawn = centroBase + new Vector3(offsetParticulasAturdimiento.x, offsetParticulasAturdimiento.y, 0f);
            instanciaParticulasAturdimiento = Instantiate(prefabParticulasAturdimiento, posSpawn, rotacionParticulasAturdimiento);
            sistemasParticulasAturdimiento = instanciaParticulasAturdimiento.GetComponentsInChildren<ParticleSystem>();
        }
        else if (!instanciaParticulasAturdimiento.activeSelf)
        {
            instanciaParticulasAturdimiento.SetActive(true);
        }

        if (sistemasParticulasAturdimiento != null)
        {
            foreach (ParticleSystem ps in sistemasParticulasAturdimiento)
            {
                if (ps != null && !ps.isEmitting)
                {
                    ps.Play(true);
                }
            }
        }
    }

    private void DetenerParticulasAturdimiento()
    {
        if (sistemasParticulasAturdimiento == null) return;

        foreach (ParticleSystem ps in sistemasParticulasAturdimiento)
        {
            if (ps != null)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }

    void LateUpdate()
    {
        if (instanciaParticulasAturdimiento != null)
        {
            Vector3 centroBase = inicializado ? posicionOriginal : transform.position;
            instanciaParticulasAturdimiento.transform.position = centroBase + new Vector3(offsetParticulasAturdimiento.x, offsetParticulasAturdimiento.y, 0f);
            instanciaParticulasAturdimiento.transform.rotation = rotacionParticulasAturdimiento;
        }
    }

    void Update()
    {
        if (!estaColocado) return;

        if (!inicializado)
        {
            posicionOriginal = transform.position;
            escalaOriginal = transform.localScale;
            anguloBaseApuntado = transform.eulerAngles.z;
            temporizadorDisparo = cadenciaFuego;
            inicializado = true;
        }

        if (!listoParaSeleccionar)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
            {
                listoParaSeleccionar = true;
            }
        }
        else
        {
            bool bloqueado = (Time.timeScale == 0f) ||
                             (GestorColocacion.instancia != null && GestorColocacion.instancia.EstaOcupado()) ||
                             (ControladorJuego.instancia != null && (ControladorJuego.instancia.esGameOver || ControladorJuego.instancia.enTransicion));

            if (!bloqueado && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                bool ratonSobreUI = (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());

                if (!ratonSobreUI && Camera.main != null)
                {
                    Vector2 posicionRaton = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                    Collider2D[] tocados = Physics2D.OverlapPointAll(posicionRaton);

                    bool meHanTocado = false;
                    foreach (Collider2D col in tocados)
                    {
                        if (col.transform == this.transform)
                        {
                            meHanTocado = true;
                            break;
                        }
                    }

                    if (meHanTocado)
                    {
                        seleccionado = true;
                        CodigoProfe.BloquearDisparoHastaSoltar();

                        if (GestionMejoras.instancia != null)
                        {
                            GestionMejoras.instancia.SeleccionarAlumno(this);
                        }
                    }
                    else if (seleccionado)
                    {
                        seleccionado = false;

                        if (GestionMejoras.instancia != null)
                        {
                            GestionMejoras.instancia.NotificarDeseleccion(this);
                        }
                    }
                }
            }
        }

        // Gestión del Aturdimiento (Gigante)
        bool aturdidoAhora = false;
        if (tiempoRestanteAturdimiento > 0f)
        {
            tiempoRestanteAturdimiento -= Time.deltaTime;
            if (tiempoRestanteAturdimiento <= 0f)
            {
                tiempoRestanteAturdimiento = 0f;
            }
            else
            {
                aturdidoAhora = true;
            }
        }

        if (seleccionado)
        {
            if (!estabaSeleccionado)
            {
                estabaSeleccionado = true;
                tiempoCosenoSeleccion = 0f;
            }

            if (rutinaMejora == null && miSpriteRenderer != null)
            {
                tiempoCosenoSeleccion += Time.deltaTime * velocidadBrilloSeleccion;
                float ondaCoseno = (1f - Mathf.Cos(tiempoCosenoSeleccion)) * 0.5f;
                Color colorBase = aturdidoAhora ? colorAturdido : Color.white;
                Color colorVerdeFuerte = new Color(0.6f, intensidadBrilloSeleccion, 0.45f, 1f);
                AplicarColorBrillo(Color.Lerp(colorBase, colorVerdeFuerte, ondaCoseno));
            }
        }
        else
        {
            if (estabaSeleccionado)
            {
                estabaSeleccionado = false;
                if (rutinaMejora == null && miSpriteRenderer != null)
                {
                    AplicarColorBrillo(aturdidoAhora ? colorAturdido : Color.white);
                }
            }
            else if (aturdidoAhora)
            {
                if (!estabaAturdido && rutinaMejora == null && miSpriteRenderer != null)
                {
                    AplicarColorBrillo(colorAturdido);
                }
            }
            else if (estabaAturdido)
            {
                if (rutinaMejora == null && miSpriteRenderer != null)
                {
                    AplicarColorBrillo(Color.white);
                }
            }
        }

        if (!aturdidoAhora && estabaAturdido)
        {
            DetenerParticulasAturdimiento();
        }

        estabaAturdido = aturdidoAhora;

        // Mientras está aturdido no puede apuntar (rotación bloqueada) ni atacar
        if (aturdidoAhora) return;

        BuscarObjetivo();

        if (objetivoActual != null)
        {
            ApuntarSmooth();

            if (esExtintor)
            {
                if (!disparandoExtintor)
                {
                    temporizadorDisparo += Time.deltaTime;
                    if (temporizadorDisparo >= cadenciaFuego)
                    {
                        Vector3 direccion = objetivoActual.position - transform.position;
                        float anguloObjetivo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
                        float diferencia = Mathf.Abs(Mathf.DeltaAngle(anguloBaseApuntado, anguloObjetivo));

                        if (diferencia <= 25f)
                        {
                            rutinaExtintor = StartCoroutine(RutinaDisparoExtintor());
                        }
                    }
                }
            }
            else
            {
                temporizadorDisparo += Time.deltaTime;
                if (temporizadorDisparo >= cadenciaFuego)
                {
                    Vector3 direccion = objetivoActual.position - transform.position;
                    float anguloObjetivo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

                    float diferencia = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, anguloObjetivo));

                    if (diferencia <= 25f)
                    {
                        Disparar();
                        temporizadorDisparo = 0f;
                    }
                }
            }
        }
        else if (esExtintor && !disparandoExtintor)
        {
            temporizadorDisparo = Mathf.Min(temporizadorDisparo + Time.deltaTime, cadenciaFuego);
        }
    }

    public void AplicarMejora()
    {
        if (EstaAlMaximo()) return;

        if (rutinaMejora != null) StopCoroutine(rutinaMejora);
        transform.localScale = escalaOriginal;

        TipoAlumno tipo = ObtenerTipoAlumno();

        if (nivelActual == 1)
        {
            nivelActual = 2;
            rangoAtaque = rangoMejorado;
            cadenciaFuego = cadenciaMejorada;
            danoProyectil = danoMejorado;

            if (tipo == TipoAlumno.Hielo && zonaImpactoHieloMejorada > 0f)
            {
                zonaImpactoHielo = zonaImpactoHieloMejorada;
            }
            else if (tipo == TipoAlumno.Boomerang && maxImpactosBoomerangMejorado > 0)
            {
                maxImpactosBoomerang = maxImpactosBoomerangMejorado;
            }
            else if (tipo == TipoAlumno.Basket)
            {
                if (radioZonaBasketMejorado > 0f) radioZonaBasket = radioZonaBasketMejorado;
                if (danoAreaBasketMejorado > 0f) danoAreaBasket = danoAreaBasketMejorado;
                if (duracionAturdimientoBasketMejorada > 0f) duracionAturdimientoBasket = duracionAturdimientoBasketMejorada;
            }
            else if (tipo == TipoAlumno.Extintor)
            {
                if (anguloConoExtintorMejorado > 0f) anguloConoExtintor = anguloConoExtintorMejorado;
                if (danoPorTickExtintorMejorado > 0f) danoPorTickExtintor = danoPorTickExtintorMejorado;
                ActualizarConoParticulasExtintor();
            }

            if (prefabFlechaMejora != null)
            {
                GameObject flecha = Instantiate(prefabFlechaMejora, transform);
                flechaInstanciada = flecha.GetComponent<codigoFlechitaMejora>();
                if (flechaInstanciada != null)
                {
                    flechaInstanciada.Inicializar(posicionOriginal, escalaOriginal);
                }
            }
        }
        else if (nivelActual == 2)
        {
            nivelActual = 3;
            rangoAtaque = rangoMejoradoNivel3;
            cadenciaFuego = cadenciaMejoradaNivel3;
            danoProyectil = danoMejoradoNivel3;

            if (tipo == TipoAlumno.Hielo && zonaImpactoHieloMejoradaNivel3 > 0f)
            {
                zonaImpactoHielo = zonaImpactoHieloMejoradaNivel3;
            }
            else if (tipo == TipoAlumno.Boomerang && maxImpactosBoomerangNivel3 > 0)
            {
                maxImpactosBoomerang = maxImpactosBoomerangNivel3;
            }
            else if (tipo == TipoAlumno.Basket)
            {
                if (radioZonaBasketNivel3 > 0f) radioZonaBasket = radioZonaBasketNivel3;
                if (danoAreaBasketNivel3 > 0f) danoAreaBasket = danoAreaBasketNivel3;
                if (duracionAturdimientoBasketNivel3 > 0f) duracionAturdimientoBasket = duracionAturdimientoBasketNivel3;
            }
            else if (tipo == TipoAlumno.Extintor)
            {
                if (anguloConoExtintorNivel3 > 0f) anguloConoExtintor = anguloConoExtintorNivel3;
                if (danoPorTickExtintorNivel3 > 0f) danoPorTickExtintor = danoPorTickExtintorNivel3;
                ActualizarConoParticulasExtintor();
            }

            if (flechaInstanciada == null && prefabFlechaMejora != null)
            {
                GameObject flecha = Instantiate(prefabFlechaMejora, transform);
                flechaInstanciada = flecha.GetComponent<codigoFlechitaMejora>();
                if (flechaInstanciada != null)
                {
                    flechaInstanciada.Inicializar(posicionOriginal, escalaOriginal);
                }
            }

            if (flechaInstanciada != null)
            {
                flechaInstanciada.CambiarASpriteNivel3();
            }
        }

        if (sonidoMejora != null)
        {
            GameObject audioTemporal = new GameObject("Sonido_MejoraAlumno");
            AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();

            fuenteAudio.clip = sonidoMejora;
            fuenteAudio.spatialBlend = 0f;
            fuenteAudio.volume = ControladorJuego.volumenSFXGuardado;

            fuenteAudio.Play();
            Destroy(audioTemporal, sonidoMejora.length + 0.1f);
        }

        rutinaMejora = StartCoroutine(EfectoVisualMejora());
    }

    private void ActualizarConoParticulasExtintor()
    {
        if (particulasHumoExtintor == null || anguloConoInicialExtintor <= 0f) return;

        var shape = particulasHumoExtintor.shape;
        float factor = anguloConoExtintor / anguloConoInicialExtintor;
        shape.angle = Mathf.Clamp(anguloShapeInicialExtintor * factor, 1f, 89f);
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
            Color colorDestino = (tiempoRestanteAturdimiento > 0f) ? colorAturdido : Color.white;
            AplicarColorBrillo(Color.Lerp(colorAzulFuerte, colorDestino, t));
            yield return null;
        }

        transform.localScale = escalaOriginal;
        AplicarColorBrillo((tiempoRestanteAturdimiento > 0f) ? colorAturdido : Color.white);

        tiempoCosenoSeleccion = 0f;
        rutinaMejora = null;
    }

    void BuscarObjetivo()
    {
        Collider2D[] detectados = Physics2D.OverlapCircleAll(posicionOriginal != Vector3.zero ? posicionOriginal : transform.position, rangoAtaque);

        float mayorProgreso = -1f;
        Transform mejorObjetivo = null;

        foreach (Collider2D col in detectados)
        {
            codigoExamen enemigo = col.GetComponent<codigoExamen>();

            if (enemigo != null && enemigo.vida > 0 && !enemigo.esInvisible)
            {
                if (enemigo.distanciaRecorrida > mayorProgreso)
                {
                    mayorProgreso = enemigo.distanciaRecorrida;
                    mejorObjetivo = enemigo.transform;
                }
            }
        }
        objetivoActual = mejorObjetivo;
    }

    void ApuntarSmooth()
    {
        Vector3 origen = inicializado ? posicionOriginal : transform.position;
        Vector3 direccion = objetivoActual.position - origen;
        float anguloObjetivo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

        if (esExtintor)
        {
            float diferencia = Mathf.DeltaAngle(anguloBaseApuntado, anguloObjetivo);
            anguloBaseApuntado += diferencia * velocidadGiro * Time.deltaTime;

            if (!disparandoExtintor)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, anguloBaseApuntado);
            }
        }
        else
        {
            float anguloActual = transform.eulerAngles.z;
            float diferencia = Mathf.DeltaAngle(anguloActual, anguloObjetivo);
            float nuevoAngulo = anguloActual + (diferencia * velocidadGiro * Time.deltaTime);

            transform.rotation = Quaternion.Euler(0, 0, nuevoAngulo);
        }
    }

    IEnumerator RutinaDisparoExtintor()
    {
        disparandoExtintor = true;

        if (particulasHumoExtintor != null)
        {
            particulasHumoExtintor.Play(true);
        }

        IniciarSonidoExtintor();

        float intervaloSeguro = Mathf.Max(0.01f, intervaloDanoExtintor);
        int totalTicks = Mathf.Max(1, Mathf.FloorToInt((duracionRafagaExtintor + 0.0001f) / intervaloSeguro));
        int ticksAplicados = 0;

        float tiempoTranscurrido = 0f;
        float siguienteTick = intervaloSeguro;

        while (tiempoTranscurrido < duracionRafagaExtintor)
        {
            tiempoTranscurrido += Time.deltaTime;

            float rad = anguloBaseApuntado * Mathf.Deg2Rad;
            Vector3 dirBase = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            float pulsoRetroceso = (1f - Mathf.Cos(tiempoTranscurrido * velocidadRetrocesoExtintor)) * 0.5f;

            transform.rotation = Quaternion.Euler(0f, 0f, anguloBaseApuntado);
            transform.position = posicionOriginal - (dirBase * (pulsoRetroceso * fuerzaRetroceso));

            if (fuenteAudioExtintor != null)
            {
                fuenteAudioExtintor.volume = ControladorJuego.volumenSFXGuardado;
            }

            while (ticksAplicados < totalTicks && tiempoTranscurrido >= siguienteTick)
            {
                ticksAplicados++;
                siguienteTick = (ticksAplicados + 1) * intervaloSeguro;
                AplicarDanoConoExtintor(rangoAtaque, danoPorTickExtintor);
            }

            yield return null;
        }

        while (ticksAplicados < totalTicks)
        {
            ticksAplicados++;
            AplicarDanoConoExtintor(rangoAtaque, danoPorTickExtintor);
        }

        if (particulasHumoExtintor != null)
        {
            particulasHumoExtintor.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        DetenerSonidoExtintor();

        transform.position = posicionOriginal;
        transform.rotation = Quaternion.Euler(0f, 0f, anguloBaseApuntado);

        temporizadorDisparo = 0f;
        disparandoExtintor = false;
        rutinaExtintor = null;
    }

    private void AplicarDanoConoExtintor(float alcanceActual, float danoTick)
    {
        float rad = anguloBaseApuntado * Mathf.Deg2Rad;
        Vector2 direccionCono = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        float mitadAngulo = anguloConoExtintor * 0.5f;

        Collider2D[] candidatos = Physics2D.OverlapCircleAll(posicionOriginal, alcanceActual + 0.25f);
        HashSet<codigoExamen> yaGolpeados = new HashSet<codigoExamen>();

        foreach (Collider2D col in candidatos)
        {
            if (!col.CompareTag("Examen")) continue;

            codigoExamen enemigo = col.GetComponent<codigoExamen>();
            if (enemigo == null) enemigo = col.GetComponentInParent<codigoExamen>();
            if (enemigo == null || enemigo.vida <= 0 || enemigo.esInvisible || yaGolpeados.Contains(enemigo)) continue;

            Vector2 haciaEnemigo = (Vector2)(enemigo.transform.position - posicionOriginal);
            float distancia = haciaEnemigo.magnitude;

            if (distancia > alcanceActual + 0.25f) continue;

            float angulo = (distancia > 0.001f) ? Vector2.Angle(direccionCono, haciaEnemigo) : 0f;

            if (angulo <= mitadAngulo || (distancia <= 0.65f && Vector2.Dot(direccionCono, haciaEnemigo.normalized) > 0f))
            {
                yaGolpeados.Add(enemigo);
                enemigo.RecibirImpacto(danoTick);
            }
        }
    }

    private void IniciarSonidoExtintor()
    {
        if (MenuPrincipal.instancia != null || sonidoExtintor == null) return;

        DetenerSonidoExtintor();

        GameObject audioTemporal = new GameObject("Sonido_Extintor");
        fuenteAudioExtintor = audioTemporal.AddComponent<AudioSource>();
        fuenteAudioExtintor.clip = sonidoExtintor;
        fuenteAudioExtintor.spatialBlend = 0f;
        fuenteAudioExtintor.loop = false;
        fuenteAudioExtintor.volume = ControladorJuego.volumenSFXGuardado;
        fuenteAudioExtintor.Play();
    }

    private void DetenerSonidoExtintor()
    {
        if (fuenteAudioExtintor != null)
        {
            fuenteAudioExtintor.Stop();
            Destroy(fuenteAudioExtintor.gameObject);
            fuenteAudioExtintor = null;
        }
    }

    void Disparar()
    {
        GameObject lapizDisparado = Instantiate(proyectilPrefab, transform.position, transform.rotation);
        CodigoLapiz scriptLapiz = lapizDisparado.GetComponent<CodigoLapiz>();

        if (scriptLapiz != null)
        {
            TipoAlumno tipo = ObtenerTipoAlumno();

            scriptLapiz.daño = danoProyectil;
            scriptLapiz.radioZonaHielo = (tipo == TipoAlumno.Hielo) ? zonaImpactoHielo : 0f;

            if (tipo == TipoAlumno.Boomerang && maxImpactosBoomerang > 0)
            {
                scriptLapiz.maxImpactosPorTramo = maxImpactosBoomerang;
            }

            if (tipo == TipoAlumno.Basket)
            {
                scriptLapiz.radioZonaBasket = radioZonaBasket;
                scriptLapiz.danoAreaBasket = danoAreaBasket;
                scriptLapiz.duracionAturdimientoBasket = duracionAturdimientoBasket;
            }

            scriptLapiz.AsignarOrigen(this.transform);
            scriptLapiz.AsignarObjetivo(objetivoActual);
        }

        if (rutinaRetroceso != null) StopCoroutine(rutinaRetroceso);
        rutinaRetroceso = StartCoroutine(EfectoRetrocesoVisual());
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

    private void OnDrawGizmosSelected()
    {
        if (Object.FindAnyObjectByType<MenuPrincipal>() == null)
        {
            Gizmos.color = new Color(1f, 0.3f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, rangoAtaque);

            if (esExtintor)
            {
                Gizmos.color = new Color(0.85f, 0.95f, 1f, 0.9f);
                float baseAng = transform.eulerAngles.z;
                float mitad = anguloConoExtintor * 0.5f;

                Vector3 dirIzq = Quaternion.Euler(0f, 0f, baseAng + mitad) * Vector3.right;
                Vector3 dirDer = Quaternion.Euler(0f, 0f, baseAng - mitad) * Vector3.right;

                Gizmos.DrawLine(transform.position, transform.position + dirIzq * rangoAtaque);
                Gizmos.DrawLine(transform.position, transform.position + dirDer * rangoAtaque);
            }
        }
    }
}