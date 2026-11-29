using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SombraProyectil : MonoBehaviour
{
    public float offsetY = -0.35f;

    private Transform objetivo;
    private SpriteRenderer spriteObjetivo;
    private SpriteRenderer miSprite;
    private float alphaBase;

    public void Inicializar(Transform nuevoObjetivo, SpriteRenderer nuevoSprite)
    {
        objetivo = nuevoObjetivo;
        spriteObjetivo = nuevoSprite;

        miSprite = GetComponent<SpriteRenderer>();
        alphaBase = miSprite.color.a;

        if (objetivo != null)
        {
            transform.position = objetivo.position + new Vector3(0f, offsetY, 0f);
            transform.rotation = Quaternion.identity;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = objetivo.position + new Vector3(0f, offsetY, 0f);
        transform.rotation = Quaternion.identity;

        if (spriteObjetivo != null && miSprite != null)
        {
            miSprite.enabled = spriteObjetivo.enabled;
            Color colorSombra = miSprite.color;
            colorSombra.a = spriteObjetivo.color.a * alphaBase;
            miSprite.color = colorSombra;
        }
    }
}