using TMPro;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.InputSystem.Controls;
using DG.Tweening;
using static UiFactory;

public sealed class GaragePainting : MonoBehaviour
{
    private static readonly Color Ink = new Color32(42, 30, 63, 255);
    private static readonly Color Surface = new Color32(255, 241, 220, 255);
    private static readonly Color Blue = new Color32(255, 138, 61, 255);
    private Vehicle vehicle;
    private int width;
    private int height;
    private readonly RectTransform[] swatches = new RectTransform[8];
    private readonly int[] remaining = new int[8];
    private RectTransform progressFill;
    private TextMeshProUGUI progressPercent;
    private int streak;
    private float lastStroke;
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
    private TextMeshProUGUI status;
    // The pixel font's 2/8 and 5/S look alike, so paint numbers use a plain one.
    private static TMP_FontAsset NumberFont => Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
    private Image[] cellImages;
    private TextMeshProUGUI[] cellLabels;
    private RectTransform modal;
    private SettingsPanel settings;
    private Action escape;
    private PaintEffects effects;
    private float pinchDistance;
    private Vector2 pinchMiddle;
    private Action close;
    private static readonly string[] CountryNames = { "German Cars", "Japanese Cars", "Italian Cars" };
    private static readonly Color32[][] FlagColors =
    {
        new Color32[] { new(30, 33, 42, 255), new(205, 46, 51, 255), new(246, 190, 52, 255) },
        new Color32[] { new(255, 255, 255, 255), new(194, 33, 65, 255) },
        new Color32[] { new(34, 145, 97, 255), new(255, 255, 255, 255), new(203, 55, 66, 255) }
    };
    private static readonly Color Muted = new Color32(103, 82, 120, 255);
    private static readonly Color Border = new Color32(255, 200, 69, 255);
    private static readonly Color Stage = new Color32(228, 217, 239, 255);

    private static int CompletedCount => VehicleCatalog.German.Count(v => v.PaintedCount() == v.CellCount);

    internal void Open(Transform canvas, SettingsPanel settingsPanel, Action onClose)
    {
        close = onClose;
        settings = settingsPanel;
        settings.Closed = ShowPause;
        overlay = Region("GarageOverlay", canvas, Vector2.zero, Vector2.one);
        overlay.SetAsLastSibling();
        // The garage from the main menu stays visible, dimmed so the screens stay readable.
        overlay.gameObject.AddComponent<Image>().color = new Color32(20, 13, 34, 150);
        ShowCollection();
    }

    private void LoadProgress(Vehicle chosen)
    {
        vehicle = chosen;
        width = vehicle.Width;
        height = vehicle.Height;
        total = vehicle.CellCount;
        progress = 0;
        selected = 1;
        dirty = false;
        streak = 0;
        Array.Clear(remaining, 0, remaining.Length);
        string saved = PlayerPrefs.GetString(vehicle.SaveKey);
        painted = new string('0', width * height).ToCharArray();
        for (int i = 0; i < painted.Length; i++)
        {
            if (vehicle.NumberAt(i % width, i / width) == 0)
                continue;
            if (saved.Length == painted.Length && saved[i] == '1')
            {
                painted[i] = '1';
                progress++;
            }
            else
                remaining[vehicle.NumberAt(i % width, i / width) - 1]++;
        }
    }

