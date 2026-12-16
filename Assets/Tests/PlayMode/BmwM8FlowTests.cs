using TMPro;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class BmwM8FlowTests
{
    private static readonly string[] Vehicles =
    {
        "BmwM8", "Porsche911", "Taycan", "Cayman", "AudiR8", "AudiRS6", "AudiEtronGT", "AmgGT", "AmgG63", "BmwM4"
    };
    private readonly string[] previousSaves = new string[10];

    private static string SaveKey(string id) => $"PixelGarage.{id}.Paint.v2";

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        for (int i = 0; i < Vehicles.Length; i++)
        {
            previousSaves[i] = PlayerPrefs.GetString(SaveKey(Vehicles[i]), null);
            PlayerPrefs.DeleteKey(SaveKey(Vehicles[i]));
        }
        yield return SceneManager.LoadSceneAsync("MainMenu");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        // Unload the garage before restoring the user's save so OnDestroy cannot overwrite it.
        yield return SceneManager.LoadSceneAsync("MainMenu");
        for (int i = 0; i < Vehicles.Length; i++)
        {
            if (string.IsNullOrEmpty(previousSaves[i]))
                PlayerPrefs.DeleteKey(SaveKey(Vehicles[i]));
            else
                PlayerPrefs.SetString(SaveKey(Vehicles[i]), previousSaves[i]);
        }
        PlayerPrefs.Save();
    }

    [UnityTest]
    public IEnumerator TwoFingersZoomTheBoard()
    {
        // Batch mode has no focused Game view, so let simulated input through anyway.
        var background = InputSystem.settings.backgroundBehavior;
        var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var touchscreen = InputSystem.AddDevice<Touchscreen>();
        yield return SceneManager.LoadSceneAsync("Game");
        yield return null;
        Click("GermanCars");
        Click("BmwM4Button");
        yield return null;
        var grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        float fitted = grid.rect.width;
        Vector2 middle = ScreenCenter(GameObject.Find("BoardViewport").transform);

        Finger(touchscreen, 1, UnityEngine.InputSystem.TouchPhase.Began, middle + Vector2.left * 50);
        Finger(touchscreen, 2, UnityEngine.InputSystem.TouchPhase.Began, middle + Vector2.right * 50);
        yield return null;
        yield return null;
        Finger(touchscreen, 1, UnityEngine.InputSystem.TouchPhase.Moved, middle + Vector2.left * 100);
        Finger(touchscreen, 2, UnityEngine.InputSystem.TouchPhase.Moved, middle + Vector2.right * 100);
        yield return null;
        yield return null;
        Assert.That(touchscreen.touches[1].press.isPressed, Is.True, "second finger arrives");
        Assert.That(grid.rect.width, Is.EqualTo(fitted * 2).Within(1f));

        Finger(touchscreen, 1, UnityEngine.InputSystem.TouchPhase.Ended, middle);
        Finger(touchscreen, 2, UnityEngine.InputSystem.TouchPhase.Ended, middle);
        yield return null;
        InputSystem.RemoveDevice(touchscreen);
        InputSystem.settings.backgroundBehavior = background;
        InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
    }

    private static void Finger(Touchscreen screen, int id, UnityEngine.InputSystem.TouchPhase phase, Vector2 position) =>
        InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, phase = phase, position = position });

    [UnityTest]
    public IEnumerator SplashLoadsMainMenu()
    {
        yield return SceneManager.LoadSceneAsync("Splash");
        yield return new WaitForSecondsRealtime(3f);
        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("MainMenu"));
    }

    [UnityTest]
    [Timeout(900000)]
    public IEnumerator PlaySelectPaintCompleteAndRestore()
    {
        var title = GameObject.Find("TitleImage").transform;
        var play = GameObject.Find("PlayButton").transform;
        yield return new WaitForSecondsRealtime(.5f);
        Assert.That(title.localScale.x, Is.GreaterThan(1f), "title breathes");
        Click("PlayButton");
        yield return new WaitForSecondsRealtime(.08f);
        Assert.That(play.localScale.x, Is.GreaterThan(1.04f), "button punches");
        yield return new WaitForSecondsRealtime(.4f);
        Assert.That(GameObject.Find("GarageOverlay").GetComponent<Image>().color.a, Is.LessThan(1f), "garage background shows through");
        Assert.That(GameObject.Find("CollectionArtwork"), Is.Null);
        foreach (string category in new[] { "JapaneseCars", "ItalianCars" })
        {
            Click(category);
            Assert.That(GameObject.Find("EmptyCollection"), Is.Not.Null);
            Assert.That(GameObject.Find("BmwM8Button"), Is.Null);
            Click("BackButton");
        }
        Assert.That(GameObject.Find("BmwM8Button"), Is.Null);
        Click("GermanCars");
        var preview = GameObject.Find("BmwM8Preview").GetComponent<RawImage>().texture as Texture2D;
        Assert.That(preview.width, Is.EqualTo(1860));
        Assert.That(preview.height, Is.EqualTo(845));

        Click("BmwM8Button");
        yield return null;
        var grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        Assert.That(grid.childCount, Is.EqualTo(2257));
        float fittedWidth = grid.rect.width;
        Assert.That(fittedWidth, Is.GreaterThan(0));
        // Pause, open the settings from it, come back and resume.
        Click("PauseButton");
        Assert.That(GameObject.Find("PausePanel"), Is.Not.Null);
        Click("PauseSettingsButton");
        yield return new WaitForSecondsRealtime(.4f);
        Assert.That(GameObject.Find("SettingsPanel"), Is.Not.Null);
        var music = GameObject.Find("MusicToggle").GetComponent<Toggle>();
        var speaker = GameObject.Find("MusicPlayer").GetComponent<AudioSource>();
        Assert.That(speaker.clip, Is.Not.Null);
        bool wasOn = music.isOn;
        music.isOn = !wasOn;
        Assert.That(speaker.mute, Is.EqualTo(wasOn), "music toggle mutes and unmutes");
        music.isOn = wasOn;
        Assert.That(GameObject.Find("QualityDropdown").GetComponent<TMP_Dropdown>().options.Count, Is.EqualTo(QualitySettings.names.Length));
        Click("SettingsBackButton");
        yield return new WaitForSecondsRealtime(.8f);
        Assert.That(GameObject.Find("SettingsPanel"), Is.Null);
        Click("ResumeButton");
        yield return null;
        Assert.That(GameObject.Find("PausePanel"), Is.Null);

        Click("ZoomInButton");
        Assert.That(grid.rect.width, Is.GreaterThan(fittedWidth));
        Click("FitBoardButton");
        Assert.That(grid.rect.width, Is.EqualTo(fittedWidth).Within(.01f));

        Transform first = grid.Find("Cell_45_0/Paint");
        TMP_Text firstNumber = first.GetComponentInChildren<TMP_Text>();
        Click("ColorButton_2");
        first.GetComponent<Button>().onClick.Invoke();
        Assert.That(firstNumber.enabled, Is.True);
        Click("ColorButton_1");
        first.GetComponent<Button>().onClick.Invoke();
        first.GetComponent<Button>().onClick.Invoke();
        Assert.That(firstNumber.enabled, Is.False);
        Assert.That(GameObject.Find("PaintEffects").transform.childCount, Is.GreaterThan(0), "sparks fly");
        StringAssert.Contains("1/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);

        // Clear asks for a second press, then empties the board.
        Click("ClearButton");
        StringAssert.Contains("1/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);
        Click("ClearButton");
        yield return null;
        StringAssert.Contains("0/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);
        grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        first = grid.Find("Cell_45_0/Paint");
        firstNumber = first.GetComponentInChildren<TMP_Text>();
        Click("ColorButton_1");
        first.GetComponent<Button>().onClick.Invoke();

        Click("ColorButton_5");
        var scroll = GameObject.Find("BoardScrollArea");
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            pressPosition = ScreenCenter(grid.Find("Cell_50_1")),
            position = ScreenCenter(grid.Find("Cell_50_1"))
        };
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.initializePotentialDrag);
        Assert.That(pointer.useDragThreshold, Is.False);
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = ScreenCenter(grid.Find("Cell_56_1"));
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.endDragHandler);
        for (int x = 50; x <= 55; x++)
            Assert.That(grid.Find($"Cell_{x}_1").GetComponentInChildren<TMP_Text>().enabled, Is.False);
        Assert.That(grid.Find("Cell_56_1").GetComponentInChildren<TMP_Text>().enabled, Is.True);
        StringAssert.Contains("7/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);

        Click("BackButton");
        Click("BackButton");
        yield return null;
        Click("BackButton");
        yield return new WaitForSecondsRealtime(.5f);
        Click("PlayButton");
        yield return new WaitForSecondsRealtime(.6f);
        Click("GermanCars");
        Click("BmwM8Button");
        yield return null;
        grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        Assert.That(grid.Find("Cell_45_0/Paint").GetComponentInChildren<TMP_Text>().enabled, Is.False);
        StringAssert.Contains("7/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);

        for (int number = 1; number <= 8; number++)
        {
            Click($"ColorButton_{number}");
            foreach (Transform cell in grid)
            {
                var button = cell.GetComponentInChildren<Button>();
                if (button != null && button.GetComponentInChildren<TMP_Text>().text == number.ToString())
                    button.onClick.Invoke();
            }
        }

        StringAssert.Contains("2257/2257", GameObject.Find("Progress").GetComponent<TMP_Text>().text);
        Assert.That(GameObject.Find("WinPanel"), Is.Not.Null);
        Click("BackButton");
        yield return null;
        StringAssert.Contains("1/10 completed", GameObject.Find("CountryProgress").GetComponent<TMP_Text>().text);

        // Every other German car opens, and each of its eight colors can finish it.
        for (int i = 1; i < Vehicles.Length; i++)
        {
            Click($"{Vehicles[i]}Button");
            yield return null;
            grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
            int cells = grid.childCount;
            for (int number = 1; number <= 8; number++)
            {
                Click($"ColorButton_{number}");
                int matching = 0;
                foreach (Transform cell in grid)
                {
                    var button = cell.GetComponentInChildren<Button>();
                    if (button == null || button.GetComponentInChildren<TMP_Text>(true).text != number.ToString())
                        continue;
                    button.onClick.Invoke();
                    matching++;
                }
                Assert.That(matching, Is.GreaterThan(0), $"{Vehicles[i]} color {number}");
            }
            StringAssert.Contains($"{cells}/{cells}", GameObject.Find("Progress").GetComponent<TMP_Text>().text);
            Assert.That(GameObject.Find("WinPanel"), Is.Not.Null);
            Assert.That(grid.Find("FinishedArt"), Is.Not.Null, "the finished board shows the car artwork");
            int completed = i + 1;
            if (i == Vehicles.Length - 1)
            {
                // Paint Again starts the same car from an empty board.
                Click("PaintAgainButton");
                yield return null;
                Assert.That(GameObject.Find("WinPanel"), Is.Null);
                StringAssert.Contains("0/", GameObject.Find("Progress").GetComponent<TMP_Text>().text);
                completed--;
            }
            Click("BackButton");
            yield return null;
            StringAssert.Contains($"{completed}/10 completed", GameObject.Find("CountryProgress").GetComponent<TMP_Text>().text);
        }    }

    private static Vector2 ScreenCenter(Transform cell) =>
        RectTransformUtility.WorldToScreenPoint(null, cell.position);

    private static void Click(string name)
    {
        var button = GameObject.Find(name)?.GetComponent<Button>();
        Assert.That(button, Is.Not.Null, name);
        button.onClick.Invoke();
    }
}
