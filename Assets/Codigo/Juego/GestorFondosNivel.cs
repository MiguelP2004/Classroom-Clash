
using UnityEngine;

public class GestorFondosNivel : MonoBehaviour
{
    [Header("Fondos de cada nivel")]
    public GameObject fondoNivel1;
    public GameObject fondoNivel2;
    public GameObject fondoNivel3;

    private void Start()
    {
        InicializarFondo();
    }

    private void InicializarFondo()
    {
        // Desactivamos todos los fondos
        if (fondoNivel1 != null) fondoNivel1.SetActive(false);
        if (fondoNivel2 != null) fondoNivel2.SetActive(false);
        if (fondoNivel3 != null) fondoNivel3.SetActive(false);

        // Activamos únicamente el fondo del nivel elegido
        switch (MenuPrincipal.nivelElegido)
        {
            case 1:
                fondoNivel1.SetActive(true);
                break;

            case 2:
                fondoNivel2.SetActive(true);
                break;

            case 3:
                fondoNivel3.SetActive(true);
                break;

            default:
                fondoNivel1.SetActive(true);
                Debug.LogWarning("Nivel no reconocido. Se activa el fondo del nivel 1.");
                break;
        }
    }
}
