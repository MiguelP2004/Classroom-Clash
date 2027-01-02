using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class codigoExamen : MonoBehaviour
{
    [Header("Estadísticas")]
    public float vida = 4f; 
    protected float vidaMaxima;
    public float velocidad = 1.2f; 
    protected float velocidadOriginal;
    protected bool estaMuriendo = false;
    public float energiaRecibida = 3f;
    public int restarVidas = 1;

    [Header("Vida")]
    public GameObject canvasBarraVida;
    public Image imagenRellenoVida;
    public Color colorVidaLleno = Color.green;
    public Color colorVidaVacio = Color.red;

    [Header("Balanceo")]
    public float inclinacionMaxima = 7f;
    public float velocidadBalanceo = 3f;
    protected float tiempoBalanceo = 0f;
    
    protected float duracionGolpe = 0.15f;
    protected float tiempoDesvanecer = 0.5f;

    [Header("Efecto Hielo")]
    public ParticleSystem particulasHielo;
    public AudioClip sonidoCongelacion;
    protected bool congelado = false;
    protected float tiempoRestanteCongelacion = 0f;
    protected Color colorCongelado = new Color(0f, 171f / 255f, 1f, 1f);
    private static int ultimoFrameSonidoCongelacion = -1;
    protected virtual float IntensidadColorCongelado => 0.65f;
    protected virtual float FactorVelocidadCongelado => 0.5f;

    [Header("Congelación Total (Nevera)")]
    public GameObject bloqueHielo;
    public GameObject prefabParticulasRomperHielo;
    protected float tiempoRestanteCongelacionTotal = 0f;
    protected Vector3 offsetBloqueHielo;
    protected float escalaOriginalBloqueX = 1f;

    protected float tiempoRestanteAturdimiento = 0f;

    [Header("Científico")]
    public bool esCientifico = false;
    public GameObject prefabParticulasTeleport;
    public AudioClip sonidoTeleport;

    [Header("Escudo")]
    public bool esEscudo = false;

    [Header("Gigante")]
    public bool esGigante = false;
    public float offsetAlturaCamino = 0f;
    public AudioClip sonidoAparicionGigante;
    public AudioClip sonidoInicioGolpeGigante;
    public AudioClip sonidoImpactoGolpeGigante;
    public GameObject prefabParticulasGolpeGigante;
    private float momentoImpactoGolpe = 0.656f;
    private float rangoDeteccionGigante = 0.75f;
    private float radioImpactoGigante = 1.25f;
    private float duracionAturdimientoGigante = 4f;
    private float cooldownGolpeGigante = 0f;

    [HideInInspector] public bool esInvisible = false;

    [Header("Sombra")]
    public GameObject prefabSombra;

    [HideInInspector]
    public float distanciaRecorrida = 0f; 

    protected EdgeCollider2D ruta;
    protected int indicePuntoActual = 0;
    protected Vector3 desvioCamino;
    protected float escalaOriginalX;
    protected float escalaOriginalBarraX = 1f;
    protected bool mirandoAtras = false;
    protected float rotacionZAnimacion = 0f;

    protected SpriteRenderer[] todosLosSprites;
    protected Collider2D[] todosLosColliders;
    protected Color[] coloresBase;
    protected Coroutine rutinaGolpe;
    private Coroutine rutinaCientifico;
    private Coroutine rutinaGigante;
    protected Animator miAnimator;
    protected SombraExamen scriptSombra;
    protected bool haciendoAnimacion = false;
    protected string tagOriginal = "Examen";

    protected generacionExamenes generador;

    protected virtual bool EstaInmovilizado()
    {
        return tiempoRestanteCongelacionTotal > 0f || tiempoRestanteAturdimiento > 0f;
    }

    protected virtual void Awake()
    {
        vidaMaxima = vida;
        velocidadOriginal = velocidad;
        tagOriginal = gameObject.tag;
        escalaOriginalX = transform.localScale.x;
        if (canvasBarraVida != null) escalaOriginalBarraX = canvasBarraVida.transform.localScale.x;

        // Autodetecta bloqueHielo si no se asignó manualmente y guarda su offset/escala antes de desactivarlo
        if (bloqueHielo == null)
        {
            Transform tBloque = transform.Find("bloqueHielo");
            if (tBloque != null) bloqueHielo = tBloque.gameObject;
        }
        if (bloqueHielo != null)
        {
            offsetBloqueHielo = bloqueHielo.transform.position - transform.position;
            escalaOriginalBloqueX = bloqueHielo.transform.localScale.x;
            bloqueHielo.SetActive(false); // Desactivado antes de GetComponentsInChildren para excluirlo de todosLosSprites
        }

        if (esGigante)
        {
            if (prefabParticulasGolpeGigante == null)
            {
                Transform tGolpe = transform.Find("golpeTierra");
                if (tGolpe != null) prefabParticulasGolpeGigante = tGolpe.gameObject;
            }

            if (prefabParticulasGolpeGigante != null && prefabParticulasGolpeGigante.transform.IsChildOf(transform))
            {
                prefabParticulasGolpeGigante.SetActive(false);
            }
        }

        desvioCamino = new Vector3(
            Random.Range(-0.1f, 0.1f),
            Random.Range(-0.2f, 0.2f) + offsetAlturaCamino,
            0f
        );

        cooldownGolpeGigante = 15f + Mathf.Round(Random.Range(-3f, 3f));

        todosLosSprites = GetComponentsInChildren<SpriteRenderer>();
        todosLosColliders = GetComponentsInChildren<Collider2D>();
        miAnimator = GetComponent<Animator>();
        if (miAnimator == null) miAnimator = GetComponentInChildren<Animator>();

        // Desactivamos el Animator al caminar para que no interfiera con el balanceo
        if ((esCientifico || esGigante) && miAnimator != null) miAnimator.enabled = false;

        coloresBase = new Color[todosLosSprites.Length];
        for (int i = 0; i < todosLosSprites.Length; i++)
        {
            coloresBase[i] = todosLosSprites[i].color;
        }

        if (canvasBarraVida != null) canvasBarraVida.SetActive(false);
        if (particulasHielo != null) particulasHielo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    protected virtual void Start()
    {
        CrearSombra();

        if (esCientifico)
        {
            rutinaCientifico = StartCoroutine(RutinaCientifico());
        }

        if (esGigante)
        {
            ReproducirSonido(sonidoAparicionGigante, "Sonido_AparicionGigante");
            rutinaGigante = StartCoroutine(RutinaGigante());
        }
    }

    protected virtual void CrearSombra()
    {
        if (prefabSombra != null && todosLosSprites.Length > 0)
        {
            GameObject miSombra = Instantiate(prefabSombra, transform.position, Quaternion.identity);
            scriptSombra = miSombra.GetComponent<SombraExamen>();
            
            if (scriptSombra != null)
            {
                scriptSombra.Inicializar(this.transform, todosLosSprites[0], esGigante);
            }
        }
    }

    protected virtual void OnDestroy()
    {
        if (scriptSombra != null)
        {
            Destroy(scriptSombra.gameObject);
        }
    }

    public void AsignarGenerador(generacionExamenes g)
    {
        generador = g;
    }

    public void AsignarRuta(EdgeCollider2D nuevaRuta)
    {
        ruta = nuevaRuta;

        if (ruta != null && ruta.pointCount > 0)
        {
            Vector3 puntoInicio = ruta.transform.TransformPoint(ruta.points[0]) + desvioCamino;
            puntoInicio.z = 0f;
            transform.position = puntoInicio;
            indicePuntoActual = (ruta.pointCount > 1) ? 1 : 0;
        }
        else
        {
            indicePuntoActual = 0;
        }
    }

    public void EstablecerVelocidad(float nuevaVelocidad)
    {
        velocidad = nuevaVelocidad;
        velocidadOriginal = nuevaVelocidad;
    }

    protected void ActualizarOrientacion(Vector3 desplazamiento)
    {
        float dist = desplazamiento.magnitude;
        if (dist <= 0.0001f) return;
        float dirX = desplazamiento.x / dist;

        if (dirX < -0.15f && !mirandoAtras)
        {
            mirandoAtras = true;
            AplicarOrientacion();
        }
        else if (dirX > 0.15f && mirandoAtras)
        {
            mirandoAtras = false;
            AplicarOrientacion();
        }
    }

    protected void OrientarHaciaObjetivo(Vector3 posicionObjetivo)
    {
        float diferenciaX = posicionObjetivo.x - transform.position.x;
        if (Mathf.Abs(diferenciaX) <= 0.01f) return;

        bool objetivoALaIzquierda = diferenciaX < 0f;
        if (mirandoAtras != objetivoALaIzquierda)
        {
            mirandoAtras = objetivoALaIzquierda;
            AplicarOrientacion();
        }
    }

    protected virtual void AplicarOrientacion()
    {
        Vector3 escala = transform.localScale;
        escala.x = mirandoAtras ? -escalaOriginalX : escalaOriginalX;
        transform.localScale = escala;

        if (canvasBarraVida != null)
        {
            Vector3 escalaBarra = canvasBarraVida.transform.localScale;
            escalaBarra.x = mirandoAtras ? -escalaOriginalBarraX : escalaOriginalBarraX;
            canvasBarraVida.transform.localScale = escalaBarra;
        }

        if (bloqueHielo != null)
        {
            Vector3 escalaBloque = bloqueHielo.transform.localScale;
            escalaBloque.x = mirandoAtras ? -escalaOriginalBloqueX : escalaOriginalBloqueX;
            bloqueHielo.transform.localScale = escalaBloque;
        }
    }

    protected void ActualizarTransformBloqueHielo()
    {
        if (bloqueHielo == null || !bloqueHielo.activeSelf) return;

        // Se mantiene siempre recto y clavado en los pies del padre, ignorando su rotación
        bloqueHielo.transform.rotation = Quaternion.identity;
        bloqueHielo.transform.position = transform.position + offsetBloqueHielo;
    }

    protected void EstablecerAnimacionEspecial(bool activa)
    {
        haciendoAnimacion = activa;
        tiempoBalanceo = 0f;
        rotacionZAnimacion = 0f;
        transform.rotation = Quaternion.identity;
    }

    protected float ObtenerDuracionAnimacion(string nombreEstado)
    {
        if (miAnimator == null) return 0f;

        AnimatorStateInfo info = miAnimator.GetCurrentAnimatorStateInfo(0);
        if (info.IsName(nombreEstado) && info.length > 0.01f)
        {
            return info.length;
        }

        if (miAnimator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in miAnimator.runtimeAnimatorController.animationClips)
            {
                if (clip != null && clip.name == nombreEstado && clip.length > 0.01f)
                {
                    return clip.length;
                }
            }
        }

        return 0.5f;
    }

    protected virtual void Update()
    {
        if (estaMuriendo) return;

        // Gestión de Congelación Total (Nevera)
        if (tiempoRestanteCongelacionTotal > 0f)
        {
            tiempoRestanteCongelacionTotal -= Time.deltaTime;
            if (tiempoRestanteCongelacionTotal <= 0f)
            {
                TerminarCongelacionTotal();
            }
        }
        // Gestión del Hielo (ralentización): solo descuenta cuando termina la congelación total
        else if (congelado)
        {
            tiempoRestanteCongelacion -= Time.deltaTime;
            if (tiempoRestanteCongelacion <= 0f)
            {
                Descongelar();
            }
        }

        // Mientras es invisible no camina ni puede cruzar la meta
        if (esInvisible) return;

        // Gestión del Aturdimiento: se queda totalmente quieto
        if (tiempoRestanteAturdimiento > 0f)
        {
            tiempoRestanteAturdimiento = Mathf.Max(0f, tiempoRestanteAturdimiento - Time.deltaTime);
            return;
        }

        // Si está con congelación total no puede moverse
        if (tiempoRestanteCongelacionTotal > 0f) return;

        // Se para obligatoriamente durante cualquier animación especial
        if (haciendoAnimacion) return;

        // Movimiento
        if (ruta != null && ruta.pointCount > 0 && indicePuntoActual < ruta.pointCount)
        {
            Vector3 puntoDestino = ruta.transform.TransformPoint(ruta.points[indicePuntoActual]) + desvioCamino;
            puntoDestino.z = 0f;

            Vector3 posAnterior = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, puntoDestino, velocidad * Time.deltaTime);
            Vector3 desplazamiento = transform.position - posAnterior;
            distanciaRecorrida += desplazamiento.magnitude;

            ActualizarOrientacion(desplazamiento);

            if (Vector2.Distance(transform.position, puntoDestino) < 0.05f)
            {
                indicePuntoActual++;
            }
        }
        else
        {
            Vector3 movimiento = Vector3.right * velocidad * Time.deltaTime;
            transform.Translate(movimiento, Space.World);
            distanciaRecorrida += movimiento.magnitude;
            ActualizarOrientacion(movimiento);
        }

        if (transform.position.x > 9.3f)
        {
            estaMuriendo = true;
            if (rutinaCientifico != null) StopCoroutine(rutinaCientifico);
            if (rutinaGigante != null) StopCoroutine(rutinaGigante);
            if (ControladorJuego.instancia != null)
            {
                ControladorJuego.instancia.RestarVida(restarVidas);
            }
            if (GestorTutorial.instancia != null)
            {
                GestorTutorial.instancia.RegistrarMuerteExamen();
            }
            if (generador != null)
            {
                generador.EnemigoEliminado();
            }
            Destroy(gameObject);
            return;
        }
    }

    protected virtual void LateUpdate()
    {
        if (estaMuriendo || esInvisible) return;

        if (!haciendoAnimacion && !EstaInmovilizado())
        {
            tiempoBalanceo += Time.deltaTime;
            float anguloActual = inclinacionMaxima * Mathf.Sin(tiempoBalanceo * velocidadBalanceo);
            transform.rotation = Quaternion.Euler(0, 0, mirandoAtras ? -anguloActual : anguloActual);
        }
        else if (haciendoAnimacion && mirandoAtras)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, -rotacionZAnimacion);
        }

        if (canvasBarraVida != null && canvasBarraVida.activeSelf)
        {
            canvasBarraVida.transform.rotation = Quaternion.identity;
        }

        ActualizarTransformBloqueHielo();
    }

    private IEnumerator RutinaCientifico()
    {
        float tiempoEspera = 1.5f + Random.Range(0f, 1f);

        while (!estaMuriendo)
        {
            float transcurrido = 0f;
            while (transcurrido < tiempoEspera)
            {
                if (estaMuriendo) yield break;
                if (!EstaInmovilizado())
                {
                    transcurrido += Time.deltaTime;
                }
                yield return null;
            }

            while (EstaInmovilizado())
            {
                if (estaMuriendo) yield break;
                yield return null;
            }

            if (estaMuriendo) yield break;

            // 1. Se para recto y reproduce la animación entera hacia adelante (0 -> 1)
            EstablecerAnimacionEspecial(true);
            float duracionAnim = 0.5f;

            if (miAnimator != null)
            {
                miAnimator.enabled = true;
                miAnimator.speed = 1f;
                miAnimator.Play("Teleport", 0, 0f);
                miAnimator.Update(0f);
                rotacionZAnimacion = transform.localEulerAngles.z;
                duracionAnim = ObtenerDuracionAnimacion("Teleport");
                miAnimator.speed = 0f;

                float progreso = 0f;
                while (progreso < 1f)
                {
                    yield return null;
                    if (estaMuriendo) yield break;

                    // Si está congelado total o aturdido (Basket), la animación queda pausada exactamente en este frame
                    if (EstaInmovilizado()) continue;

                    float factorVel = congelado ? 0.6f : 1f;
                    progreso += (Time.deltaTime * factorVel) / duracionAnim;

                    miAnimator.Play("Teleport", 0, Mathf.Clamp01(progreso));
                    miAnimator.Update(0f);
                    rotacionZAnimacion = transform.localEulerAngles.z;
                }
            }

            if (estaMuriendo) yield break;

            if (miAnimator != null) miAnimator.enabled = false;
            InstanciarParticulasTeleport(transform.position);
            ReproducirSonidoTeleport();
            EstablecerVisibilidad(false);

            AvanzarPorRuta(5f + Random.Range(0f, 1f));

            float tiempoOculto = 0f;
            while (tiempoOculto < 1f)
            {
                if (estaMuriendo) yield break;
                tiempoOculto += Time.deltaTime;
                yield return null;
            }

            if (estaMuriendo) yield break;

            // 3. Reaparece parado y reproduce exactamente la misma animación al revés (1 -> 0)
            EstablecerVisibilidad(true);
            InstanciarParticulasTeleport(transform.position);
            ReproducirSonidoTeleport();

            if (miAnimator != null)
            {
                miAnimator.enabled = true;
                miAnimator.speed = 0f;
                miAnimator.Play("Teleport", 0, 1f);
                miAnimator.Update(0f);
                rotacionZAnimacion = transform.localEulerAngles.z;

                float progreso = 1f;
                while (progreso > 0f)
                {
                    yield return null;
                    if (estaMuriendo) yield break;

                    // Si está congelado total o aturdido (Basket), la animación queda pausada exactamente en este frame
                    if (EstaInmovilizado()) continue;

                    float factorVel = congelado ? 0.6f : 1f;
                    progreso -= (Time.deltaTime * factorVel) / duracionAnim;

                    miAnimator.Play("Teleport", 0, Mathf.Clamp01(progreso));
                    miAnimator.Update(0f);
                    rotacionZAnimacion = transform.localEulerAngles.z;
                }

                miAnimator.enabled = false;
            }

            // Vuelve al balanceo normal empezando exactamente recto desde 0 grados
            EstablecerAnimacionEspecial(false);
            tiempoEspera = 3.5f + Random.Range(0f, 1f);
        }
    }

    private IEnumerator RutinaGigante()
    {
        while (!estaMuriendo)
        {
            CodigoAlumno alumnoDetectado = null;

            // Espera a estar activo y detectar algún alumno colocado dentro de su rango
            while (EstaInmovilizado() || esInvisible || (alumnoDetectado = ObtenerAlumnoEnRangoGigante()) == null)
            {
                if (estaMuriendo) yield break;
                yield return null;
            }

            if (estaMuriendo) yield break;

            // Guarda la orientación del recorrido y se gira hacia el alumno detectado para el golpe
            bool mirandoAtrasAntesDelGolpe = mirandoAtras;
            OrientarHaciaObjetivo(alumnoDetectado.transform.position);

            // Se para, corta balanceo y arranca desde rotación 0
            EstablecerAnimacionEspecial(true);
            ReproducirSonido(sonidoInicioGolpeGigante, "Sonido_InicioGolpeGigante");

            float duracionAnim = 0.8f;
            bool impactoAplicado = false;

            if (miAnimator != null)
            {
                miAnimator.enabled = true;
                miAnimator.speed = 1f;
                miAnimator.Play("GolpeGigante", 0, 0f);
                miAnimator.Update(0f);
                rotacionZAnimacion = transform.localEulerAngles.z;

                if (mirandoAtras)
                {
                    transform.localRotation = Quaternion.Euler(0f, 0f, -rotacionZAnimacion);
                }

                duracionAnim = ObtenerDuracionAnimacion("GolpeGigante");
                miAnimator.speed = 0f;

                float progreso = 0f;
                while (progreso < 1f)
                {
                    yield return null;
                    if (estaMuriendo) yield break;

                    // Si está congelado total o aturdido (Basket), la animación queda pausada exactamente en este frame
                    if (EstaInmovilizado()) continue;

                    float factorVel = congelado ? 0.6f : 1f;
                    progreso += (Time.deltaTime * factorVel) / duracionAnim;

                    miAnimator.Play("GolpeGigante", 0, Mathf.Clamp01(progreso));
                    miAnimator.Update(0f);
                    rotacionZAnimacion = transform.localEulerAngles.z;

                    if (mirandoAtras)
                    {
                        transform.localRotation = Quaternion.Euler(0f, 0f, -rotacionZAnimacion);
                    }

                    if (!impactoAplicado && progreso >= momentoImpactoGolpe)
                    {
                        impactoAplicado = true;
                        EjecutarGolpeGigante(alumnoDetectado);
                    }
                }

                miAnimator.enabled = false;
            }
            else
            {
                // Respaldo mientras todavía no tenga Animator asignado
                float progreso = 0f;
                while (progreso < 1f)
                {
                    yield return null;
                    if (estaMuriendo) yield break;

                    if (EstaInmovilizado()) continue;

                    float factorVel = congelado ? 0.6f : 1f;
                    progreso += (Time.deltaTime * factorVel) / duracionAnim;

                    if (!impactoAplicado && progreso >= momentoImpactoGolpe)
                    {
                        impactoAplicado = true;
                        EjecutarGolpeGigante(alumnoDetectado);
                    }
                }
            }

            if (estaMuriendo) yield break;

            if (!impactoAplicado)
            {
                EjecutarGolpeGigante(alumnoDetectado);
            }

            // Recupera la orientación que llevaba por el recorrido antes de volver a caminar
            if (mirandoAtras != mirandoAtrasAntesDelGolpe)
            {
                mirandoAtras = mirandoAtrasAntesDelGolpe;
                AplicarOrientacion();
            }

            // Vuelve al balanceo normal desde 0 grados
            EstablecerAnimacionEspecial(false);

            // Cooldown entre golpes (se pausa si está congelado total o aturdido)
            float transcurrido = 0f;
            while (transcurrido < cooldownGolpeGigante)
            {
                if (estaMuriendo) yield break;
                if (!EstaInmovilizado())
                {
                    transcurrido += Time.deltaTime;
                }
                yield return null;
            }
        }
    }

    private CodigoAlumno ObtenerAlumnoEnRangoGigante()
    {
        Collider2D[] detectados = Physics2D.OverlapCircleAll(transform.position, rangoDeteccionGigante);
        CodigoAlumno masCercano = null;
        float menorDistSqr = float.MaxValue;

        foreach (Collider2D col in detectados)
        {
            CodigoAlumno alumno = col.GetComponent<CodigoAlumno>();
            if (alumno == null) alumno = col.GetComponentInParent<CodigoAlumno>();

            if (alumno != null && alumno.estaColocado)
            {
                float distSqr = ((Vector2)(alumno.transform.position - transform.position)).sqrMagnitude;
                if (distSqr < menorDistSqr)
                {
                    menorDistSqr = distSqr;
                    masCercano = alumno;
                }
            }
        }

        return masCercano;
    }

    private void EjecutarGolpeGigante(CodigoAlumno alumnoPrincipal = null)
    {
        ReproducirSonido(sonidoImpactoGolpeGigante, "Sonido_ImpactoGolpeGigante");

        if (prefabParticulasGolpeGigante != null)
        {
            Vector3 posicionEfecto = prefabParticulasGolpeGigante.transform.IsChildOf(transform)
                ? prefabParticulasGolpeGigante.transform.position
                : transform.position;

            InstanciarParticulasGolpeGigante(posicionEfecto);
        }

        if (ControladorJuego.instancia != null)
        {
            ControladorJuego.instancia.SacudirCamara(0.25f, 0.3f);
        }

        Collider2D[] detectados = Physics2D.OverlapCircleAll(transform.position, radioImpactoGigante);
        HashSet<CodigoAlumno> alumnosGolpeados = new HashSet<CodigoAlumno>();

        if (alumnoPrincipal != null && alumnoPrincipal.estaColocado)
        {
            alumnosGolpeados.Add(alumnoPrincipal);
            alumnoPrincipal.AplicarAturdimiento(duracionAturdimientoGigante);
        }

        foreach (Collider2D col in detectados)
        {
            CodigoAlumno alumno = col.GetComponent<CodigoAlumno>();
            if (alumno == null) alumno = col.GetComponentInParent<CodigoAlumno>();

            if (alumno != null && alumno.estaColocado && !alumnosGolpeados.Contains(alumno))
            {
                alumnosGolpeados.Add(alumno);
                alumno.AplicarAturdimiento(duracionAturdimientoGigante);
            }
        }
    }

    private void InstanciarParticulasGolpeGigante(Vector3 posicion)
    {
        if (prefabParticulasGolpeGigante == null) return;

        GameObject efecto = Instantiate(prefabParticulasGolpeGigante, posicion, Quaternion.identity);
        efecto.SetActive(true);

        ParticleSystem[] sistemas = efecto.GetComponentsInChildren<ParticleSystem>(true);

        float tiempoDestruccion = 2f;
        if (sistemas.Length > 0)
        {
            tiempoDestruccion = 0f;
            foreach (ParticleSystem ps in sistemas)
            {
                ps.gameObject.SetActive(true);
                ps.Clear(true);
                ps.Play();
                float duracion = ps.main.duration + ps.main.startLifetime.constantMax + 0.5f;
                if (duracion > tiempoDestruccion) tiempoDestruccion = duracion;
            }
        }

        Destroy(efecto, tiempoDestruccion);
    }

    protected virtual void EstablecerVisibilidad(bool visible)
    {
        esInvisible = !visible;
        gameObject.tag = visible ? tagOriginal : "Untagged";

        if (todosLosColliders != null)
        {
            for (int i = 0; i < todosLosColliders.Length; i++)
            {
                if (todosLosColliders[i] != null) todosLosColliders[i].enabled = visible;
            }
        }

        if (todosLosSprites != null)
        {
            for (int i = 0; i < todosLosSprites.Length; i++)
            {
                if (todosLosSprites[i] != null) todosLosSprites[i].enabled = visible;
            }
        }

        if (scriptSombra != null)
        {
            scriptSombra.EstablecerVisible(visible);
        }

        if (canvasBarraVida != null)
        {
            bool debeMostrarBarra = visible && (vida < vidaMaxima) && (vida > 0f);
            canvasBarraVida.SetActive(debeMostrarBarra);
        }

        if (!visible && bloqueHielo != null)
        {
            bloqueHielo.SetActive(false);
        }

        if (particulasHielo != null)
        {
            if (!visible)
            {
                particulasHielo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                particulasHielo.Clear(true);
            }
            else if (congelado)
            {
                particulasHielo.Clear(true);
                particulasHielo.Play(true);
            }
        }
    }

    protected void AvanzarPorRuta(float distanciaRestante)
    {
        const float limiteSeguroX = 8.8f;

        if (ruta == null || ruta.pointCount == 0)
        {
            if (transform.position.x < limiteSeguroX)
            {
                float avance = Mathf.Min(distanciaRestante, limiteSeguroX - transform.position.x);
                transform.position += Vector3.right * avance;
                distanciaRecorrida += avance;
            }
            return;
        }

        while (distanciaRestante > 0f && indicePuntoActual < ruta.pointCount)
        {
            Vector3 puntoDestino = ruta.transform.TransformPoint(ruta.points[indicePuntoActual]) + desvioCamino;
            puntoDestino.z = 0f;

            float distHastaPunto = Vector2.Distance(transform.position, puntoDestino);

            if (distHastaPunto <= distanciaRestante)
            {
                if (transform.position.x < limiteSeguroX && puntoDestino.x > limiteSeguroX)
                {
                    float factor = (limiteSeguroX - transform.position.x) / (puntoDestino.x - transform.position.x);
                    Vector3 posLimite = Vector3.Lerp(transform.position, puntoDestino, Mathf.Clamp01(factor));
                    distanciaRecorrida += Vector3.Distance(transform.position, posLimite);
                    transform.position = posLimite;
                    return;
                }

                transform.position = puntoDestino;
                distanciaRecorrida += distHastaPunto;
                distanciaRestante -= distHastaPunto;
                indicePuntoActual++;
            }
            else
            {
                Vector3 nuevaPos = Vector3.MoveTowards(transform.position, puntoDestino, distanciaRestante);
                if (transform.position.x < limiteSeguroX && nuevaPos.x > limiteSeguroX)
                {
                    float factor = (limiteSeguroX - transform.position.x) / (nuevaPos.x - transform.position.x);
                    nuevaPos = Vector3.Lerp(transform.position, nuevaPos, Mathf.Clamp01(factor));
                }

                distanciaRecorrida += Vector3.Distance(transform.position, nuevaPos);
                ActualizarOrientacion(nuevaPos - transform.position);
                transform.position = nuevaPos;
                distanciaRestante = 0f;
            }
        }
    }

    private void InstanciarParticulasTeleport(Vector3 posicion)
    {
        if (prefabParticulasTeleport == null) return;

        GameObject efecto = Instantiate(prefabParticulasTeleport, posicion, Quaternion.identity);
        ParticleSystem ps = efecto.GetComponent<ParticleSystem>();

        if (ps != null)
        {
            ps.Play();
            Destroy(efecto, ps.main.duration + ps.main.startLifetime.constantMax + 0.5f);
        }
        else
        {
            Destroy(efecto, 2f);
        }
    }

    private void InstanciarParticulasRomperHielo(Vector3 posicion)
    {
        if (prefabParticulasRomperHielo == null) return;

        GameObject efecto = Instantiate(prefabParticulasRomperHielo, posicion, Quaternion.identity);
        ParticleSystem[] sistemas = efecto.GetComponentsInChildren<ParticleSystem>();

        float tiempoDestruccion = 2f;
        if (sistemas.Length > 0)
        {
            tiempoDestruccion = 0f;
            foreach (ParticleSystem ps in sistemas)
            {
                ps.Play();
                float duracion = ps.main.duration + ps.main.startLifetime.constantMax + 0.5f;
                if (duracion > tiempoDestruccion) tiempoDestruccion = duracion;
            }
        }

        Destroy(efecto, tiempoDestruccion);
    }

    private void ReproducirSonidoTeleport()
    {
        ReproducirSonido(sonidoTeleport, "Sonido_Teleport");
    }

    protected void ReproducirSonido(AudioClip clip, string nombreObjeto)
    {
        if (MenuPrincipal.instancia == null && clip != null)
        {
            GameObject audioTemporal = new GameObject(nombreObjeto);
            AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();
            fuenteAudio.clip = clip;
            fuenteAudio.spatialBlend = 0f;
            fuenteAudio.volume = ControladorJuego.volumenSFXGuardado;
            fuenteAudio.Play();
            Destroy(audioTemporal, clip.length + 0.1f);
        }
    }

    public virtual void AplicarAturdimiento(float duracion)
    {
        if (estaMuriendo || esInvisible) return;

        if (duracion > tiempoRestanteAturdimiento)
        {
            tiempoRestanteAturdimiento = duracion;
        }
    }

    public virtual void AplicarCongelacionTotal(float duracion)
    {
        if (estaMuriendo || esInvisible) return;

        // Aplica el efecto ralentizado habitual a todos los exámenes, incluyendo al Escudo
        AplicarCongelacion(true);

        if (duracion > tiempoRestanteCongelacionTotal)
        {
            tiempoRestanteCongelacionTotal = duracion;
        }

        if (bloqueHielo != null)
        {
            if (!bloqueHielo.activeSelf) bloqueHielo.SetActive(true);
            ActualizarTransformBloqueHielo();
        }
    }

    private void TerminarCongelacionTotal()
    {
        tiempoRestanteCongelacionTotal = 0f;

        if (bloqueHielo != null && bloqueHielo.activeSelf)
        {
            Vector3 posEfecto = bloqueHielo.transform.position;
            bloqueHielo.SetActive(false);
            InstanciarParticulasRomperHielo(posEfecto);
        }
    }

    public virtual void AplicarCongelacion(bool ignorarEscudo = false)
    {
        // El enemigo Escudo es inmune al hielo normal, pero la Nevera sí puede ralentizarlo/congelarlo
        if (estaMuriendo || esInvisible || (esEscudo && !ignorarEscudo)) return;

        tiempoRestanteCongelacion = 8f; 

        if (!congelado)
        {
            congelado = true;
            velocidad = velocidadOriginal * FactorVelocidadCongelado;

            if (particulasHielo != null) particulasHielo.Play(true);

            if (MenuPrincipal.instancia == null && sonidoCongelacion != null && Time.frameCount != ultimoFrameSonidoCongelacion)
            {
                ultimoFrameSonidoCongelacion = Time.frameCount;
                GameObject audioTemporal = new GameObject("Sonido_Congelacion");
                AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();
                fuenteAudio.clip = sonidoCongelacion;
                fuenteAudio.spatialBlend = 0f;
                fuenteAudio.volume = ControladorJuego.volumenSFXGuardado * 0.5f;
                fuenteAudio.Play();
                Destroy(audioTemporal, sonidoCongelacion.length + 0.1f);
            }

            if (rutinaGolpe == null)
            {
                for (int i = 0; i < todosLosSprites.Length; i++)
                {
                    if (todosLosSprites[i] != null)
                    {
                        todosLosSprites[i].color = Color.Lerp(coloresBase[i], colorCongelado, IntensidadColorCongelado);
                    }
                }
            }
        }
    }

    private void Descongelar()
    {
        congelado = false;
        velocidad = velocidadOriginal;

        if (particulasHielo != null) particulasHielo.Stop();

        if (rutinaGolpe == null)
        {
            for (int i = 0; i < todosLosSprites.Length; i++)
            {
                if (todosLosSprites[i] != null)
                {
                    todosLosSprites[i].color = coloresBase[i];
                }
            }
        }
    }

    protected virtual void AlMorir(bool esExplosion) { }

    public virtual void RecibirImpacto(float danoRecibido, bool esExplosion = false)
    {
        if (estaMuriendo || esInvisible) return;

        vida -= danoRecibido;
        ActualizarBarraVida();

        if (vida > 0)
        {
            if (rutinaGolpe != null) StopCoroutine(rutinaGolpe);
            rutinaGolpe = StartCoroutine(EfectoGolpeBrillo());
        }
        else
        {
            estaMuriendo = true;
            gameObject.tag = "Untagged";

            // Si muere mientras estaba en congelación total, rompe/oculta el bloque de hielo
            if (tiempoRestanteCongelacionTotal > 0f || (bloqueHielo != null && bloqueHielo.activeSelf))
            {
                TerminarCongelacionTotal();
            }

            if (todosLosColliders != null)
            {
                for (int i = 0; i < todosLosColliders.Length; i++)
                {
                    if (todosLosColliders[i] != null) todosLosColliders[i].enabled = false;
                }
            }

            // Corta cualquier rutina o animación (Científico y Gigante incluidos) y lo deja tieso en ese frame
            if (rutinaCientifico != null) StopCoroutine(rutinaCientifico);
            if (rutinaGigante != null) StopCoroutine(rutinaGigante);
            if (miAnimator != null) miAnimator.enabled = false;

            AlMorir(esExplosion);

            CodigoTrofeo.posicionUltimaBaja = transform.position;

            if (canvasBarraVida != null) canvasBarraVida.SetActive(false);
            if (rutinaGolpe != null) StopCoroutine(rutinaGolpe);

            if (ControladorJuego.instancia != null)
            {
                float reduccion = (generador != null) ? Mathf.Clamp01(generador.reduccionEnergia) : 0f;
                float energiaFinal = energiaRecibida * (1f - reduccion);
                ControladorJuego.instancia.SumarEnergia(energiaFinal);
                ControladorJuego.instancia.SumarBaja();
            }
            if (GestorTutorial.instancia != null)
            {
                GestorTutorial.instancia.RegistrarMuerteExamen();
            }
            if (generador != null)
            {
                generador.EnemigoEliminado();
            }

            if (esExplosion)
            {
                // Ignora el hielo: limpia partículas y tinte azul al instante
                congelado = false;
                if (particulasHielo != null)
                {
                    particulasHielo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    particulasHielo.Clear(true);
                }

                // Se queda tieso y chamuscado
                for (int i = 0; i < todosLosSprites.Length; i++)
                {
                    if (todosLosSprites[i] != null)
                    {
                        todosLosSprites[i].color = new Color(0.25f, 0.25f, 0.25f, coloresBase[i].a);
                    }
                }

                StartCoroutine(EfectoMuerteChamuscado());
            }
            else
            {
                if (particulasHielo != null) particulasHielo.Stop();
                StartCoroutine(EfectoDesvanecer());
            }
        }
    }

    protected void ActualizarBarraVida()
    {
        if (canvasBarraVida != null && !canvasBarraVida.activeSelf && vida > 0 && !esInvisible) 
        {
            canvasBarraVida.SetActive(true);
        }

        if (imagenRellenoVida != null)
        {
            float porcentaje = Mathf.Clamp01(vida / vidaMaxima);
            imagenRellenoVida.fillAmount = porcentaje;
            imagenRellenoVida.color = Color.Lerp(colorVidaVacio, colorVidaLleno, porcentaje);
        }
    }

    IEnumerator EfectoGolpeBrillo()
    {
        float tiempo = 0f;
        Color colorDanio = Color.red;

        while (tiempo < duracionGolpe)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracionGolpe;

            for (int i = 0; i < todosLosSprites.Length; i++)
            {
                if (todosLosSprites[i] != null)
                {
                    Color colorDestino = congelado ? Color.Lerp(coloresBase[i], colorCongelado, IntensidadColorCongelado) : coloresBase[i];
                    todosLosSprites[i].color = Color.Lerp(colorDanio, colorDestino, t);
                }
            }
            yield return null;
        }

        for (int i = 0; i < todosLosSprites.Length; i++)
        {
            if (todosLosSprites[i] != null)
            {
                Color colorDestino = congelado ? Color.Lerp(coloresBase[i], colorCongelado, IntensidadColorCongelado) : coloresBase[i];
                todosLosSprites[i].color = colorDestino;
            }
        }
        
        rutinaGolpe = null;
    }

    IEnumerator EfectoDesvanecer()
    {
        float tiempo = 0f;

        while (tiempo < tiempoDesvanecer)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / tiempoDesvanecer;

            for (int i = 0; i < todosLosSprites.Length; i++)
            {
                if (todosLosSprites[i] != null)
                {
                    Color colorDestino = congelado ? Color.Lerp(coloresBase[i], colorCongelado, IntensidadColorCongelado) : coloresBase[i];
                    float alphaActual = Mathf.Lerp(colorDestino.a, 0f, t);
                    todosLosSprites[i].color = new Color(colorDestino.r, colorDestino.g, colorDestino.b, alphaActual);
                }
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    IEnumerator EfectoMuerteChamuscado()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (esGigante)
        {
            Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, rangoDeteccionGigante);

            Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.55f);
            Gizmos.DrawWireSphere(transform.position, radioImpactoGigante);
        }
    }
}