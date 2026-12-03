using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CodigoBomba : MonoBehaviour
{
    [Header("Configuración de Explosión")]
    public float tiempoEsperaInicial = 0.7f;
    public float tiempoParaExplotar = 1f;
    public float radioExplosion = 2.5f;
    public float danoExplosion = 40f;

    [Header("Animación de Temblor")]
    public float anguloMaximo = 25f;
    public float velocidadAgitacion = 45f;

    [Header("Efectos Visuales")]
    public GameObject prefabParticulasExplosion;

    [Header("Sonidos")]
    public AudioClip explosion;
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

    public void ActivarBomba()
    {
        if (estaColocada) return;

        estaColocada = true;
        escalaInicial = transform.localScale;

        if (spriteRenderer != null) spriteRenderer.color = Color.white;

        StartCoroutine(RutinaExplosion());
    }

    IEnumerator RutinaExplosion()
    {
        yield return new WaitForSeconds(tiempoEsperaInicial);
        audioTiktakActivo = ReproducirSonido(tiktak, "Sonido_BombaTikTak");
        float tiempoTranscurrido = 0f;
        Color colorInicial = (spriteRenderer != null) ? spriteRenderer.color : Color.white;

        while (tiempoTranscurrido < tiempoParaExplotar)
        {
            tiempoTranscurrido += Time.deltaTime;
            float porcentaje = Mathf.Clamp01(tiempoTranscurrido / tiempoParaExplotar);

            transform.localScale = Vector3.Lerp(escalaInicial, escalaInicial * 1.5f, porcentaje);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(colorInicial, Color.red, porcentaje);
            }

            float anguloActual = Mathf.Sin(tiempoTranscurrido * velocidadAgitacion) * anguloMaximo;
            transform.rotation = Quaternion.Euler(0f, 0f, anguloActual);

            yield return null;
        }

        // Cortamos el tiktak si siguiera sonando al explotar
        if (audioTiktakActivo != null) Destroy(audioTiktakActivo);

        InstanciarParticulasExplosion();
        ReproducirSonido(explosion, "Sonido_BombaExplosion");

        // Daño en área a todos los exámenes visibles dentro del radio
        Collider2D[] alcanzados = Physics2D.OverlapCircleAll(transform.position, radioExplosion);
        HashSet<codigoExamen> yaGolpeados = new HashSet<codigoExamen>();

        foreach (Collider2D col in alcanzados)
        {
            if (!col.CompareTag("Examen")) continue;

            codigoExamen enemigo = col.GetComponent<codigoExamen>();
            if (enemigo == null) enemigo = col.GetComponentInParent<codigoExamen>();

            if (enemigo != null && enemigo.vida > 0 && !enemigo.esInvisible && !yaGolpeados.Contains(enemigo))
            {
                yaGolpeados.Add(enemigo);
                enemigo.RecibirImpacto(danoExplosion, true);
            }
        }

        Destroy(gameObject);
    }

    private void InstanciarParticulasExplosion()
    {
        if (prefabParticulasExplosion == null) return;

        GameObject efecto = Instantiate(prefabParticulasExplosion, transform.position, Quaternion.identity);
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
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radioExplosion);
        }
    }
}