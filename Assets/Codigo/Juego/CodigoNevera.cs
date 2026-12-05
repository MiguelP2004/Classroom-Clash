using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CodigoNevera : MonoBehaviour
{
    public float radioCongelacion = 5f;
    private float tiempoEsperaInicial = 0.7f;
    private float tiempoParaExplotar = 1f;

    private float anguloMaximo = 20f;
    private float velocidadAgitacion = 40f;
    private Color colorAgitacion = new Color(0f, 171f / 255f, 1f, 1f);

    [Header("Efectos Visuales")]
    public GameObject prefabParticulasCongelacion;

    [Header("Sonidos")]
    public AudioClip sonidoExplosion;
    public AudioClip tiktak;

    [HideInInspector] public bool estaColocada = false;

    private SpriteRenderer spriteRenderer;
    private Vector3 escalaInicial;
    private GameObject audioTiktakActivo;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        escalaInicial = transform.localScale;
    }

    public void ActivarNevera()
    {
        if (estaColocada) return;

        estaColocada = true;
        escalaInicial = transform.localScale;

        if (spriteRenderer != null) spriteRenderer.color = Color.white;

        StartCoroutine(RutinaCongelacion());
    }

    IEnumerator RutinaCongelacion()
    {
        yield return new WaitForSeconds(tiempoEsperaInicial);
        audioTiktakActivo = ReproducirSonido(tiktak, "Sonido_NeveraTikTak");

        float tiempoTranscurrido = 0f;
        Color colorInicial = (spriteRenderer != null) ? spriteRenderer.color : Color.white;

        while (tiempoTranscurrido < tiempoParaExplotar)
        {
            tiempoTranscurrido += Time.deltaTime;
            float porcentaje = Mathf.Clamp01(tiempoTranscurrido / tiempoParaExplotar);

            transform.localScale = Vector3.Lerp(escalaInicial, escalaInicial * 1.5f, porcentaje);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(colorInicial, colorAgitacion, porcentaje);
            }

            float anguloActual = Mathf.Sin(tiempoTranscurrido * velocidadAgitacion) * anguloMaximo;
            transform.rotation = Quaternion.Euler(0f, 0f, anguloActual);

            yield return null;
        }

        // Cortamos el tiktak si siguiera sonando al explotar
        if (audioTiktakActivo != null) Destroy(audioTiktakActivo);

        InstanciarParticulasCongelacion();
        ReproducirSonido(sonidoExplosion, "Sonido_NeveraExplosion");

        // Flash azul en pantalla que se desvanece suavemente en 0.5s
        if (ControladorJuego.instancia != null)
        {
            ControladorJuego.instancia.MostrarEfectoCongelacion();
        }

        // Congelación total + ralentización a todos los exámenes visibles en rango (incluyendo Escudo)
        Collider2D[] alcanzados = Physics2D.OverlapCircleAll(transform.position, radioCongelacion);
        HashSet<codigoExamen> yaCongelados = new HashSet<codigoExamen>();

        foreach (Collider2D col in alcanzados)
        {
            if (!col.CompareTag("Examen")) continue;

            codigoExamen enemigo = col.GetComponent<codigoExamen>();
            if (enemigo == null) enemigo = col.GetComponentInParent<codigoExamen>();

            if (enemigo != null && enemigo.vida > 0 && !enemigo.esInvisible && !yaCongelados.Contains(enemigo))
            {
                yaCongelados.Add(enemigo);
                float duracion = 4f + Random.Range(0f, 1f);
                enemigo.AplicarCongelacionTotal(duracion);
            }
        }

        Destroy(gameObject);
    }

    private void InstanciarParticulasCongelacion()
    {
        if (prefabParticulasCongelacion == null) return;

        GameObject efecto = Instantiate(prefabParticulasCongelacion, transform.position, Quaternion.identity);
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

    private GameObject ReproducirSonido(AudioClip clip, string nombreObjeto)
    {
        if (MenuPrincipal.instancia != null || clip == null) return null;

        GameObject audioTemporal = new GameObject(nombreObjeto);
        AudioSource fuenteAudio = audioTemporal.AddComponent<AudioSource>();
        fuenteAudio.clip = clip;
        fuenteAudio.spatialBlend = 0f;
        fuenteAudio.volume = ControladorJuego.volumenSFXGuardado;

        fuenteAudio.Play();
        Destroy(audioTemporal, clip.length + 0.1f);
        return audioTemporal;
    }

    private void OnDrawGizmosSelected()
    {
        if (Object.FindAnyObjectByType<MenuPrincipal>() == null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radioCongelacion);
        }
    }
}