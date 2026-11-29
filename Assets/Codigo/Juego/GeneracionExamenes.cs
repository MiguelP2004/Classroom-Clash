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
    [HideInInspector] public bool generacionActiva = false;
    [HideInInspector] public float reduccionEnergia = 0f;

    [Header("Aparición y Ruta")]
    public float posX_Aparicion = -8.5f;
    public float posY_Aparicion = 0.2f;
    public EdgeCollider2D rutaCamino;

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
        // NIVEL 1 (TUTORIAL) - INTOCABLE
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
        else
        {
            yield return StartCoroutine(GenerarOleadasNivel3());
        }
    }

    // =========================================================================
    // NIVEL 2 (6 OLEADAS): Básico, Pesado, Veloz y Científico (llega en oleada 3)
    // =========================================================================
    private IEnumerator GenerarOleadasNivel2()
    {
        const int totalOleadas = 6;

        for (int oleada = 1; oleada <= totalOleadas; oleada++)
        {
            yield return StartCoroutine(PrepararInicioOleada(oleada, totalOleadas));

            switch (oleada)
            {
                case 1: // Súper chill para arrancar
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 5, 0.95f));
                    yield return new WaitForSeconds(2.2f);
                    yield return StartCoroutine(GenerarAlternado(examenBasico, examenPesado, 4, 0.9f));
                    break;

                case 2: // Entran Veloces y primeros grupos mixtos
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 6, 0.72f));
                    yield return new WaitForSeconds(2.0f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 5, 0.42f));
                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.55f, 0.30f, 0.15f }, 7, 0.68f));
                    break;

                case 3: // Sube la dificultad + Debut del Científico
                    reduccionEnergia = 0.10f;
                    yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 3, examenBasico, 6, 0.65f, 0.7f, 0.45f));
                    yield return new WaitForSeconds(1.9f);

                    // Debut de los científicos
                    yield return StartCoroutine(GenerarRachaOrganica(examenCientifico, 3, 0.75f));
                    yield return new WaitForSeconds(1.5f);

                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.35f, 0.30f, 0.35f }, 9, 0.52f));
                    yield return new WaitForSeconds(1.4f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 4, 0.65f));
                    break;

                case 4: // Oleada dinámica con variación aleatoria de escuadrones
                    reduccionEnergia = 0.20f;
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

                case 5: // Emboscada de ritmo alto
                    reduccionEnergia = 0.30f;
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

                case 6: // Asalto Final Nivel 2 (3 empujes seguidos)
                    reduccionEnergia = 0.45f;

                    // Empuje 1: Pesados en frente + caos detrás
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenPesado, 5,
                        new[] { examenVeloz, examenCientifico, examenBasico },
                        new[] { 0.42f, 0.38f, 0.20f }, 10, 0.42f, 0.5f, 0.34f));

                    yield return new WaitForSeconds(1.7f);

                    // Empuje 2: Científicos + ráfaga veloz
                    yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 10, 0.38f));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenCientifico, 8, 0.42f));

                    yield return new WaitForSeconds(1.8f);

                    // Empuje 3: Clímax total
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.15f, 0.32f, 0.28f, 0.25f }, 22, 0.32f));
                    break;
            }

            yield return StartCoroutine(EsperarFinOleada());
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    // =========================================================================
    // NIVEL 3 (7 OLEADAS): Básico, Pesado, Veloz, Científico (O3) y Escudo (O4)
    // =========================================================================
    private IEnumerator GenerarOleadasNivel3()
    {
        const int totalOleadas = 7;

        for (int oleada = 1; oleada <= totalOleadas; oleada++)
        {
            yield return StartCoroutine(PrepararInicioOleada(oleada, totalOleadas));

            switch (oleada)
            {
                case 1: // Súper chill para preparar defensas
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarRachaOrganica(examenBasico, 5, 0.90f));
                    yield return new WaitForSeconds(2.1f);
                    yield return StartCoroutine(GenerarAlternado(examenBasico, examenPesado, 4, 0.85f));
                    break;

                case 2: // Ritmo con Veloces y alternados
                    reduccionEnergia = 0f;
                    yield return StartCoroutine(GenerarAlternado(examenPesado, examenBasico, 6, 0.68f));
                    yield return new WaitForSeconds(1.9f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenVeloz, 6, 0.40f));
                    yield return new WaitForSeconds(1.7f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz },
                        new[] { 0.45f, 0.35f, 0.20f }, 7, 0.62f));
                    break;

                case 3: // Sube la dificultad + Debut del Científico
                    reduccionEnergia = 0.10f;
                    yield return StartCoroutine(GenerarEscoltaPura(examenPesado, 3, examenBasico, 6, 0.60f, 0.6f, 0.44f));
                    yield return new WaitForSeconds(1.8f);
                    yield return StartCoroutine(GenerarRachaOrganica(examenCientifico, 3, 0.70f));
                    yield return new WaitForSeconds(1.5f);
                    yield return StartCoroutine(GenerarMezclaPonderada(
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.30f, 0.30f, 0.28f, 0.12f }, 10, 0.50f));
                    break;

                case 4: // Debut del Escudo liderando falanges para tanquear delante
                    reduccionEnergia = 0.20f;

                    // Primera falange: Escudos delante absorbiendo todo + Básicos/Pesados detrás
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenBasico, examenPesado },
                        new[] { 0.55f, 0.45f }, 7, 0.62f, 0.75f, 0.48f));

                    yield return new WaitForSeconds(1.9f);

                    // Segunda falange: Escudos protegiendo una ráfaga rápida de Veloces
                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 2, examenVeloz, 6, 0.55f, 0.6f, 0.32f));

                    yield return new WaitForSeconds(1.8f);

                    // Cierre: Escudos + Científicos y mezcla
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 2,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.35f, 0.35f, 0.30f }, 8, 0.55f, 0.6f, 0.48f));
                    break;

                case 5: // Muro y Teletransporte (combinación táctica fuerte)
                    reduccionEnergia = 0.30f;

                    // Escudos al frente mientras Científicos saltan líneas
                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 4, examenCientifico, 5, 0.50f, 0.65f, 0.52f));
                    yield return new WaitForSeconds(1.7f);

                    // Alternado duro (con toque aleatorio de qué acompaña al escudo)
                    GameObject acompanante5 = (Random.value < 0.5f) ? examenPesado : examenVeloz;
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, acompanante5, 8, 0.46f));
                    yield return new WaitForSeconds(1.6f);

                    // Escolta rápida con caos completo detrás
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 3,
                        new[] { examenBasico, examenPesado, examenVeloz, examenCientifico },
                        new[] { 0.18f, 0.28f, 0.30f, 0.24f }, 12, 0.48f, 0.55f, 0.38f));
                    break;

                case 6: // Caos Táctico (3 escuadrones dinámicos semi-aleatorios)
                    reduccionEnergia = 0.45f;

                    for (int bloque = 0; bloque < 3; bloque++)
                    {
                        int tactica = Random.Range(0, 3);

                        if (tactica == 0)
                        {
                            // Falange blindada + Veloces + Científicos
                            yield return StartCoroutine(GenerarEscoltaMixta(
                                examenEscudo, 4,
                                new[] { examenVeloz, examenCientifico, examenPesado },
                                new[] { 0.40f, 0.35f, 0.25f }, 11, 0.44f, 0.55f, 0.34f));
                        }
                        else if (tactica == 1)
                        {
                            // Doble columna alternada + sprint relámpago
                            yield return StartCoroutine(GenerarAlternado(examenEscudo, examenPesado, 8, 0.44f));
                            yield return new WaitForSeconds(0.8f);
                            yield return StartCoroutine(GenerarAlternado(examenCientifico, examenVeloz, 8, 0.34f));
                        }
                        else
                        {
                            // Vanguardia de Escudos + tormenta aleatoria de los 5 tipos
                            yield return StartCoroutine(GenerarRachaOrganica(examenEscudo, 3, 0.42f));
                            yield return new WaitForSeconds(0.55f);
                            yield return StartCoroutine(GenerarMezclaPonderada(
                                new[] { examenBasico, examenPesado, examenVeloz, examenCientifico, examenEscudo },
                                new[] { 0.14f, 0.24f, 0.26f, 0.24f, 0.12f }, 13, 0.35f));
                        }

                        if (bloque < 2) yield return new WaitForSeconds(1.8f);
                    }
                    break;

                case 7: // Asalto Final Nivel 3 (Gran Clímax)
                    reduccionEnergia = 0.55f;

                    // Empuje 1: Gran Falange de Escudos y Pesados
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 5,
                        new[] { examenPesado, examenCientifico, examenBasico },
                        new[] { 0.45f, 0.35f, 0.20f }, 12, 0.40f, 0.6f, 0.34f));

                    yield return new WaitForSeconds(1.7f);

                    // Empuje 2: Asalto Relámpago (Escudos abriendo paso + Veloces y Científicos)
                    yield return StartCoroutine(GenerarEscoltaPura(examenEscudo, 3, examenVeloz, 10, 0.38f, 0.45f, 0.25f));
                    yield return new WaitForSeconds(1.2f);
                    yield return StartCoroutine(GenerarAlternado(examenEscudo, examenCientifico, 10, 0.40f));

                    yield return new WaitForSeconds(1.8f);

                    // Empuje 3: Último gran muro + oleada total mezclada
                    yield return StartCoroutine(GenerarEscoltaMixta(
                        examenEscudo, 5,
                        new[] { examenPesado, examenVeloz, examenCientifico, examenEscudo, examenBasico },
                        new[] { 0.25f, 0.26f, 0.25f, 0.14f, 0.10f }, 22, 0.38f, 0.55f, 0.30f));
                    break;
            }

            yield return StartCoroutine(EsperarFinOleada());
        }

        yield return StartCoroutine(FinalizarNivelConVictoria());
    }

    // =========================================================================
    // UTILIDADES DE CICLO DE OLEADA
    // =========================================================================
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

        // Pequeño respiro entre oleadas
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

    // =========================================================================
    // PATRONES TÁCTICOS DE ESCUADRÓN
    // =========================================================================

    // Racha clásica exacta (usada por el Nivel 1)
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

    // Racha con pequeña variación orgánica en el ritmo para que no parezca robótica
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

    // Intercala dos tipos: A, B, A, B, A, B... (ej: Pesado, Básico, Pesado, Básico...)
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

    // Vanguardia (Escudos/Pesados) primero para recibir el daño y detrás un grupo específico
    private IEnumerator GenerarEscoltaPura(
        GameObject vanguardia, int cantVanguardia,
        GameObject retaguardia, int cantRetaguardia,
        float intervaloVanguardia, float pausaEntreGrupos, float intervaloRetaguardia)
    {
        yield return StartCoroutine(GenerarRachaOrganica(vanguardia, cantVanguardia, intervaloVanguardia));
        yield return new WaitForSeconds(pausaEntreGrupos);
        yield return StartCoroutine(GenerarRachaOrganica(retaguardia, cantRetaguardia, intervaloRetaguardia));
    }

    // Vanguardia delante + mezcla aleatoria ponderada detrás
    private IEnumerator GenerarEscoltaMixta(
        GameObject vanguardia, int cantVanguardia,
        GameObject[] poolRetaguardia, float[] pesosRetaguardia, int cantRetaguardia,
        float intervaloVanguardia, float pausaEntreGrupos, float intervaloRetaguardia)
    {
        yield return StartCoroutine(GenerarRachaOrganica(vanguardia, cantVanguardia, intervaloVanguardia));
        yield return new WaitForSeconds(pausaEntreGrupos);
        yield return StartCoroutine(GenerarMezclaPonderada(poolRetaguardia, pesosRetaguardia, cantRetaguardia, intervaloRetaguardia));
    }

    // Mezcla dinámica aleatoria según probabilidades (pesos)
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

    public void GenerarUnExamen(GameObject prefabElegido)
    {
        if (prefabElegido == null) return;

        Vector3 posicion = new Vector3(posX_Aparicion, posY_Aparicion, 0f);
        GameObject nuevoExamen = Instantiate(prefabElegido, posicion, Quaternion.identity);

        enemigosVivos++;

        codigoExamen script = nuevoExamen.GetComponent<codigoExamen>();

        if (script != null)
        {
            script.AsignarGenerador(this);

            if (rutaCamino != null)
            {
                script.AsignarRuta(rutaCamino);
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