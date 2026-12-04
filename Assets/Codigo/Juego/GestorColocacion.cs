using UnityEngine;
using UnityEngine.InputSystem;

public class GestorColocacion : MonoBehaviour
{
    public static GestorColocacion instancia;

    public enum ModoGestor { Nada, Colocando, Borrando }

    public GameObject alumnoPrefab;
    public GameObject alumnoHieloPrefab;
    public GameObject alumnoBoomerangPrefab;
    public GameObject alumnoCañonPrefab;
    public GameObject bombaPrefab;
    public Sprite spriteBasura;
    public int costeAlumno1 = 20;

    [Header("Restricción de Camino")]
    public Collider2D colliderCamino;
    public float radioOcupacionAlumno = 0.35f;

    private ModoGestor modoActual = ModoGestor.Nada;
    private GameObject objetoEnRaton;
    private EfectoBoton botonSeleccionado;
    private int costeActualSeleccionado = 20;
    private bool colocandoBomba = false;

    private CodigoAlumno alumnoEnPuntoDeMira;
    private Color colorOriginalAlumno = Color.white;

    public AudioClip colocar;
    public AudioClip seleccionar;

    void Awake()
    {
        if (instancia == null) instancia = this;
    }

    public bool EstaOcupado()
    {
        return modoActual != ModoGestor.Nada;
    }

