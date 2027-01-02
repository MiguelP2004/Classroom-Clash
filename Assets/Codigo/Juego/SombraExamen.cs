using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SombraExamen : MonoBehaviour
{
    public float offsetY = -0.29f;
    public float offsetYGigante = -0.55f;
    public GameObject sombraGigante;

    private Transform objetivo;
    private SpriteRenderer spriteObjetivo;
    private SpriteRenderer spriteRaiz;
    private SpriteRenderer miSprite;
    private float alphaBase;
    private float offsetYActual;
    private bool usandoSombraGigante = false;
    private Vector3 escalaBaseSombraGigante = Vector3.one;

    void Awake()
    {
        spriteRaiz = GetComponent<SpriteRenderer>();
        BuscarSombraGigante();

        if (sombraGigante != null)
        {
            escalaBaseSombraGigante = sombraGigante.transform.localScale;
            sombraGigante.SetActive(false);
        }
    }

    private void BuscarSombraGigante()
    {
        if (sombraGigante != null) return;

        foreach (Transform hijo in transform)
        {
            if (hijo.name.Equals("SombraGigante", System.StringComparison.OrdinalIgnoreCase))
            {
                sombraGigante = hijo.gameObject;
                break;
            }
        }
    }

    public void Inicializar(Transform nuevoObjetivo, SpriteRenderer nuevoSprite, bool esGigante = false, float offsetPersonalizado = float.NaN, float escalaExtra = 1f)
    {
        objetivo = nuevoObjetivo;
        spriteObjetivo = nuevoSprite;

        if (spriteRaiz == null) spriteRaiz = GetComponent<SpriteRenderer>();
        BuscarSombraGigante();

        usandoSombraGigante = esGigante && sombraGigante != null;

        if (usandoSombraGigante)
        {
            offsetYActual = float.IsNaN(offsetPersonalizado) ? offsetYGigante : offsetPersonalizado;
            if (spriteRaiz != null) spriteRaiz.enabled = false;
            sombraGigante.SetActive(true);
            sombraGigante.transform.localScale = escalaBaseSombraGigante * escalaExtra;
            miSprite = sombraGigante.GetComponent<SpriteRenderer>();
        }
        else
        {
            offsetYActual = float.IsNaN(offsetPersonalizado) ? offsetY : offsetPersonalizado;
            if (spriteRaiz != null) spriteRaiz.enabled = true;
            if (sombraGigante != null) sombraGigante.SetActive(false);
            miSprite = spriteRaiz;
        }

        if (miSprite != null)
        {
            alphaBase = miSprite.color.a;
        }

        if (objetivo != null)
        {
            transform.position = objetivo.position + new Vector3(0f, offsetYActual, 0f);
        }
    }

    public void EstablecerVisible(bool visible)
    {
        if (visible && objetivo != null)
        {
            transform.position = objetivo.position + new Vector3(0f, offsetYActual, 0f);
        }

        gameObject.SetActive(visible);
    }

    void LateUpdate()
    {
        if (objetivo == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = objetivo.position + new Vector3(0f, offsetYActual, 0f);
        transform.rotation = Quaternion.identity;

        if (usandoSombraGigante && miSprite != null)
        {
            if (spriteObjetivo != null)
            {
                miSprite.sortingLayerID = spriteObjetivo.sortingLayerID;
                miSprite.sortingOrder = spriteObjetivo.sortingOrder - 1;
            }
            else if (spriteRaiz != null)
            {
                miSprite.sortingLayerID = spriteRaiz.sortingLayerID;
                miSprite.sortingOrder = spriteRaiz.sortingOrder;
            }
        }

        if (spriteObjetivo != null && miSprite != null)
        {
            Color colorSombra = miSprite.color;
            colorSombra.a = spriteObjetivo.color.a * alphaBase;
            miSprite.color = colorSombra;
        }
    }
}