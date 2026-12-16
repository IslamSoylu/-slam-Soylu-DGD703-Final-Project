using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Small helpers for the screens that are built from code.
internal static class UiFactory
{
    private static Sprite frame;

    // Gives an image the 9-sliced pixel outline; the image colour tints its face.
    internal static void Frame(Image image)
    {
        if (frame == null)
            frame = Resources.Load<Sprite>("UI_Button_Pixel");
        image.sprite = frame;
        image.type = Image.Type.Sliced;
    }

    internal static RectTransform Region(string name, Transform parent, Vector2 low, Vector2 high)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = low;
        rect.anchorMax = high;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    internal static RectTransform Panel(string name, Transform parent, Vector2 low, Vector2 high, Color color)
    {
        var panel = Region(name, parent, low, high);
        var image = panel.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return panel;
    }

    internal static TextMeshProUGUI Label(RectTransform rect, string value, int size, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        // The font is the default in TMP Settings (Pixelify Sans).
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = value;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.enableAutoSizing = true;
        label.fontSizeMin = 1;
        label.fontSizeMax = size;
        label.raycastTarget = false;
        return label;
    }

    internal static Button MakeButton(string name, Transform parent, Vector2 low, Vector2 high, string caption, Action action, Color background, Color foreground)
    {
        var rect = Region(name, parent, low, high);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = background;
        Frame(image);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.selectedColor = Color.white;
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            ClickSound.Play();
            action();
        });
        if (caption.Length > 0)
            Label(Region("Label", rect, new(.07f, .04f), new(.93f, .96f)), caption, 40, foreground);
        return button;
    }
}