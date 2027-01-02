using UnityEngine;

public class CodigoJefe : codigoExamen
{
    [Header("Jefe Final - Caminar")]
    public Sprite[] spritesCaminar;
    public float fpsCaminar = 7.5f;
    public float amplitudPasoEscala = 0.018f;
    public float inclinacionCaminar = 1.5f;
    public float alturaCaminoJefe = 1.05f;

    [Header("Jefe Final - Aura Roja")]
    public ParticleSystem auraRoja;
    
    private float intensidadCongeladoJefe = 0.3f;
    protected override float IntensidadColorCongelado => intensidadCongeladoJefe;

    private float factorVelocidadCongeladoJefe = 0.75f; // Solo se ralentiza un 25%
    protected override float FactorVelocidadCongelado => factorVelocidadCongeladoJefe;

    [Header("Jefe Final - Sombra")]
    public float offsetYJefe = -1.15f;
    public float escalaSombraJefe = 1.25f;

    private SpriteRenderer spritePrincipal;
    private float temporizadorAnimacion = 0f;
    private float escalaOriginalY = 1f;
    private float escalaOriginalAuraX = 1f;

    private void Reset()
    {
        vida = 250f;
        velocidad = 0.55f;
        energiaRecibida = 50f;
        restarVidas = 12;
        inclinacionMaxima = 1.5f;
        esCientifico = false;
        esEscudo = false;
        esGigante = false;
    }

    protected override void Awake()
    {
        // El jefe usa su propia lógica, nunca las rutinas de otros enemigos
        esCientifico = false;
        esEscudo = false;
        esGigante = false;

        base.Awake();

        // Camina centrado por la ruta con sus botas pisando el camino
        desvioCamino = new Vector3(0f, alturaCaminoJefe + offsetAlturaCamino, 0f);

        spritePrincipal = GetComponent<SpriteRenderer>();
        if (spritePrincipal == null && todosLosSprites != null && todosLosSprites.Length > 0)
        {
            spritePrincipal = todosLosSprites[0];
        }

        escalaOriginalY = transform.localScale.y;

        BuscarAuraRoja();
        if (auraRoja != null)
        {
            escalaOriginalAuraX = auraRoja.transform.localScale.x;
        }

        if (spritesCaminar != null && spritesCaminar.Length > 0 && spritePrincipal != null && spritesCaminar[0] != null)
        {
            spritePrincipal.sprite = spritesCaminar[0];
        }
    }

    protected override void Start()
    {
        base.Start();

        if (auraRoja != null)
        {
            if (!auraRoja.gameObject.activeSelf) auraRoja.gameObject.SetActive(true);
            auraRoja.Play(true);
        }
    }

    private void BuscarAuraRoja()
    {
        if (auraRoja != null) return;

        Transform tAura = transform.Find("AuraRoja");
        if (tAura != null)
        {
            auraRoja = tAura.GetComponent<ParticleSystem>();
            if (auraRoja != null) return;
        }

        ParticleSystem[] sistemas = GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem ps in sistemas)
        {
            if (ps == null || ps == particulasHielo) continue;
            if (ps.name.Equals("AuraRoja", System.StringComparison.OrdinalIgnoreCase))
            {
                auraRoja = ps;
                return;
            }
        }
    }

    protected override void CrearSombra()
    {
        if (prefabSombra != null && spritePrincipal != null)
        {
            GameObject miSombra = Instantiate(prefabSombra, transform.position, Quaternion.identity);
            scriptSombra = miSombra.GetComponent<SombraExamen>();

            if (scriptSombra != null)
            {
                scriptSombra.Inicializar(this.transform, spritePrincipal, true, offsetYJefe, escalaSombraJefe);
            }
        }
    }

    protected override void AplicarOrientacion()
    {
        base.AplicarOrientacion();

        if (auraRoja != null)
        {
            Vector3 escalaAura = auraRoja.transform.localScale;
            escalaAura.x = mirandoAtras ? -escalaOriginalAuraX : escalaOriginalAuraX;
            auraRoja.transform.localScale = escalaAura;
        }
    }

    protected override void LateUpdate()
    {
        if (estaMuriendo || esInvisible) return;

        if (!haciendoAnimacion && !EstaInmovilizado())
        {
            ActualizarAnimacionCaminar();
        }
        else if (haciendoAnimacion && mirandoAtras)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, -rotacionZAnimacion);
        }

        if (canvasBarraVida != null && canvasBarraVida.activeSelf)
        {
            canvasBarraVida.transform.rotation = Quaternion.identity;
        }

        if (auraRoja != null)
        {
            auraRoja.transform.rotation = Quaternion.identity;
        }

        ActualizarTransformBloqueHielo();
    }

    private void ActualizarAnimacionCaminar()
    {
        float factorVel = (velocidadOriginal > 0.001f) ? (velocidad / velocidadOriginal) : 1f;
        temporizadorAnimacion += Time.deltaTime * Mathf.Max(0.1f, fpsCaminar) * factorVel;

        int totalFrames = (spritesCaminar != null && spritesCaminar.Length > 0) ? spritesCaminar.Length : 4;

        if (spritesCaminar != null && spritesCaminar.Length > 0 && spritePrincipal != null)
        {
            int indice = Mathf.FloorToInt(temporizadorAnimacion) % spritesCaminar.Length;
            if (spritesCaminar[indice] != null)
            {
                spritePrincipal.sprite = spritesCaminar[indice];
            }
        }

        // Fase continua del paso: ligera compresión al pisar y elevación al cruzar las piernas
        float anguloCiclo = (temporizadorAnimacion / totalFrames) * Mathf.PI * 2f;

        float anguloZ = inclinacionCaminar * Mathf.Sin(anguloCiclo);
        transform.rotation = Quaternion.Euler(0f, 0f, mirandoAtras ? -anguloZ : anguloZ);

        Vector3 escala = transform.localScale;
        escala.x = mirandoAtras ? -escalaOriginalX : escalaOriginalX;
        escala.y = escalaOriginalY * (1f - amplitudPasoEscala * Mathf.Cos(anguloCiclo * 2f));
        transform.localScale = escala;
    }

    protected override void EstablecerVisibilidad(bool visible)
    {
        base.EstablecerVisibilidad(visible);

        if (auraRoja != null)
        {
            if (!visible)
            {
                auraRoja.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            else if (!estaMuriendo)
            {
                auraRoja.Play(true);
            }
        }
    }

    protected override void AlMorir(bool esExplosion)
    {
        Vector3 escala = transform.localScale;
        escala.y = escalaOriginalY;
        transform.localScale = escala;

        if (auraRoja != null)
        {
            auraRoja.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}