using UnityEngine;

public class GestorFondosNivel : MonoBehaviour
{
    [Header("Escenario por Nivel")]
    public GameObject fondoNivel1;
    public GameObject fondoNivel2;
    public GameObject fondoNivel3;
    public GameObject fondoNivel4;
    public GameObject fondoNivel5;

    private void Start()
    {
        InicializarFondo();
    }

    private void InicializarFondo()
    {
        if (fondoNivel1 != null) fondoNivel1.SetActive(false);
        if (fondoNivel2 != null) fondoNivel2.SetActive(false);
        if (fondoNivel3 != null) fondoNivel3.SetActive(false);
        if (fondoNivel4 != null) fondoNivel4.SetActive(false);
        if (fondoNivel5 != null) fondoNivel5.SetActive(false);

        switch (MenuPrincipal.nivelElegido)
        {
            case 1:
                ActivarEscenario(fondoNivel1);
                break;

            case 2:
                ActivarEscenario(fondoNivel2);
                break;

            case 3:
                ActivarEscenario(fondoNivel3);
                break;

            case 4:
                ActivarEscenario(fondoNivel4);
                break;

            case 5:
                ActivarEscenario(fondoNivel5);
                break;

            default:
                ActivarEscenario(fondoNivel1);
                Debug.LogWarning("Nivel no reconocido. Se activa el nivel 1.");
                break;
        }
    }

    private void ActivarEscenario(GameObject escenario)
    {
        if (escenario != null)
            escenario.SetActive(true);
    }
}