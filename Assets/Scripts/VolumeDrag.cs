using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Lets the volume meter be pressed and dragged like a slider.
public sealed class VolumeDrag : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    internal RectTransform First;
    internal RectTransform Last;
    internal Action<float> Changed;

    public void OnPointerDown(PointerEventData eventData) => Report(eventData);

    public void OnDrag(PointerEventData eventData) => Report(eventData);

    private void Report(PointerEventData eventData)
    {
        var area = (RectTransform)transform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out var point))
            return;

        // The level runs from the left edge of the first bar to the right edge of the last one.
        float left = area.InverseTransformPoint(First.TransformPoint(new Vector3(First.rect.xMin, 0))).x;
        float right = area.InverseTransformPoint(Last.TransformPoint(new Vector3(Last.rect.xMax, 0))).x;
        Changed?.Invoke(Mathf.InverseLerp(left, right, point.x));
    }
}
