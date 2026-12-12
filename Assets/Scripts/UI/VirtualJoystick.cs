using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private Image bg; // imagen de fondo del joystick
    [SerializeField] private Image handle; // imagen del mango del joystick
    [SerializeField] private float handleRange = 80f; // radio en píxeles para el recorrido del mango

    public Vector2 Direction { get; private set; } // dirección normalizada del joystick (-1..1)

    private RectTransform bgRT, handleRT;
    private Vector2 startPos; // posición inicial del mango

    private void Awake()
    {
        // asigna referencias
        if (!bg) bg = GetComponent<Image>();
        if (!handle) handle = transform.GetChild(0).GetComponent<Image>();
        bgRT = bg.rectTransform;
        handleRT = handle.rectTransform;
        startPos = handleRT.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData e)  { OnDrag(e); }  // comenzar a arrastrar
    public void OnPointerUp(PointerEventData e)
    {
        // soltar: resetear dirección y posición del mango
        Direction = Vector2.zero;
        handleRT.anchoredPosition = startPos;
    }

    public void OnDrag(PointerEventData e)
    {
        // convertir pantalla -> espacio local del fondo
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            bgRT, e.position, e.pressEventCamera, out var localPoint);

        // normalizar dentro del círculo del joystick
        var v = localPoint / (bgRT.sizeDelta * 0.5f);
        v = Vector2.ClampMagnitude(v, 1f);
        Direction = v;
        // mover el mango según la dirección
        handleRT.anchoredPosition = v * handleRange;
    }
}
