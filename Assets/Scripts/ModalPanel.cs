using TMPro;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

// Dimmed full screen layer with a centered box, shared by the Pause and Win screens.
internal static class ModalPanel
{
    internal static readonly Color Ink = new Color32(42, 30, 63, 255);
    internal static readonly Color Box = new Color32(123, 74, 140, 255);
    internal static readonly Color Gold = new Color32(255, 200, 69, 255);
    internal static readonly Color Cream = new Color32(255, 241, 220, 255);

    internal static RectTransform Create(string name, Transform parent, Vector2 low, Vector2 high, string title, out RectTransform root)
    {
        root = Region(name, parent, Vector2.zero, Vector2.one);
        root.gameObject.AddComponent<Image>().color = new Color32(20, 13, 34, 205);
        var group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0;
        group.DOFade(1, .25f).SetUpdate(true).SetLink(root.gameObject);

        var frame = Panel("ModalFrame", root, low, high, Ink);
        var box = Panel("ModalBox", frame, Vector2.zero, Vector2.one, Box);
        box.offsetMin = Vector2.one * 8;
        box.offsetMax = Vector2.one * -8;
        Frame(box.GetComponent<Image>());
        frame.localScale = Vector3.one * .6f;
        frame.DOScale(1, .35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(root.gameObject);

        Label(Region("ModalTitle", box, new(.08f, .82f), new(.92f, .96f)), title, 72, Cream).fontStyle = FontStyles.Bold;
        return box;
    }
}