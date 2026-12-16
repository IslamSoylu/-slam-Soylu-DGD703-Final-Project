using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class PaintingScrollRect : ScrollRect
{
    internal Func<Vector2, Camera, bool> CanStartStroke;
    internal Action<Vector2, Vector2, Camera> PaintStroke;

    internal bool PanOnly { get; set; }

    private int? brushPointer;
    private int? panPointer;
    private Vector2 lastPosition;

    public override void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (!PanOnly && eventData.button == PointerEventData.InputButton.Left && CanStartStroke(eventData.pressPosition, eventData.pressEventCamera))
            eventData.useDragThreshold = false;
        base.OnInitializePotentialDrag(eventData);
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (brushPointer.HasValue || panPointer.HasValue)
            return;

        if (!PanOnly && eventData.button == PointerEventData.InputButton.Left && CanStartStroke(eventData.pressPosition, eventData.pressEventCamera))
        {
            StopMovement();
            brushPointer = eventData.pointerId;
            lastPosition = eventData.pressPosition;
            OnDrag(eventData);
            return;
        }

        panPointer = eventData.pointerId;
        Pan(eventData, base.OnBeginDrag);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (brushPointer == eventData.pointerId)
        {
            PaintStroke(lastPosition, eventData.position, eventData.pressEventCamera);
            lastPosition = eventData.position;
        }
        else if (panPointer == eventData.pointerId)
        {
            Pan(eventData, base.OnDrag);
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (brushPointer == eventData.pointerId)
        {
            OnDrag(eventData);
            brushPointer = null;
        }
        else if (panPointer == eventData.pointerId)
        {
            Pan(eventData, base.OnEndDrag);
            panPointer = null;
        }
    }

    protected override void OnDisable()
    {
        brushPointer = null;
        panPointer = null;
        base.OnDisable();
    }

    private static void Pan(PointerEventData eventData, Action<PointerEventData> send)
    {
        var originalButton = eventData.button;
        eventData.button = PointerEventData.InputButton.Left;
        try
        {
            send(eventData);
        }
        finally
        {
            eventData.button = originalButton;
        }
    }
}
