using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorCursor : MonoBehaviour
{
    public static ControladorCursor instancia;
    public Texture2D cursorMano;
    public Texture2D cursorJuego;

    private int tamanoCursor = 95;
    private Vector2 puntoClickRelativo = new Vector2(0.75f, 0.1f);

    private int tamanoCursorJuego = 95;
    public Vector2 puntoClickJuego = new Vector2(0.5f, 0.5f);
    private float opacidadCursorJuego = 0.7f;

    private Texture2D texturaFinal;
    private Texture2D cursorActual;
    private float opacidadActual = -1f;

    private bool estaSobreBoton = false;
    private bool esEscenaJuego = false;
    private bool colocandoAlumno = false;
    private bool estaPausado = false;

    private EventSystem ultimoEventSystem;
    private PointerEventData datosPuntero;
    private readonly List<RaycastResult> resultadosRaycast = new List<RaycastResult>();
    private bool estaSobreTrofeo;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        esEscenaJuego = SceneManager.GetActiveScene().name == "Juego";
        estaPausado = Time.timeScale == 0f;
        SceneManager.sceneLoaded += AlCargarEscena;

        ActualizarCursor();
    }

    void Update()
    {
        bool pausadoAhora = Time.timeScale == 0f;
        if (pausadoAhora != estaPausado)
        {
            estaPausado = pausadoAhora;
        }

        DetectarCursorSobreBoton();
        ActualizarCursor();
    }

    void OnApplicationFocus(bool tieneFoco)
    {
        if (tieneFoco)
        {
            ActualizarCursor();
        }
    }

    void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
        }

        if (texturaFinal != null)
        {
            Destroy(texturaFinal);
        }
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        esEscenaJuego = escena.name == "Juego";
        estaSobreBoton = false;
        colocandoAlumno = false;
        estaPausado = Time.timeScale == 0f;

        ActualizarCursor();
    }

    private void DetectarCursorSobreBoton()
    {
        estaSobreBoton = false;
        estaSobreTrofeo = false;

        // Detectar botones
        if (EventSystem.current != null)
        {
            PointerEventData pointerData =
                new PointerEventData(EventSystem.current);

            pointerData.position = Input.mousePosition;

            List<RaycastResult> resultados =
                new List<RaycastResult>();

            EventSystem.current.RaycastAll(pointerData, resultados);

            foreach (RaycastResult resultado in resultados)
            {
                if (resultado.gameObject.GetComponentInParent<Selectable>() != null ||
                    resultado.gameObject.GetComponentInParent<IPointerClickHandler>() != null)
                {
                    estaSobreBoton = true;
                    break;
                }
            }
        }

        // Detectar el trofeo
        if (Camera.main != null)
        {
            Vector3 posicionRaton = Input.mousePosition;

            Ray rayo = Camera.main.ScreenPointToRay(posicionRaton);

            RaycastHit2D[] impactos = Physics2D.GetRayIntersectionAll(rayo);

            foreach (RaycastHit2D impacto in impactos)
            {
                if (impacto.collider != null)
                {
                    Transform objetoDetectado = impacto.collider.transform;

                    if (objetoDetectado.CompareTag("Tag 2 Trofeo") ||
                        objetoDetectado.root.CompareTag("Tag 2 Trofeo"))
                    {
                        estaSobreTrofeo = true;
                        break;
                    }
                }
            }
        }
    }

    public void EntrarBoton()
    {
        estaSobreBoton = true;
        ActualizarCursor();
    }

    public void SalirBoton()
    {
        estaSobreBoton = false;
        ActualizarCursor();
    }

    private void ActualizarCursor()
    {
        if (colocandoAlumno || estaPausado)
        {
            AplicarCursor(cursorMano);
        }
        else if (esEscenaJuego && !estaSobreBoton && !estaSobreTrofeo)
        {
            AplicarCursor(cursorJuego);
        }
        else
        {
            AplicarCursor(cursorMano);
        }
    }

    private void AplicarCursor(Texture2D cursor)
    {
        if (cursor == null) return;

        bool usandoCursorJuego = (cursor == cursorJuego);

        int tamano = usandoCursorJuego
            ? tamanoCursorJuego
            : tamanoCursor;

        Vector2 puntoClick = usandoCursorJuego
            ? puntoClickJuego
            : puntoClickRelativo;

        float opacidad = usandoCursorJuego
            ? opacidadCursorJuego
            : 1f;

        if (cursorActual != cursor || texturaFinal == null || !Mathf.Approximately(opacidadActual, opacidad))
        {
            if (texturaFinal != null)
            {
                Destroy(texturaFinal);
            }

            texturaFinal = RedimensionarTextura(
                cursor,
                Mathf.Max(16, tamano),
                opacidad
            );

            cursorActual = cursor;
            opacidadActual = opacidad;
        }

        Vector2 hotspot = new Vector2(
            texturaFinal.width * Mathf.Clamp01(puntoClick.x),
            texturaFinal.height * Mathf.Clamp01(puntoClick.y)
        );

        Cursor.visible = true;
        Cursor.SetCursor(texturaFinal, hotspot, CursorMode.ForceSoftware);
    }

    private Texture2D RedimensionarTextura(Texture2D origen, int tamanoMax, float opacidad)
    {
        float escala = (float)tamanoMax / Mathf.Max(origen.width, origen.height);
        int nuevoAncho = Mathf.Max(1, Mathf.RoundToInt(origen.width * escala));
        int nuevoAlto = Mathf.Max(1, Mathf.RoundToInt(origen.height * escala));

        Texture2D resultado = new Texture2D(nuevoAncho, nuevoAlto, TextureFormat.RGBA32, false, true);
        resultado.wrapMode = TextureWrapMode.Clamp;
        resultado.filterMode = FilterMode.Bilinear;

        Color[] pixeles = new Color[nuevoAncho * nuevoAlto];

        for (int y = 0; y < nuevoAlto; y++)
        {
            float v = (y + 0.5f) / nuevoAlto;
            for (int x = 0; x < nuevoAncho; x++)
            {
                float u = (x + 0.5f) / nuevoAncho;
                Color pixel = origen.GetPixelBilinear(u, v);
                pixel.a *= opacidad;
                pixeles[y * nuevoAncho + x] = pixel;
            }
        }

        resultado.SetPixels(pixeles);
        resultado.Apply();

        return resultado;
    }

    public void EmpezarColocarDefensa()
    {
        colocandoAlumno = true;
        ActualizarCursor();
    }

    public void TerminarColocarDefensa()
    {
        colocandoAlumno = false;
        ActualizarCursor();
    }
}