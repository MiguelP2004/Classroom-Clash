using System.Collections;
using UnityEngine;
using TMPro;

public class generacionExamenes : MonoBehaviour
{
    public GameObject examenBasico;
    public GameObject examenPesado;
    public GameObject examenVeloz;
    public GameObject examenCientifico;
    public GameObject examenEscudo;
    public GameObject examenGigante;
    public GameObject examenJefeFinal;
    [HideInInspector] public bool generacionActiva = false;
    [HideInInspector] public float reduccionEnergia = 0f;

    [Header("Aparición y Ruta")]
    public float posX_Aparicion = -8.5f;
    public float posY_Aparicion = 0.2f;
    [Header("Rutas de los niveles")]
    public EdgeCollider2D rutaNivel1;
    public EdgeCollider2D rutaNivel2;
    public EdgeCollider2D rutaNivel3;
    public EdgeCollider2D rutaNivel4;
    public EdgeCollider2D rutaNivel5;

    //private EdgeCollider2D rutaCamino;

    [Header("Interfaz de oleadas")]
    public GameObject panelOleadas;
    public TMP_Text textoOleada;
    public GestorTutorial gestorTutorial;

    private float intervaloEntreExamenes = 0.75f;
    private Coroutine rutinaGeneracion;
    private int enemigosVivos = 0;

    private void Awake()
    {
        reduccionEnergia = 0f;

        if (panelOleadas != null)
        {
            panelOleadas.SetActive(false);
        }
    }

    private void OnDisable()
    {
        rutinaGeneracion = null;
    }

    void Update()
    {
        if (generacionActiva)
        {
            if (rutinaGeneracion == null)
            {
                rutinaGeneracion = StartCoroutine(RutinaGeneracion());
            }
        }
        else if (rutinaGeneracion != null)
        {
            StopCoroutine(rutinaGeneracion);
            rutinaGeneracion = null;
        }
    }

    private IEnumerator RutinaGeneracion()
    {
        if (MenuPrincipal.nivelElegido <= 1)
        {
            reduccionEnergia = 0f;

            if (panelOleadas != null) panelOleadas.SetActive(false);

            while (true)
            {
                yield return StartCoroutine(GenerarRachaEspecifica(examenBasico, 6, intervaloEntreExamenes));
                yield return new WaitForSeconds(4f);
                GenerarUnExamen(examenPesado);
                yield return new WaitForSeconds(intervaloEntreExamenes);
                GenerarUnExamen(examenBasico);
                yield return new WaitForSeconds(intervaloEntreExamenes);
                GenerarUnExamen(examenPesado);

                yield return new WaitForSeconds(4f);
            }
        }
        else if (MenuPrincipal.nivelElegido == 2)
        {
            yield return StartCoroutine(GenerarOleadasNivel2());
        }
        else if (MenuPrincipal.nivelElegido == 3)
        {
            yield return StartCoroutine(GenerarOleadasNivel3());
        }
        else if (MenuPrincipal.nivelElegido == 4)
        {
            yield return StartCoroutine(GenerarOleadasNivel4());
        }
        else
        {
            yield return StartCoroutine(GenerarOleadasNivel5());
        }
    }

