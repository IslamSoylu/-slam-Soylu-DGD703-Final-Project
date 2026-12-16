using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class GaragePainting : MonoBehaviour
{
    private const string SaveKey = "PixelGarage.BmwM8.Paint.v1";
    private static readonly Color Ink = new Color32(17, 27, 43, 255);
    private static readonly Color Surface = new Color32(239, 244, 249, 255);
    private static readonly Color Blue = new Color32(24, 53, 129, 255);
    private readonly int width = BmwM8Pattern.Width;
    private readonly int height = BmwM8Pattern.Height;
    private readonly Image[] swatchFrames = new Image[8];
    private char[] painted;
    private int total;
    private int progress;
    private int selected = 1;
    private bool dirty;
    private float zoom = 1;
    private RectTransform overlay;
    private RectTransform screen;
    private RectTransform viewport;
    private RectTransform board;
    private ScrollRect scroll;
    private Vector2 viewportSize;
    private Text status;
    private Image[] cellImages;
    private Text[] cellLabels;
    private Texture2D preview;
    private Font font;
    private Action close;

    internal void Open(Transform canvas, Action onClose)
    {
        close = onClose;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        preview = BmwM8Pattern.CreatePreview();
        LoadProgress();
        overlay = Region("Garage", canvas, Vector2.zero, Vector2.one);
        overlay.SetAsLastSibling();
        overlay.gameObject.AddComponent<Image>().color = Color.white;
        ShowCollection();
    }

    private void LoadProgress()
    {
        string saved = PlayerPrefs.GetString(SaveKey);
        painted = new string('0', width * height).ToCharArray();
        for (int i = 0; i < painted.Length; i++)
        {
            if (BmwM8Pattern.NumberAt(i % width, i / width) == 0)
                continue;
            total++;
            if (saved.Length == painted.Length && saved[i] == '1')
            {
                painted[i] = '1';
                progress++;
            }
        }
    }

    private void ShowPainting()
    {
        NewScreen("Painting", "BMW M8", "Vehicles", () => ShowCountry(0));
        status = Label(Region("Progress", screen, new(.07f, .79f), new(.93f, .85f)), "", 35, Ink);
        zoom = 1;
        viewportSize = Vector2.zero;

        var scrollArea = Region("Board scroll area", screen, new(.05f, .24f), new(.95f, .78f));
        var paintScroll = scrollArea.gameObject.AddComponent<PaintingScrollRect>();
        paintScroll.CanStartStroke = CanStartStroke;
        paintScroll.PaintStroke = PaintStroke;
        scroll = paintScroll;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.inertia = false;
        viewport = Region("Board viewport", scrollArea, Vector2.zero, Vector2.one);
        viewport.gameObject.AddComponent<Image>().color = Surface;
        viewport.gameObject.AddComponent<RectMask2D>();
        board = Region("Pixel grid", viewport, new(.5f, .5f), new(.5f, .5f));
        scroll.viewport = viewport;
        scroll.content = board;
        cellImages = new Image[width * height];
        cellLabels = new Text[width * height];

        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int number = BmwM8Pattern.NumberAt(x, y);
            if (number == 0)
                continue;

            int cell = y * width + x;
            var low = new Vector2((float)x / width, 1f - (float)(y + 1) / height);
            var high = new Vector2((float)(x + 1) / width, 1f - (float)y / height);
            var frame = Region($"Cell {x},{y}", board, low, high);
            frame.gameObject.AddComponent<Image>().color = new Color32(169, 183, 200, 255);
            var face = Region("Paint", frame, Vector2.zero, Vector2.one);
            face.offsetMin = new Vector2(.5f, .5f);
            face.offsetMax = new Vector2(-.5f, -.5f);
            var image = face.gameObject.AddComponent<Image>();
            var label = Label(Region("Number", face, Vector2.zero, Vector2.one), number.ToString(), 90, Ink);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            cellImages[cell] = image;
            cellLabels[cell] = label;
            button.onClick.AddListener(() => PaintCell(cell, number, image, label));
            DisplayCell(cell, number, image, label);
        }

        MakeButton("Zoom out", screen, new(.06f, .155f), new(.22f, .225f), "−", () => SetZoom(zoom / 1.5f), Surface, Ink);
        MakeButton("Fit board", screen, new(.24f, .155f), new(.40f, .225f), "Fit", () => SetZoom(1), Surface, Ink);
        MakeButton("Zoom in", screen, new(.42f, .155f), new(.58f, .225f), "+", () => SetZoom(zoom * 1.5f), Surface, Ink);

        Button panMode = null;
        panMode = MakeButton("Pan mode", screen, new(.60f, .155f), new(.94f, .225f), "Pan board", () =>
        {
            paintScroll.PanOnly = !paintScroll.PanOnly;
            panMode.GetComponentInChildren<Text>().text = paintScroll.PanOnly ? "Resume painting" : "Pan board";
        }, Surface, Ink);

        Button selectedSwatch = null;
        for (int i = 0; i < 8; i++)
        {
            int number = i + 1;
            var frame = Region($"Swatch {number}", screen, new(.05f + i * .113f, .045f), new(.151f + i * .113f, .135f));
            swatchFrames[i] = frame.gameObject.AddComponent<Image>();
            Color background = BmwM8Pattern.Palette[i];
            var swatch = MakeButton($"Color {number}", frame, new(.075f, .075f), new(.925f, .925f),
                number.ToString(), () => SelectColor(number), background, i is 2 or 3 or 7 ? Ink : Color.white);
            if (number == selected)
                selectedSwatch = swatch;
        }
        SelectColor(selected);
        selectedSwatch.Select();
    }

    private bool CanStartStroke(Vector2 position, Camera eventCamera)
    {
        int cell = CellAt(GridPosition(position, eventCamera));
        return cell >= 0 && cellImages[cell] != null;
    }

    private Vector2 GridPosition(Vector2 position, Camera eventCamera)
    {
        Rect rect = board.rect;
        if (rect.width <= 0 || rect.height <= 0 ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(board, position, eventCamera, out var local))
            return -Vector2.one;
        return new Vector2((local.x - rect.xMin) * width / rect.width,
            (rect.yMax - local.y) * height / rect.height);
    }

    private int CellAt(Vector2 point)
    {
        if (point.x < 0 || point.x >= width || point.y < 0 || point.y >= height)
            return -1;
        return (int)point.y * width + (int)point.x;
    }

    private void PaintStroke(Vector2 from, Vector2 to, Camera eventCamera)
    {
        Vector2 start = GridPosition(from, eventCamera);
        Vector2 end = GridPosition(to, eventCamera);
        // Sample the segment at sub-cell intervals even when the pointer moves several cells per frame.
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(start, end) * 4));
        for (int i = 0; i <= steps; i++)
        {
            float fraction = (float)i / steps;
            if (!RectTransformUtility.RectangleContainsScreenPoint(viewport, Vector2.Lerp(from, to, fraction), eventCamera))
                continue;

            int cell = CellAt(Vector2.Lerp(start, end, fraction));
            if (cell >= 0 && cellImages[cell] != null && BmwM8Pattern.NumberAt(cell % width, cell / width) == selected)
                PaintCell(cell, selected, cellImages[cell], cellLabels[cell]);
        }
    }

    private void PaintCell(int cell, int number, Image image, Text label)
    {
        if (painted[cell] == '1')
            return;
        if (number != selected)
        {
            status.text = $"This cell needs color {number}";
            return;
        }

        painted[cell] = '1';
        progress++;
        dirty = true;
        DisplayCell(cell, number, image, label);
        UpdateStatus();
        if (progress == total)
            Save();
    }

    private void DisplayCell(int cell, int number, Image image, Text label)
    {
        bool filled = painted[cell] == '1';
        image.color = filled ? BmwM8Pattern.Palette[number - 1] : Color.white;
        label.enabled = !filled;
    }

    private void SelectColor(int number)
    {
        selected = number;
        for (int i = 0; i < swatchFrames.Length; i++)
            swatchFrames[i].color = i + 1 == selected ? Blue : Surface;
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        status.text = progress == total
            ? $"BMW M8 complete  ·  {total}/{total}"
            : $"Color {selected}  ·  {progress}/{total}  ·  Tap or drag to paint";
    }

    private void SetZoom(float value)
    {
        zoom = Mathf.Clamp(value, 1, 4);
        ResizeBoard();
        board.anchoredPosition = Vector2.zero;
        scroll.StopMovement();
    }

    private void ResizeBoard()
    {
        viewportSize = viewport.rect.size;
        float fittedCell = Mathf.Min(viewportSize.x / width, viewportSize.y / height);
        board.sizeDelta = new Vector2(width, height) * (fittedCell * zoom);
        scroll.horizontal = board.sizeDelta.x > viewportSize.x;
        scroll.vertical = board.sizeDelta.y > viewportSize.y;
    }

    private void LateUpdate()
    {
        if (viewport != null && viewport.rect.size != viewportSize)
        {
            ResizeBoard();
            board.anchoredPosition = Vector2.zero;
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            navigateBack?.Invoke();
        }
    }

    private void NewScreen(string name, string title, string backText, Action back)
    {
        if (screen != null)
        {
            screen.gameObject.SetActive(false);
            Destroy(screen.gameObject);
        }
        navigateBack = back;
        viewport = null;
        screen = Region(name, overlay, Vector2.zero, Vector2.one);
        MakeButton(backText, screen, new(.05f, .90f), new(.29f, .97f), backText, back, Surface, Ink).Select();
        Label(Region("Title", screen, new(.31f, .89f), new(.95f, .98f)), title, 64, Ink, TextAnchor.MiddleLeft);
    }

    private void Close()
    {
        overlay.gameObject.SetActive(false);
        Destroy(overlay.gameObject);
        Destroy(this);
        close();
    }

    private void Save()
    {
        if (!dirty)
            return;
        PlayerPrefs.SetString(SaveKey, new string(painted));
        PlayerPrefs.Save();
        dirty = false;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            Save();
    }

    private void OnApplicationQuit() => Save();

    private void OnDestroy()
    {
        Save();
        if (preview != null)
            Destroy(preview);
    }

    private static RectTransform Region(string name, Transform parent, Vector2 low, Vector2 high)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = low;
        rect.anchorMax = high;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private Text Label(RectTransform rect, string value, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.text = value;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 1;
        label.resizeTextMaxSize = size;
        label.raycastTarget = false;
        return label;
    }

    private Button MakeButton(string name, Transform parent, Vector2 low, Vector2 high, string caption, Action action, Color background, Color foreground)
    {
        var rect = Region(name, parent, low, high);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = background;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.selectedColor = Color.white;
        button.colors = colors;
        button.onClick.AddListener(() => action());
        if (caption.Length > 0)
            Label(Region("Label", rect, new(.07f, .04f), new(.93f, .96f)), caption, 40, foreground);
        return button;
    }
}