    private void ShowPainting(Vehicle chosen)
    {
        LoadProgress(chosen);
        NewScreen("Painting", vehicle.Name, "Vehicles", () => ShowCountry(0));
        ((RectTransform)screen.Find("Title")).anchorMax = new(.77f, .98f);
        var pause = MakeButton("PauseButton", screen, new(.80f, .90f), new(.95f, .97f), "Pause", ShowPause, ModalPanel.Gold, ModalPanel.Ink);
        pause.gameObject.AddComponent<ButtonPunch>();
        escape = ShowPause;
        status = Label(Region("Progress", screen, new(.07f, .822f), new(.93f, .868f)), "", 35, ModalPanel.Cream);
        AddProgressBar();
        zoom = 1;
        viewportSize = Vector2.zero;

        var scrollArea = Region("BoardScrollArea", screen, new(.05f, .24f), new(.95f, .78f));
        var paintScroll = scrollArea.gameObject.AddComponent<PaintingScrollRect>();
        paintScroll.CanStartStroke = CanStartStroke;
        paintScroll.PaintStroke = PaintStroke;
        paintScroll.Wheel = (delta, position, eventCamera) =>
        {
            if (delta != 0)
                ZoomAt(zoom * (delta > 0 ? 1.15f : 1 / 1.15f), ViewportPoint(position, eventCamera));
        };
        pinchDistance = 0;
        scroll = paintScroll;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.inertia = false;
        viewport = Region("BoardViewport", scrollArea, Vector2.zero, Vector2.one);
        var boardBackground = viewport.gameObject.AddComponent<Image>();
        boardBackground.color = Surface;
        Frame(boardBackground);
        viewport.gameObject.AddComponent<RectMask2D>();
        board = Region("PixelGrid", viewport, new(.5f, .5f), new(.5f, .5f));
        scroll.viewport = viewport;
        scroll.content = board;
        effects = Region("PaintEffects", viewport, Vector2.zero, Vector2.one).gameObject.AddComponent<PaintEffects>();
        cellImages = new Image[width * height];
        cellLabels = new TextMeshProUGUI[width * height];

        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int number = vehicle.NumberAt(x, y);
            if (number == 0)
                continue;

            int cell = y * width + x;
            var low = new Vector2((float)x / width, 1f - (float)(y + 1) / height);
            var high = new Vector2((float)(x + 1) / width, 1f - (float)y / height);
            var frame = Region($"Cell_{x}_{y}", board, low, high);
            frame.gameObject.AddComponent<Image>().color = new Color32(169, 183, 200, 255);
            var face = Region("Paint", frame, Vector2.zero, Vector2.one);
            face.offsetMin = new Vector2(.5f, .5f);
            face.offsetMax = new Vector2(-.5f, -.5f);
            var image = face.gameObject.AddComponent<Image>();
            var label = Label(Region("Number", face, Vector2.zero, Vector2.one), number.ToString(), 90, Ink);
            label.font = NumberFont;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            cellImages[cell] = image;
            cellLabels[cell] = label;
            button.onClick.AddListener(() => PaintCell(cell, number, image, label));
            DisplayCell(cell, number, image, label);
        }

        MakeButton("ZoomOutButton", screen, new(.05f, .155f), new(.175f, .225f), "−", () => SetZoom(zoom / 1.5f), Surface, Ink);
        MakeButton("FitBoardButton", screen, new(.19f, .155f), new(.335f, .225f), "Fit", () => SetZoom(1), Surface, Ink);
        MakeButton("ZoomInButton", screen, new(.35f, .155f), new(.475f, .225f), "+", () => SetZoom(zoom * 1.5f), Surface, Ink);

        Button panMode = null;
        AddClearButton();
        panMode = MakeButton("PanModeButton", screen, new(.49f, .155f), new(.745f, .225f), "Pan board", () =>
        {
            paintScroll.PanOnly = !paintScroll.PanOnly;
            panMode.GetComponentInChildren<TMP_Text>().text = paintScroll.PanOnly ? "Resume painting" : "Pan board";
        }, Surface, Ink);

