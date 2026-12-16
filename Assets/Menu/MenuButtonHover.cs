using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Graphic graphic;
    private Color original;

    private void Awake()
    {
        graphic = GetComponent<Button>().targetGraphic;
        original = graphic.color;
    }

    public void OnPointerEnter(PointerEventData data)
    {
        graphic.color = new Color(original.r * 0.84f, original.g * 0.84f,
            original.b * 0.84f, original.a);
    }

    public void OnPointerExit(PointerEventData data) => graphic.color = original;
    private void OnDisable() => graphic.color = original;
}
