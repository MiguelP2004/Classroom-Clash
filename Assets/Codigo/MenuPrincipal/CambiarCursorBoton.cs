
using UnityEngine;
using UnityEngine.EventSystems;

public class CambiarCursorBoton : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        ControladorCursor.instancia.EntrarBoton();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ControladorCursor.instancia.SalirBoton();
    }
}
