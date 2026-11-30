using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorCursor : MonoBehaviour
{
    public static ControladorCursor instancia;

    [Header("Cursores")]
    public Texture2D cursorMano;
    public Texture2D cursorJuego;

    [Header("Configuracion")]
    private int tamanoCursor = 95;
    private Vector2 puntoClickRelativo = new Vector2(0.75f, 0.1f);

    public int tamanoCursorJuego = 75;
    public Vector2 puntoClickJuego = new Vector2(0.5f, 0.5f);

    private Texture2D texturaFinal;
    private Texture2D cursorActual;

    private bool estaSobreBoton = false;
    private bool esEscenaJuego = false;
    private bool colocandoAlumno = false;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += AlCargarEscena;

        AplicarCursor(cursorMano);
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
        if (texturaFinal != null)
        {
            Destroy(texturaFinal);
        }
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        esEscenaJuego = escena.name == "Juego";
        estaSobreBoton = false;

        ActualizarCursor();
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
        if (colocandoAlumno)
        {
            AplicarCursor(cursorMano);
        }
        else if (esEscenaJuego && !estaSobreBoton)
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
        if (cursorMano == null) return;
        
        int tamano = esEscenaJuego && !estaSobreBoton
            ? tamanoCursorJuego
            : tamanoCursor;

        Vector2 puntoClick = esEscenaJuego && !estaSobreBoton
            ? puntoClickJuego
            : puntoClickRelativo;

        if (cursorActual != cursor || texturaFinal == null)
        {
            if (texturaFinal != null)
            {
                Destroy(texturaFinal);
            }

            texturaFinal = RedimensionarTextura(
                cursor,
                Mathf.Max(16, tamano)
            );

            cursorActual = cursor;
        }

        Vector2 hotspot = new Vector2(
            texturaFinal.width * Mathf.Clamp01(puntoClick.x),
            texturaFinal.height * Mathf.Clamp01(puntoClick.y)
        );

        Cursor.visible = true;
        Cursor.SetCursor(texturaFinal, hotspot, CursorMode.ForceSoftware);
    }

    private Texture2D RedimensionarTextura(Texture2D origen, int tamanoMax)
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
                pixeles[y * nuevoAncho + x] = origen.GetPixelBilinear(u, v);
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