        Button selectedSwatch = null;
        for (int i = 0; i < 8; i++)
        {
            int number = i + 1;
            var frame = Region($"Swatch_{number}", screen, new(.05f + i * .113f, .045f), new(.151f + i * .113f, .135f));
            swatches[i] = frame;
            Color background = vehicle.Palette[i];
            var swatch = MakeButton($"ColorButton_{number}", frame, new(.04f, .12f), new(.96f, .98f),
                number.ToString(), () => SelectColor(number), background, background.grayscale > .55f ? Ink : Color.white);
            swatch.GetComponentInChildren<TMP_Text>().font = NumberFont;
            if (number == selected)
                selectedSwatch = swatch;
            if (remaining[i] == 0)
                MarkColorDone(number);
        }
        SelectColor(selected);
        selectedSwatch.Select();
        if (progress == total)
            RevealArt();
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
            if (cell >= 0 && cellImages[cell] != null && vehicle.NumberAt(cell % width, cell / width) == selected)
                PaintCell(cell, selected, cellImages[cell], cellLabels[cell]);
        }
    }

    private void PaintCell(int cell, int number, Image image, TextMeshProUGUI label)
    {
        if (painted[cell] == '1' || ((PaintingScrollRect)scroll).Pinching)
            return;
        if (number != selected)
        {
            status.text = $"This cell needs color {number}";
            return;
        }

        painted[cell] = '1';
        progress++;
        dirty = true;
        if (--remaining[number - 1] == 0)
            MarkColorDone(number);
        ShowProgressBar(true);
        if (progress < total)
            CountCombo();
        DisplayCell(cell, number, image, label);
        effects.Play(image.rectTransform, vehicle.Palette[number - 1]);
        UpdateStatus();
        PopStatus();
        if (progress == total)
        {
            Save();
            RevealArt();
            ShowWin();
        }
    }

    // A finished board turns into the car's real artwork. It follows zoom and pan with the grid.
    private void RevealArt()
    {
        var artwork = Resources.Load<Texture2D>($"UI_Card_{vehicle.Id}");
        if (artwork == null || board.Find("FinishedArt") != null)
            return;

        var cover = Panel("FinishedArt", board, Vector2.zero, Vector2.one, ModalPanel.Cream);
        DisplayArt(Region("ArtArea", cover, new(.01f, .01f), new(.99f, .99f)), "FinishedPicture", artwork);
        cover.gameObject.AddComponent<CanvasGroup>().DOFade(1, .8f).From(0).SetUpdate(true).SetLink(cover.gameObject);
    }

    private void PopStatus()
    {
        status.rectTransform.DOKill(true);
        status.rectTransform.DOPunchScale(Vector3.one * .12f, .2f, 8, .6f).SetLink(status.gameObject);
    }

    private void ShowPause()
    {
        CloseModal();
        overlay.gameObject.SetActive(true);
        modal = PausePanel.Show(overlay, Resume, ShowSettings, Close);
        LockScreen(true);
        escape = Resume;
    }

    private void Resume()
    {
        CloseModal();
        LockScreen(false);
        escape = ShowPause;
    }

    // The settings live on the garage background, behind the painting screens.
    private void ShowSettings()
    {
        CloseModal();
        overlay.gameObject.SetActive(false);
        settings.Open();
        escape = settings.Close;
    }

    private void ShowWin()
    {
        CloseModal();
        modal = WinPanel.Show(overlay, vehicle, PaintAgain, Close);
        LockScreen(true);
        escape = () => ShowCountry(0);
    }

    // Clearing throws away a lot of work, so it takes a second press.
    private void AddClearButton()
    {
        TMP_Text caption = null;
        float armedUntil = 0;
        var clear = MakeButton("ClearButton", screen, new(.76f, .155f), new(.95f, .225f), "Clear", () =>
        {
            if (Time.unscaledTime < armedUntil)
            {
                PaintAgain();
                return;
            }
            armedUntil = Time.unscaledTime + 3;
            caption.text = "Sure?";
            DOVirtual.DelayedCall(3, () => caption.text = "Clear").SetLink(caption.gameObject);
        }, ModalPanel.Gold, ModalPanel.Ink);
        caption = clear.GetComponentInChildren<TMP_Text>();
    }

    private void PaintAgain()
    {
        PlayerPrefs.DeleteKey(vehicle.SaveKey);
        PlayerPrefs.Save();
        dirty = false;
        ShowPainting(vehicle);
    }

    private void CloseModal()
    {
        if (modal == null)
            return;

        modal.gameObject.SetActive(false);
        Destroy(modal.gameObject);
        modal = null;
    }

    private void LockScreen(bool locked)
    {
        if (!screen.TryGetComponent<CanvasGroup>(out var group))
            group = screen.gameObject.AddComponent<CanvasGroup>();
        group.interactable = !locked;
    }

    private void DisplayCell(int cell, int number, Image image, TextMeshProUGUI label)
    {
        bool filled = painted[cell] == '1';
        image.color = filled ? vehicle.Palette[number - 1] : Color.white;
        label.enabled = !filled;
    }

    private void SelectColor(int number)
    {
        selected = number;
        // The chosen color grows and gets a marker under it; there is no frame around the others.
        for (int i = 0; i < swatches.Length; i++)
        {
            bool chosen = i + 1 == selected;
            var old = swatches[i].Find("SelectedMarker");
            if (old != null)
            {
                old.name = "OldMarker";
                Destroy(old.gameObject);
            }
            if (chosen)
                Panel("SelectedMarker", swatches[i], new(.12f, -.04f), new(.88f, .06f), Blue);
            swatches[i].DOKill();
            swatches[i].DOScale(chosen ? 1.2f : 1f, .15f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(swatches[i].gameObject);
        }
        UpdateStatus();
    }

    // A finished color goes dark and gets a tick.
    private void MarkColorDone(int number)
    {
        var button = swatches[number - 1].GetChild(0);
        if (button.Find("DoneShade") != null)
            return;

        var shade = Panel("DoneShade", button, Vector2.zero, Vector2.one, new Color32(20, 13, 34, 185));
        TickStroke(shade, new(.36f, .40f), .26f, -45);
        TickStroke(shade, new(.60f, .50f), .52f, 45);
        shade.DOPunchScale(Vector3.one * .2f, .3f).SetUpdate(true).SetLink(shade.gameObject);
    }

    private static void TickStroke(Transform parent, Vector2 center, float length, float angle)
    {
        var stroke = Panel("Tick", parent, center, center, new Color32(120, 235, 140, 255));
        stroke.sizeDelta = new Vector2(length * 110, 13);
        stroke.localEulerAngles = new Vector3(0, 0, angle);
    }

    private void AddProgressBar()
    {
        var bar = Panel("CompleteBar", screen, new(.07f, .792f), new(.93f, .815f), Ink);
        progressFill = Panel("CompleteFill", bar, Vector2.zero, new(0, 1), new Color32(96, 214, 160, 255));
        progressPercent = Label(Region("CompletePercent", bar, Vector2.zero, Vector2.one), "", 34, Color.white);
        ShowProgressBar(false);
    }

    private void ShowProgressBar(bool animate)
    {
        var target = new Vector2(total > 0 ? (float)progress / total : 0, 1);
        progressFill.DOKill();
        if (animate)
            progressFill.DOAnchorMax(target, .2f).SetUpdate(true).SetLink(progressFill.gameObject);
        else
            progressFill.anchorMax = target;
        progressPercent.text = $"{progress * 100 / Mathf.Max(1, total)}% complete";
    }

    // Cells painted without a pause build a combo that is praised on screen.
    private void CountCombo()
    {
        float now = Time.unscaledTime;
        streak = now - lastStroke < .8f ? streak + 1 : 1;
        lastStroke = now;

        string word = streak == 10 ? "Nice!"
            : streak == 25 ? "Great!"
            : streak == 50 ? "Excellent!"
            : streak % 100 == 0 ? "Amazing!"
            : null;
        if (word != null)
            Celebration.Praise(screen, word);
    }

    private void UpdateStatus()
    {
        status.text = progress == total
            ? $"{vehicle.Name} complete  ·  {total}/{total}"
            : $"Color {selected}  ·  {progress}/{total}  ·  Tap or drag to paint";
    }

    private void SetZoom(float value) => ZoomAt(value, Vector2.zero);

    // Zooms while the board stays still under the given viewport point.
    private void ZoomAt(float value, Vector2 point)
    {
        float previous = zoom;
        zoom = Mathf.Clamp(value, 1, 4);
        Vector2 position = point - (point - board.anchoredPosition) * (zoom / previous);
        ResizeBoard();
        MoveBoard(position);
        scroll.StopMovement();
    }

    private void MoveBoard(Vector2 position)
    {
        Vector2 limit = Vector2.Max(Vector2.zero, (board.sizeDelta - viewportSize) / 2);
        board.anchoredPosition = new Vector2(Mathf.Clamp(position.x, -limit.x, limit.x),
            Mathf.Clamp(position.y, -limit.y, limit.y));
    }

    private Vector2 ViewportPoint(Vector2 screenPosition, Camera eventCamera)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screenPosition, eventCamera, out var local);
        return local - viewport.rect.center;
    }

    // Two fingers zoom the board and move it together.
    private void HandlePinch()
    {
        if (viewport == null || modal != null || !viewport.gameObject.activeInHierarchy || Touchscreen.current == null)
            return;

        TouchControl first = null, second = null;
        foreach (var touch in Touchscreen.current.touches)
        {
            if (!touch.press.isPressed)
                continue;
            if (first == null)
                first = touch;
            else
            {
                second = touch;
                break;
            }
        }

        var paintScroll = (PaintingScrollRect)scroll;
        if (second == null)
        {
            pinchDistance = 0;
            // The finger left on the screen must be lifted before it can paint again.
            if (first == null && paintScroll.Pinching)
                paintScroll.Pinching = false;
            return;
        }

        Vector2 a = first.position.ReadValue();
        Vector2 b = second.position.ReadValue();
        float distance = Vector2.Distance(a, b);
        Vector2 middle = ViewportPoint((a + b) / 2, null);
        paintScroll.Pinching = true;
        if (pinchDistance > 0 && distance > 0)
        {
            MoveBoard(board.anchoredPosition + middle - pinchMiddle);
            ZoomAt(zoom * distance / pinchDistance, middle);
        }
        pinchDistance = distance;
        pinchMiddle = middle;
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
        HandlePinch();
        if (viewport != null && viewport.rect.size != viewportSize)
        {
            ResizeBoard();
            board.anchoredPosition = Vector2.zero;
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            escape?.Invoke();
        }
    }

    private void NewScreen(string name, string title, string backText, Action back)
    {
        if (screen != null)
        {
            screen.gameObject.SetActive(false);
            Destroy(screen.gameObject);
        }
        CloseModal();
        escape = back;
        viewport = null;
        screen = Region(name, overlay, Vector2.zero, Vector2.one);
        MakeButton("BackButton", screen, new(.05f, .90f), new(.29f, .97f), backText, back, ModalPanel.Gold, ModalPanel.Ink).Select();
        Label(Region("Title", screen, new(.31f, .89f), new(.79f, .98f)), title, 64, ModalPanel.Cream, TextAlignmentOptions.Left)
            .textWrappingMode = TextWrappingModes.NoWrap;
    }

    private void Close()
    {
        Save();
        close();
    }

    private void Save()
    {
        if (!dirty)
            return;
        PlayerPrefs.SetString(vehicle.SaveKey, new string(painted));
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
    }

    private void ShowCollection()
    {
        NewScreen("VehicleSelection", "Vehicle Collection", "Main menu", Close);
        CollectionText("CategoryHeading", screen, new(.055f, .77f), new(.945f, .85f), "Choose a country", 43, ModalPanel.Cream, true);
        Button first = null;
        for (int i = 0; i < CountryNames.Length; i++)
        {
            int country = i;
            float top = .735f - i * .205f;
            Button category = MakeButton(CountryNames[i].Replace(" ", ""), screen, new(.055f, top - .17f), new(.945f, top),
                "", () => ShowCountry(country), Border, Ink);
            var panel = Panel("CategoryCard", category.transform, Vector2.zero, Vector2.one, Surface);
            panel.offsetMin = Vector2.one * 8;
            panel.offsetMax = Vector2.one * -8;
            Frame(panel.GetComponent<Image>());
            Panel("CategoryAccent", panel, new(.02f, .08f), new(.032f, .92f), Blue);
            var flagArea = Region("FlagArea", panel, new(.05f, .20f), new(.23f, .80f));
            DrawFlag(flagArea, country);
            CollectionText("CategoryName", panel, new(.28f, .44f), new(.84f, .86f), CountryNames[i], 44, Ink, true);
            CollectionText("CategoryProgress", panel, new(.28f, .11f), new(.84f, .45f),
                $"{(i == 0 ? CompletedCount : 0)}/{VehicleCatalog.German.Length} completed", 27, Muted);
            CollectionText("CategoryArrow", panel, new(.88f, .22f), new(.96f, .77f), "›", 45, Blue, true);
            var navigation = category.colors;
            navigation.highlightedColor = new Color32(82, 134, 241, 255);
            navigation.selectedColor = navigation.highlightedColor;
            category.colors = navigation;
            first ??= category;
        }
        first.Select();
    }

    private void ShowCountry(int country)
    {
        Save();
        NewScreen("CountryVehicles", CountryNames[country], "Collections", ShowCollection);
        CollectionText("CountryProgress", screen, new(.055f, .77f), new(.945f, .85f),
            $"{(country == 0 ? CompletedCount : 0)}/{VehicleCatalog.German.Length} completed", 37, ModalPanel.Cream);

        if (country != 0)
        {
            var empty = Panel("EmptyCollection", screen, new(.055f, .19f), new(.945f, .73f), Surface);
            Frame(empty.GetComponent<Image>());
            DrawFlag(Region("FlagArea", empty, new(.40f, .58f), new(.60f, .84f)), country);
            Label(Region("EmptyTitle", empty, new(.10f, .30f), new(.90f, .55f)),
                "No vehicles available yet", 51, Ink).fontStyle = FontStyles.Bold;
            return;
        }

        Button first = null;
        for (int i = 0; i < VehicleCatalog.German.Length; i++)
        {
            float left = i % 2 == 0 ? .055f : .51f;
            float top = .755f - i / 2 * .146f;
            var card = VehicleCard(VehicleCatalog.German[i], new(left, top - .136f), new(left + .435f, top));
            first ??= card;
        }
        first.Select();
    }

    private Button VehicleCard(Vehicle entry, Vector2 low, Vector2 high)
    {
        var card = MakeButton($"{entry.Id}Button", screen, low, high, "", () => ShowPainting(entry), Border, Ink);
        var body = Panel("VehicleCard", card.transform, Vector2.zero, Vector2.one, Surface);
        body.offsetMin = Vector2.one * 8;
        body.offsetMax = Vector2.one * -8;
        Frame(body.GetComponent<Image>());
        var display = Panel("VehicleDisplay", body, new(.04f, .37f), new(.96f, .95f), Stage);
        var artwork = Resources.Load<Texture2D>($"UI_Card_{entry.Id}");
        DisplayArt(Region("PreviewArea", display, new(.04f, .04f), new(.96f, .96f)),
            $"{entry.Id}Preview", artwork != null ? artwork : entry.Preview());

        CollectionText("VehicleName", body, new(.07f, .21f), new(.93f, .37f), entry.Name, 34, Ink, true);
        int done = entry.PaintedCount();
        CollectionText("VehicleProgress", body, new(.07f, .08f), new(.93f, .21f),
            done == entry.CellCount ? "Complete" : $"{done}/{entry.CellCount} cells painted", 24, Muted);
        var navigation = card.colors;
        navigation.highlightedColor = new Color32(82, 134, 241, 255);
        navigation.selectedColor = navigation.highlightedColor;
        card.colors = navigation;
        return card;
    }

    private void DrawFlag(RectTransform area, int country)
    {
        var flag = Panel("Flag", area, Vector2.zero, Vector2.one, Border);
        var aspect = flag.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = 1.5f;
        var center = Panel("FlagInterior", flag, new(.02f, .025f), new(.98f, .975f), Color.white);
        var colors = FlagColors[country];
        if (country == 1)
        {
            Label(Region("FlagDisc", center, new(.22f, .08f), new(.78f, .92f)), "●", 160, colors[1]);
            return;
        }

        for (int i = 0; i < colors.Length; i++)
        {
            float start = i / 3f;
            float end = (i + 1) / 3f;
            if (country == 0)
                Panel("FlagStripe", center, new(0, 1 - end), new(1, 1 - start), colors[i]);
            else
                Panel("FlagStripe", center, new(start, 0), new(end, 1), colors[i]);
        }
    }

    private void CollectionText(string name, Transform parent, Vector2 low, Vector2 high, string value, int size, Color color, bool bold = false)
    {
        var text = Label(Region(name, parent, low, high), value, size, color, TextAlignmentOptions.Left);
        if (bold)
            text.fontStyle = FontStyles.Bold;
    }

    private static void DisplayArt(RectTransform parent, string name, Texture2D texture)
    {
        var art = Region(name, parent, Vector2.zero, Vector2.one);
        var image = art.gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        var aspect = art.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = (float)texture.width / texture.height;
    }
}