    void Update()
    {
        if (modoActual == ModoGestor.Nada) return;

        if (ControladorJuego.instancia != null && ControladorJuego.instancia.esGameOver)
        {
            CancelarAccion();
            return;
        }

        Vector2 posicionPantalla = Mouse.current.position.ReadValue();
        Vector3 posicionRaton = Camera.main.ScreenToWorldPoint(posicionPantalla);
        posicionRaton.z = 0f;

        if (objetoEnRaton != null)
        {
            objetoEnRaton.transform.position = posicionRaton;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelarAccion();
            return;
        }

        if (modoActual == ModoGestor.Colocando)
        {
            bool puedePlantarAqui = EsPosicionValida(posicionRaton);

            if (objetoEnRaton != null)
            {
                SpriteRenderer sr = objetoEnRaton.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = puedePlantarAqui ? Color.white : Color.red;
                }
            }

            if (Mouse.current.leftButton.wasPressedThisFrame && puedePlantarAqui)
            {
                ColocarAlumno();
            }
        }
        else if (modoActual == ModoGestor.Borrando)
        {
            GestionarBorrado(posicionRaton);
        }
    }

    private bool EsPosicionValida(Vector2 posicion)
    {
        if (posicion.y > 3.8f || posicion.y < -3.2f)
        {
            return false;
        }

        // La bomba SOLO se puede plantar directamente sobre el camino
        if (colocandoBomba)
        {
            if (colliderCamino == null) return false;
            return colliderCamino.OverlapPoint(posicion);
        }

        if (colliderCamino != null)
        {
            Vector2 puntoMasCercano = colliderCamino.ClosestPoint(posicion);
            if (Vector2.Distance(posicion, puntoMasCercano) < radioOcupacionAlumno)
            {
                return false;
            }
        }

        Collider2D[] solapados = Physics2D.OverlapCircleAll(posicion, radioOcupacionAlumno);
        foreach (Collider2D col in solapados)
        {
            if (col.gameObject == objetoEnRaton) continue;
            if (col.CompareTag("Obstaculo")) return false;

            CodigoAlumno otroAlumno = col.GetComponent<CodigoAlumno>();
            if (otroAlumno != null && otroAlumno.estaColocado)
            {
                return false;
            }
        }

        return true;
    }

    public void IniciarColocacion(EfectoBoton botonQueLlama)
    {
        CodigoProfe.BloquearDisparoHastaSoltar();

        if (ControladorJuego.instancia != null && ControladorJuego.instancia.esGameOver) return;

        int costeRequerido = (botonQueLlama != null && botonQueLlama.coste > 0) ? botonQueLlama.coste : costeAlumno1;
        if (!ControladorJuego.instancia.PuedeComprar(costeRequerido)) return;

        if (seleccionar != null)
        {
            AudioSource.PlayClipAtPoint(seleccionar, Camera.main.transform.position, ControladorJuego.volumenSFXGuardado);
        }

        if (modoActual == ModoGestor.Colocando && botonSeleccionado == botonQueLlama)
        {
            CancelarAccion();
            return;
        }

        CancelarAccion();

        bool esBomba = false;
        GameObject prefabAInstanciar = alumnoPrefab;
        if (botonQueLlama != null)
        {
            string nombreBoton = botonQueLlama.name.ToLower();
            if (nombreBoton.Contains("hielo") && alumnoHieloPrefab != null)
            {
                prefabAInstanciar = alumnoHieloPrefab;
            }
            else if (nombreBoton.Contains("boomerang") && alumnoBoomerangPrefab != null)
            {
                prefabAInstanciar = alumnoBoomerangPrefab;
            }
            else if (nombreBoton.Contains("cañon") && alumnoCañonPrefab != null)
            {
                prefabAInstanciar = alumnoCañonPrefab;
            }
            else if (nombreBoton.Contains("bomba") && bombaPrefab != null)
            {
                prefabAInstanciar = bombaPrefab;
                esBomba = true;
            }
        }

        objetoEnRaton = Instantiate(prefabAInstanciar);
        modoActual = ModoGestor.Colocando;
        colocandoBomba = esBomba;
        costeActualSeleccionado = costeRequerido;

        botonSeleccionado = botonQueLlama;
        if (botonSeleccionado != null) botonSeleccionado.forzadoActivo = true;

        if (ControladorCursor.instancia != null) ControladorCursor.instancia.EmpezarColocarDefensa();
    }

    public void IniciarBorrado()
    {
        CodigoProfe.BloquearDisparoHastaSoltar();

        if (ControladorJuego.instancia != null && ControladorJuego.instancia.esGameOver) return;

        if (seleccionar != null)
        {
            AudioSource.PlayClipAtPoint(seleccionar, Camera.main.transform.position, ControladorJuego.volumenSFXGuardado);
        }

        if (modoActual == ModoGestor.Borrando)
        {
            CancelarAccion();
            return;
        }

        CancelarAccion();

        if (spriteBasura != null)
        {
            objetoEnRaton = new GameObject("IconoBasuraFlotante");
            SpriteRenderer sr = objetoEnRaton.AddComponent<SpriteRenderer>();
            sr.sprite = spriteBasura;
            sr.sortingOrder = 20000;
            objetoEnRaton.transform.localScale = Vector3.one * 0.4f;
        }

        botonSeleccionado = EfectoBoton.ultimoBotonPulsado;
        if (botonSeleccionado != null) botonSeleccionado.forzadoActivo = true;

        modoActual = ModoGestor.Borrando;
        if (ControladorCursor.instancia != null) ControladorCursor.instancia.EmpezarColocarDefensa();
    }

    private void ColocarAlumno()
    {
        CodigoProfe.BloquearDisparoHastaSoltar();

        SpriteRenderer sr = objetoEnRaton.GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;

        bool eraBomba = colocandoBomba;

        if (eraBomba)
        {
            CodigoBomba scriptBomba = objetoEnRaton.GetComponent<CodigoBomba>();
            if (scriptBomba != null) scriptBomba.ActivarBomba();
        }
        else
        {
            CodigoAlumno scriptAlumno = objetoEnRaton.GetComponent<CodigoAlumno>();
            if (scriptAlumno != null) scriptAlumno.estaColocado = true;
        }

        objetoEnRaton = null;
        modoActual = ModoGestor.Nada;
        colocandoBomba = false;
        if (ControladorCursor.instancia != null) ControladorCursor.instancia.TerminarColocarDefensa();

        ControladorJuego.instancia.GastarEnergia(costeActualSeleccionado);
        if (colocar != null)
        {
            AudioSource.PlayClipAtPoint(colocar, Camera.main.transform.position, ControladorJuego.volumenSFXGuardado);
        }

        if (!eraBomba && GestorTutorial.instancia != null) GestorTutorial.instancia.RegistrarAlumnoColocado();

        if (botonSeleccionado != null)
        {
            botonSeleccionado.ForzarDeseleccion();
            if (UnityEngine.EventSystems.EventSystem.current != null)
            {
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            }
            botonSeleccionado.IniciarCooldown();
            botonSeleccionado = null;
        }
    }

    private void GestionarBorrado(Vector3 posicionRaton)
    {
        Collider2D[] tocados = Physics2D.OverlapPointAll(posicionRaton);
        CodigoAlumno alumnoTocado = null;

        foreach (Collider2D col in tocados)
        {
            CodigoAlumno posibleAlumno = col.GetComponent<CodigoAlumno>();
            if (posibleAlumno != null && posibleAlumno.estaColocado)
            {
                alumnoTocado = posibleAlumno;
                break;
            }
        }

        if (alumnoTocado != null)
        {
            if (alumnoEnPuntoDeMira != alumnoTocado)
            {
                RestaurarColorAlumno();

                alumnoEnPuntoDeMira = alumnoTocado;
                SpriteRenderer sr = alumnoEnPuntoDeMira.GetComponent<SpriteRenderer>();

                colorOriginalAlumno = sr.color;
                sr.color = Color.red;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                CodigoProfe.BloquearDisparoHastaSoltar();
                Destroy(alumnoEnPuntoDeMira.gameObject);
                alumnoEnPuntoDeMira = null;
                CancelarAccion();

                if (colocar != null)
                {
                    AudioSource.PlayClipAtPoint(colocar, Camera.main.transform.position, ControladorJuego.volumenSFXGuardado);
                }

                if (GestorTutorial.instancia != null) GestorTutorial.instancia.RegistrarAlumnoBorrado();
            }
        }
        else
        {
            RestaurarColorAlumno();
        }
    }

    public void CancelarAccion()
    {
        if (botonSeleccionado != null)
        {
            botonSeleccionado.ForzarDeseleccion();
            if (UnityEngine.EventSystems.EventSystem.current != null)
            {
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            }
        }

        if (objetoEnRaton != null) Destroy(objetoEnRaton);
        RestaurarColorAlumno();

        objetoEnRaton = null;
        botonSeleccionado = null;
        modoActual = ModoGestor.Nada;
        colocandoBomba = false;
        if (ControladorCursor.instancia != null) ControladorCursor.instancia.TerminarColocarDefensa();
    }

    private void RestaurarColorAlumno()
    {
        if (alumnoEnPuntoDeMira != null)
        {
            alumnoEnPuntoDeMira.GetComponent<SpriteRenderer>().color = colorOriginalAlumno;
            alumnoEnPuntoDeMira = null;
        }
    }
}