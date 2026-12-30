using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class gestorViñetas : MonoBehaviour
{
    [System.Serializable]
    public class DatosBotonViñeta
    {
        public RectTransform boton;
        public string titulo;
        [TextArea(2, 4)]
        public string descripcion;
    }

    public TextMeshProUGUI textoViñeta;
    private Vector2 offsetViñeta = new Vector2(117f, 140f);
    private float distanciaSubida = 12f;
    private float velocidadAparicion = 2.5f;
    private float limiteXVolteo = 750f;

    public List<DatosBotonViñeta> botones = new List<DatosBotonViñeta>
    {
        new DatosBotonViñeta { titulo = "BASICO", descripcion = "ALUMNO BASICO QUE DISPARA A LOS ENEMIGOS A SU ALCANCE" },
        new DatosBotonViñeta { titulo = "HIELO", descripcion = "DISPARA BOLIS CONGELADOS QUE RALENTIZAN A LOS EXAMENES" },
        new DatosBotonViñeta { titulo = "BOOMERANG", descripcion = "LANZA AVIONES DE PAPEL QUE GOLPEAN A LA IDA Y A LA VUELTA" },
        new DatosBotonViñeta { titulo = "CANON", descripcion = "DISPARA BALONES QUE ATURDEN E IMPACTAN EN TODO UN AREA" },
        new DatosBotonViñeta { titulo = "ESTINTOR", descripcion = "DISPARA HUMO QUE IMPACTA CONSTANTEMENTE EN UN AREA REDUCIDA" },
        new DatosBotonViñeta { titulo = "MEJORA PROFE", descripcion = "DESBLOQUEA EL DISPARO DOBLE PERMANENTE DEL PROFESOR" },
        new DatosBotonViñeta { titulo = "BASURA", descripcion = "RECOGE UN ALUMNO DEL AULA PARA REORGANIZAR TUS DEFENSAS" },
        new DatosBotonViñeta { titulo = "BOMBA", descripcion = "EXPLOTA EN UN AREA ENTERA, USO INSTANTANEO" },
        new DatosBotonViñeta { titulo = "NEVERA", descripcion = "CONGELA A LOS ENEMIGOS EN SU AREA, USO INSTANTANEO" }
    };

    private RectTransform miRect;
    private RectTransform padreRect;
    private CanvasGroup canvasGroup;

    private DatosBotonViñeta botonActual;
    private Vector2 posicionObjetivo;
    private bool estaVolteada = false;
    private bool tienePosicionValida = false;
    private float progreso = 0f;

    private EventSystem ultimoEventSystem;
    private PointerEventData datosPuntero;
    private readonly List<RaycastResult> resultadosRaycast = new List<RaycastResult>();

    void Awake()
    {
        miRect = GetComponent<RectTransform>();
        padreRect = transform.parent as RectTransform;
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (textoViñeta == null)
        {
            textoViñeta = GetComponentInChildren<TextMeshProUGUI>();
        }
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
        progreso = 0f;
    }

    void Update()
    {
        DatosBotonViñeta botonDetectado = DetectarBotonBajoCursor();

        if (botonDetectado != null)
        {
            if (botonDetectado != botonActual)
            {
                botonActual = botonDetectado;
                ActualizarPosicionYVolteo(botonActual.boton);
                tienePosicionValida = true;
                ActualizarTexto(botonActual);
                progreso = 0f;
            }
            else
            {
                ActualizarPosicionYVolteo(botonActual.boton);
            }

            progreso = Mathf.MoveTowards(progreso, 1f, Time.unscaledDeltaTime * velocidadAparicion);
        }
        else
        {
            botonActual = null;
            progreso = Mathf.MoveTowards(progreso, 0f, Time.unscaledDeltaTime * velocidadAparicion);
        }

        float t = Mathf.SmoothStep(0f, 1f, progreso);
        canvasGroup.alpha = t * 0.9f; // Opacidad maxima a 0.9f

        if (tienePosicionValida && miRect != null)
        {
            float yActual = Mathf.Lerp(posicionObjetivo.y - distanciaSubida, posicionObjetivo.y, t);
            miRect.localPosition = new Vector3(posicionObjetivo.x, yActual, 0f);
            miRect.localRotation = estaVolteada ? Quaternion.Euler(0f, -180f, 0f) : Quaternion.identity;

            if (textoViñeta != null)
            {
                textoViñeta.rectTransform.localRotation = estaVolteada ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;
            }
        }
    }

    private DatosBotonViñeta DetectarBotonBajoCursor()
    {
        if (EventSystem.current == null || Mouse.current == null) return null;

        if (datosPuntero == null || ultimoEventSystem != EventSystem.current)
        {
            ultimoEventSystem = EventSystem.current;
            datosPuntero = new PointerEventData(ultimoEventSystem);
        }

        datosPuntero.position = Mouse.current.position.ReadValue();
        resultadosRaycast.Clear();
        EventSystem.current.RaycastAll(datosPuntero, resultadosRaycast);

        if (resultadosRaycast.Count == 0) return null;

        Transform objetoTope = resultadosRaycast[0].gameObject.transform;

        for (int i = 0; i < botones.Count; i++)
        {
            DatosBotonViñeta datos = botones[i];
            if (datos == null || datos.boton == null || !datos.boton.gameObject.activeInHierarchy) continue;

            if (objetoTope == datos.boton || objetoTope.IsChildOf(datos.boton))
            {
                return datos;
            }
        }

        return null;
    }

    private void ActualizarPosicionYVolteo(RectTransform botonRect)
    {
        Vector2 posBase;

        if (padreRect != null)
        {
            Vector3 posLocal = padreRect.InverseTransformPoint(botonRect.position);
            posBase = new Vector2(posLocal.x, posLocal.y);
        }
        else
        {
            posBase = botonRect.anchoredPosition;
        }

        Vector2 posNormal = posBase + offsetViñeta;
        estaVolteada = posNormal.x > limiteXVolteo;

        if (estaVolteada)
        {
            posicionObjetivo = new Vector2(posBase.x - offsetViñeta.x, posBase.y + offsetViñeta.y);
        }
        else
        {
            posicionObjetivo = posNormal;
        }
    }

    private void ActualizarTexto(DatosBotonViñeta datos)
    {
        if (textoViñeta == null) return;

        textoViñeta.text = $"<color=#F3FF00><size=23>{datos.titulo}</size></color>\n{datos.descripcion}";
    }
}