    private IEnumerator GenerarOleadasNivel2()
    {
        const int totalOleadas = 6;

        for (int oleada = 1; oleada <= totalOleadas; oleada++)
        {
            yield return StartCoroutine(PrepararInicioOleada(oleada, totalOleadas));

            switch (oleada)
            {
                case 1:
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 5, 0.95f));
                    yield return new WaitForSeconds(2.2f);
                    yield return StartCoroutine(GenerarAlternado(examenBasico, examenPesado, 4, 0.9f));
                    break;

                case 2:
                    reduccionEnergia = 0.10f;
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 6, 0.72f));
                    yield return new WaitForSeconds(2.0f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 5, 0.42f));
                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.55f, 0.30f, 0.15f }, 7, 0.68f));
                    break;

                case 3:
                    reduccionEnergia = 0.20f;
                    yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 3, examenBasico, 6, 0.65f, 0.7f, 0.45f));
                    yield return new WaitForSeconds(1.9f);

                    yield return StartCoroutine(GenerarRachaOrganica(examenCientifico, 3, 0.75f));
                    yield return new WaitForSeconds(1.5f);

                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.35f, 0.30f, 0.35f }, 9, 0.52f));
                    yield return new WaitForSeconds(1.4f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 4, 0.65f));
                    break;

                case 4:
                    reduccionEnergia = 0.35f;
                    int variante4 = Random.Range(0, 2);

                    if (variante4 == 0)
                    {
                        yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 4, examenVeloz, 7, 0.55f, 0.6f, 0.32f));
                        yield return new WaitForSeconds(1.8f);
                        yield return StartCoroutine(GenerarAlternado(examenCientifico, examenPesado, 6, 0.58f));
                    }
                    else
                    {
                        yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 8, 0.50f));
                        yield return new WaitForSeconds(1.6f);
                        yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 3, examenCientifico, 4, 0.55f, 0.5f, 0.60f));
                    }

                    yield return new WaitForSeconds(1.7f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.25f, 0.30f, 0.28f, 0.17f }, 12, 0.46f));
                    break;

                case 5:
                    reduccionEnergia = 0.50f;
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenPesado, 4,
                        new[] { examenBasico, examenVeloz, examenCientifico },
                        new[] { 0.30f, 0.40f, 0.30f }, 8, 0.48f, 0.5f, 0.40f));

                    yield return new WaitForSeconds(1.6f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 9, 0.28f));

                    yield return new WaitForSeconds(1.6f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 8, 0.48f));

                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.20f, 0.30f, 0.28f, 0.22f }, 14, 0.40f));
                    break;

                case 6:
                    reduccionEnergia = 0.60f;

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenPesado, 5,
                        new[] { examenVeloz, examenCientifico, examenBasico },
                        new[] { 0.42f, 0.38f, 0.20f }, 10, 0.42f, 0.5f, 0.34f));

                    yield return new WaitForSeconds(1.7f);

                    yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 10, 0.38f));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 8, 0.42f));

                    yield return new WaitForSeconds(1.8f);

                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.15f, 0.32f, 0.28f, 0.25f }, 22, 0.32f));
                    break;
            }

            yield return StartCoroutine(EsperarFinOleada());
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    private IEnumerator GenerarOleadasNivel3()
    {
        const int totalOleadas = 7;

        for (int oleada = 1; oleada <= totalOleadas; oleada++)
        {
            yield return StartCoroutine(PrepararInicioOleada(oleada, totalOleadas));

            switch (oleada)
            {
                case 1:
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 5, 0.90f));
                    yield return new WaitForSeconds(2.1f);
                    yield return StartCoroutine(GenerarAlternado(examenBasico, examenPesado, 4, 0.85f));
                    break;

                case 2:
                    reduccionEnergia = 0.10f;
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 6, 0.68f));
                    yield return new WaitForSeconds(1.9f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 6, 0.40f));
                    yield return new WaitForSeconds(1.7f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.45f, 0.35f, 0.20f }, 7, 0.62f));
                    break;

                case 3:
                    reduccionEnergia = 0.20f;
                    yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 3, examenBasico, 6, 0.60f, 0.6f, 0.44f));
                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenCientifico, 3, 0.70f));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.30f, 0.30f, 0.28f, 0.12f }, 10, 0.50f));
                    break;

                case 4:
                    reduccionEnergia = 0.35f;

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenBasico, examenPesado },
                        new[] { 0.55f, 0.45f }, 7, 0.62f, 0.75f, 0.48f));

                    yield return new WaitForSeconds(1.9f);

                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 2, examenVeloz, 6, 0.55f, 0.6f, 0.32f));

                    yield return new WaitForSeconds(1.8f);

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.35f, 0.35f, 0.30f }, 8, 0.55f, 0.6f, 0.48f));
                    break;

                case 5:
                    reduccionEnergia = 0.50f;

                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 4, examenCientifico, 5, 0.50f, 0.65f, 0.52f));
                    yield return new WaitForSeconds(1.7f);

                    GameObject acompanante5 = (Random.value < 0.5f) ? examenPesado : examenVeloz;
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, acompanante5, 8, 0.46f));
                    yield return new WaitForSeconds(1.6f);

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.18f, 0.28f, 0.30f, 0.24f }, 12, 0.48f, 0.55f, 0.38f));
                    break;

                case 6:
                    reduccionEnergia = 0.60f;

                    for (int bloque = 0; bloque < 4; bloque++)
                    {
                        int tactica = Random.Range(0, 3);

                        if (tactica == 0)
                        {
                            yield return StartCoroutine(GenerarEscoltaMixta(
                                examenEscudo, 3,
                                new[] { examenVeloz, examenCientifico, examenPesado },
                                new[] { 0.40f, 0.35f, 0.25f }, 11, 0.44f, 0.55f, 0.34f));
                        }
                        else if (tactica == 1)
                        {
                            yield return StartCoroutine(GenerarAlternado(examenEscudo, examenPesado, 8, 0.44f));
                            yield return new WaitForSeconds(0.8f);
                            yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 8, 0.34f));
                        }
                        else
                        {
                            yield return StartCoroutine(GenerarRachaOrganica(examenEscudo, 3, 0.42f));
                            yield return new WaitForSeconds(0.55f);
                            yield return StartCoroutine(GenerarMezclaPonderada(
                                new[] { examenBasico, examenPesado, examenVeloz, examenCientifico, examenEscudo },
                                new[] { 0.14f, 0.24f, 0.26f, 0.24f, 0.12f }, 13, 0.35f));
                        }

                        if (bloque < 2) yield return new WaitForSeconds(1.8f);
                    }
                    break;

                case 7:
                    reduccionEnergia = 0.70f;

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 4,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.45f, 0.35f, 0.20f }, 12, 0.40f, 0.6f, 0.34f));

                    yield return new WaitForSeconds(1.7f);

                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 3, examenVeloz, 10, 0.38f, 0.45f, 0.25f));
                    yield return new WaitForSeconds(1.2f);
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, examenCientifico, 10, 0.40f));

                    yield return new WaitForSeconds(1.8f);

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 4,
                        new[] { examenPesado, examenVeloz, examenCientifico, examenEscudo, examenBasico },
                        new[] { 0.25f, 0.26f, 0.25f, 0.14f, 0.10f }, 22, 0.38f, 0.55f, 0.30f));
                    break;
            }

            yield return StartCoroutine(EsperarFinOleada());
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    private IEnumerator GenerarOleadasNivel4()
    {
        const int totalOleadas = 8;

        for (int oleada = 1; oleada <= totalOleadas; oleada++)
        {
            yield return StartCoroutine(PrepararInicioOleada(oleada, totalOleadas));

            switch (oleada)
            {
                case 1:
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 5, 0.85f));
                    yield return new WaitForSeconds(2.0f);
                    yield return StartCoroutine(GenerarAlternado(examenBasico, examenPesado, 6, 0.80f));
                    break;

                case 2:
                    // Veloces y Científicos entran ya en la oleada 2
                    reduccionEnergia = 0.10f;
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 6, 0.66f));
                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 6, 0.38f));
                    yield return new WaitForSeconds(1.6f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenCientifico, 3, 0.72f));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.30f, 0.30f, 0.25f, 0.15f }, 8, 0.56f));
                    break;

                case 3:
                    // Escudos entran en la oleada 3 (exactamente 3 en toda la oleada)
                    reduccionEnergia = 0.25f;
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 1,
                        new[] { examenBasico, examenPesado },
                        new[] { 0.55f, 0.45f }, 6, 0.60f, 0.65f, 0.48f));

                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 6, 0.36f));

                    yield return new WaitForSeconds(1.4f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 6, 0.60f));

                    yield return new WaitForSeconds(1.7f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.25f, 0.28f, 0.27f, 0.20f }, 8, 0.65f, 0.60f, 0.48f));
                    break;

                case 4:
                    // Presentación del Gigante: 1 solo -> 9s de margen -> resto de oleada -> 1 Gigante al final
                    reduccionEnergia = 0.35f;

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(9f);

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.30f, 0.40f, 0.30f }, 7, 0.58f, 0.65f, 0.46f));

                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 8, 0.42f));

                    yield return new WaitForSeconds(1.7f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.35f, 0.35f, 0.30f }, 7, 0.55f, 0.60f, 0.46f));

                    yield return new WaitForSeconds(1.8f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    break;

                case 5:
                    // Gigantes ya integrados con el resto de la oleada (2 Gigantes)
                    reduccionEnergia = 0.50f;

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(1.1f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.20f, 0.32f, 0.28f, 0.20f }, 8, 0.46f));

                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 3, examenCientifico, 5, 0.50f, 0.60f, 0.50f));

                    yield return new WaitForSeconds(1.6f);
                    GameObject acompanante5 = (Random.value < 0.5f) ? examenPesado : examenVeloz;
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, acompanante5, 8, 0.45f));

                    yield return new WaitForSeconds(1.7f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(1.0f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.32f, 0.36f, 0.32f }, 8, 0.48f, 0.55f, 0.38f));
                    break;

                case 6:
                    // 3 Gigantes bien espaciados
                    reduccionEnergia = 0.60f;

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(1.0f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenVeloz, examenCientifico, examenPesado },
                        new[] { 0.38f, 0.34f, 0.28f }, 9, 0.46f, 0.55f, 0.36f));

                    yield return new WaitForSeconds(2.0f);

                    yield return StartCoroutine(GenerarAlternado(examenEscudo, examenPesado, 8, 0.44f));
                    yield return new WaitForSeconds(1.0f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 8, 0.35f));

                    yield return new WaitForSeconds(2.0f);

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.15f, 0.28f, 0.30f, 0.27f }, 10, 0.44f, 0.55f, 0.34f));
                    break;

                case 7:
                    // 3 Gigantes con presión alta de Escudos y Veloces
                    reduccionEnergia = 0.70f;

                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenPesado, examenCientifico, examenVeloz },
                        new[] { 0.34f, 0.34f, 0.32f }, 10, 0.42f, 0.55f, 0.34f));
                    yield return new WaitForSeconds(1.2f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.8f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 8, 0.27f));

                    yield return new WaitForSeconds(2.0f);

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, examenCientifico, 10, 0.38f));

                    yield return new WaitForSeconds(1.6f);

                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 3, examenPesado, 7, 0.42f, 0.50f, 0.38f));
                    yield return new WaitForSeconds(1.0f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.8f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico, examenEscudo },
                        new[] { 0.10f, 0.26f, 0.28f, 0.24f, 0.12f }, 14, 0.32f));
                    break;

                case 8:
                    // Oleada final: 4 Gigantes
                    reduccionEnergia = 0.75f;

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(1.0f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.42f, 0.38f, 0.20f }, 11, 0.40f, 0.55f, 0.34f));

                    yield return new WaitForSeconds(2.0f);

                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(0.8f);
                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 3, examenVeloz, 10, 0.38f, 0.45f, 0.25f));
                    yield return new WaitForSeconds(1.3f);
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, examenCientifico, 10, 0.38f));

                    yield return new WaitForSeconds(2.2f);

                    // Cierre épico: 2 Gigantes escalonados + avalancha final
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(3.0f);
                    GenerarUnExamen(ObtenerPrefabSeguro(examenGigante));
                    yield return new WaitForSeconds(1.0f);
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 4,
                        new[] { examenPesado, examenVeloz, examenCientifico, examenEscudo, examenBasico },
                        new[] { 0.26f, 0.26f, 0.26f, 0.14f, 0.08f }, 20, 0.38f, 0.50f, 0.29f));
                    break;
            }

            yield return StartCoroutine(EsperarFinOleada());
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    private IEnumerator GenerarOleadasNivel5()
    {
        const int totalOleadas = 1;

        yield return StartCoroutine(PrepararInicioOleada(1, totalOleadas));

        reduccionEnergia = 0f;

        // 1. Oleada de 1 exámenes básicos
        yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 1, 0.85f));

        // 2. Espera a que mueran los 3 básicos
        yield return StartCoroutine(EsperarFinOleada());

        // 3. Aparece el Jefe Final
        if (examenJefeFinal != null)
        {
            if (textoOleada != null)
            {
                textoOleada.text = "JEFE FINAL";
            }

            GenerarUnExamen(examenJefeFinal);
            yield return StartCoroutine(EsperarFinOleada());
        }
        else
        {
            Debug.LogWarning("No se ha asignado el prefab 'examenJefeFinal' en GeneracionExamenes.");
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    private IEnumerator PrepararInicioOleada(int oleada, int totalOleadas)
    {
        if (textoOleada != null)
        {
            textoOleada.text = "OLEADA " + oleada + "/" + totalOleadas;
        }
        if (GestorTutorial.instancia != null)
        {
            yield return StartCoroutine(GestorTutorial.instancia.MostrarAvisoOleada(oleada));
        }
        if (oleada == 1 && panelOleadas != null)
        {
            panelOleadas.SetActive(true);
        }

        yield return new WaitForSeconds(1f);
    }

    private IEnumerator EsperarFinOleada()
    {
        while (enemigosVivos > 0)
        {
            yield return null;
        }

        yield return new WaitForSeconds(1.2f);
    }

    private IEnumerator FinalizarNivelConVictoria()
    {
        if (CodigoProfe.instancia != null)
        {
            CodigoProfe.instancia.bloqueadoPorTutorial = true;
        }

        if (GestorTutorial.instancia != null)
        {
            yield return StartCoroutine(GestorTutorial.instancia.MostrarVictoria());
        }
    }

    private IEnumerator GenerarRachaEspecifica(GameObject prefab, int cantidad, float intervalo)
    {
        for (int i = 0; i < cantidad; i++)
        {
            GenerarUnExamen(prefab);
            if (i < cantidad - 1)
            {
                yield return new WaitForSeconds(intervalo);
            }
        }
    }

    private IEnumerator GenerarRachaOrganica(GameObject prefab, int cantidad, float intervaloBase)
    {
        GameObject seguro = ObtenerPrefabSeguro(prefab);
        for (int i = 0; i < cantidad; i++)
        {
            GenerarUnExamen(seguro);
            if (i < cantidad - 1)
            {
                yield return new WaitForSeconds(IntervaloOrganico(intervaloBase));
            }
        }
    }

    private IEnumerator GenerarAlternado(GameObject prefabA, GameObject prefabB, int cantidadTotal, float intervaloBase)
    {
        GameObject a = ObtenerPrefabSeguro(prefabA);
        GameObject b = ObtenerPrefabSeguro(prefabB);

        for (int i = 0; i < cantidadTotal; i++)
        {
            GenerarUnExamen((i % 2 == 0) ? a : b);
            if (i < cantidadTotal - 1)
            {
                yield return new WaitForSeconds(IntervaloOrganico(intervaloBase));
            }
        }
    }

    private IEnumerator GenerarEscoltaPura(
        GameObject vanguardia, int cantVanguardia,
        GameObject retaguardia, int cantRetaguardia,
        float intervaloVanguardia, float pausaEntreGrupos, float intervaloRetaguardia)
    {
        yield return StartCoroutine(GenerarRachaOrganica(vanguardia, cantVanguardia, intervaloVanguardia));
        yield return new WaitForSeconds(pausaEntreGrupos);
        yield return StartCoroutine(GenerarRachaOrganica(retaguardia, cantRetaguardia, intervaloRetaguardia));
    }

    private IEnumerator GenerarEscoltaMixta(
        GameObject vanguardia, int cantVanguardia,
        GameObject[] poolRetaguardia, float[] pesosRetaguardia, int cantRetaguardia,
        float intervaloVanguardia, float pausaEntreGrupos, float intervaloRetaguardia)
    {
        yield return StartCoroutine(GenerarRachaOrganica(vanguardia, cantVanguardia, intervaloVanguardia));
        yield return new WaitForSeconds(pausaEntreGrupos);
        yield return StartCoroutine(GenerarMezclaPonderada(poolRetaguardia, pesosRetaguardia, cantRetaguardia, intervaloRetaguardia));
    }

    private IEnumerator GenerarMezclaPonderada(GameObject[] prefabs, float[] pesos, int cantidad, float intervaloBase)
    {
        float sumaTotal = 0f;
        for (int i = 0; i < prefabs.Length && i < pesos.Length; i++)
        {
            if (ObtenerPrefabSeguro(prefabs[i]) != null && pesos[i] > 0f)
            {
                sumaTotal += pesos[i];
            }
        }

        if (sumaTotal <= 0f) yield break;

        for (int i = 0; i < cantidad; i++)
        {
            float tiro = Random.Range(0f, sumaTotal);
            float acumulado = 0f;
            GameObject elegido = null;

            for (int j = 0; j < prefabs.Length && j < pesos.Length; j++)
            {
                GameObject candidato = ObtenerPrefabSeguro(prefabs[j]);
                if (candidato == null || pesos[j] <= 0f) continue;

                acumulado += pesos[j];
                if (tiro <= acumulado)
                {
                    elegido = candidato;
                    break;
                }
            }

            if (elegido != null)
            {
                GenerarUnExamen(elegido);
            }

            if (i < cantidad - 1)
            {
                yield return new WaitForSeconds(IntervaloOrganico(intervaloBase));
            }
        }
    }

    private float IntervaloOrganico(float baseIntervalo)
    {
        return Mathf.Max(0.22f, baseIntervalo * Random.Range(0.85f, 1.15f));
    }

    private GameObject ObtenerPrefabSeguro(GameObject prefab)
    {
        if (prefab != null) return prefab;
        if (examenPesado != null) return examenPesado;
        return examenBasico;
    }

    public void GenerarUnExamen(GameObject prefabElegido, float velocidadForzada = -1f)
    {
        if (prefabElegido == null) return;

        Vector3 posicion = new Vector3(posX_Aparicion, posY_Aparicion, 0f);
        GameObject nuevoExamen = Instantiate(prefabElegido, posicion, Quaternion.identity);

        enemigosVivos++;

        codigoExamen script = nuevoExamen.GetComponent<codigoExamen>();

        if (script != null)
        {
            script.AsignarGenerador(this);

            EdgeCollider2D rutaSeleccionada = rutaNivel1;

            if (MenuPrincipal.nivelElegido == 2)
            {
                rutaSeleccionada = rutaNivel2;
            }
            else if (MenuPrincipal.nivelElegido == 3)
            {
                rutaSeleccionada = rutaNivel3;
            }
            else if (MenuPrincipal.nivelElegido == 4)
            {
                rutaSeleccionada = rutaNivel4;
            }
            else if (MenuPrincipal.nivelElegido >= 5)
            {
                rutaSeleccionada = (rutaNivel5 != null) ? rutaNivel5 : rutaNivel1;
            }

            if (rutaSeleccionada != null)
            {
                script.AsignarRuta(rutaSeleccionada);
            }
            else
            {
                Debug.LogError("No se ha asignado la ruta del nivel " + MenuPrincipal.nivelElegido);
            }

            if (velocidadForzada > 0f)
            {
                script.EstablecerVelocidad(velocidadForzada);
            }
        }
    }

    public void EnemigoEliminado()
    {
        enemigosVivos--;

        if (enemigosVivos < 0)
        {
            enemigosVivos = 0;
        }
    }

    public void GenerarExamen()
    {
        GenerarUnExamen(examenBasico);
    }
}