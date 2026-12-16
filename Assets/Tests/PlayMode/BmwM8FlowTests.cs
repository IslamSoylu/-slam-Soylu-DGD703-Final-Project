using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class BmwM8FlowTests
{
    private const string SaveKey = "PixelGarage.BmwM8.Paint.v1";
    private string previousSave;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        previousSave = PlayerPrefs.GetString(SaveKey, null);
        PlayerPrefs.DeleteKey(SaveKey);
        yield return SceneManager.LoadSceneAsync("MainMenu");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        // Unload the garage before restoring the user's save so OnDestroy cannot overwrite it.
        yield return SceneManager.LoadSceneAsync("MainMenu");
        if (previousSave == null)
            PlayerPrefs.DeleteKey(SaveKey);
        else
            PlayerPrefs.SetString(SaveKey, previousSave);
        PlayerPrefs.Save();
    }

    [UnityTest]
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
        Assert.That(GameObject.Find("GarageOverlay").GetComponent<Image>().color, Is.EqualTo(Color.white));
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
        Assert.That(preview.width, Is.EqualTo(1774));
        Assert.That(preview.height, Is.EqualTo(887));

        Click("BmwM8Button");
        yield return null;
        var grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        Assert.That(grid.childCount, Is.EqualTo(747));
        float fittedWidth = grid.rect.width;
        Assert.That(fittedWidth, Is.GreaterThan(0));
        Click("ZoomInButton");
        Assert.That(grid.rect.width, Is.GreaterThan(fittedWidth));
        Click("FitBoardButton");
        Assert.That(grid.rect.width, Is.EqualTo(fittedWidth).Within(.01f));

        Transform first = grid.Find("Cell_26_0/Paint");
        Text firstNumber = first.GetComponentInChildren<Text>();
        Click("ColorButton_2");
        first.GetComponent<Button>().onClick.Invoke();
        Assert.That(firstNumber.enabled, Is.True);
        Click("ColorButton_1");
        first.GetComponent<Button>().onClick.Invoke();
        first.GetComponent<Button>().onClick.Invoke();
        Assert.That(firstNumber.enabled, Is.False);
        StringAssert.Contains("1/747", GameObject.Find("Progress").GetComponent<Text>().text);

        Click("ColorButton_5");
        var scroll = GameObject.Find("BoardScrollArea");
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            pressPosition = ScreenCenter(grid.Find("Cell_27_0")),
            position = ScreenCenter(grid.Find("Cell_27_0"))
        };
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.initializePotentialDrag);
        Assert.That(pointer.useDragThreshold, Is.False);
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = ScreenCenter(grid.Find("Cell_33_0"));
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(scroll, pointer, ExecuteEvents.endDragHandler);
        for (int x = 27; x <= 32; x++)
            Assert.That(grid.Find($"Cell_{x}_0").GetComponentInChildren<Text>().enabled, Is.False);
        Assert.That(grid.Find("Cell_33_0").GetComponentInChildren<Text>().enabled, Is.True);
        StringAssert.Contains("7/747", GameObject.Find("Progress").GetComponent<Text>().text);

        Click("BackButton");
        Click("BackButton");
        yield return null;
        Click("BackButton");
        yield return null;
        Click("PlayButton");
        yield return new WaitForSecondsRealtime(.5f);
        Click("GermanCars");
        Click("BmwM8Button");
        yield return null;
        grid = GameObject.Find("PixelGrid").GetComponent<RectTransform>();
        Assert.That(grid.Find("Cell_26_0/Paint").GetComponentInChildren<Text>().enabled, Is.False);
        StringAssert.Contains("7/747", GameObject.Find("Progress").GetComponent<Text>().text);

        for (int number = 1; number <= 8; number++)
        {
            Click($"ColorButton_{number}");
            foreach (Transform cell in grid)
            {
                var button = cell.GetComponentInChildren<Button>();
                if (button.GetComponentInChildren<Text>().text == number.ToString())
                    button.onClick.Invoke();
            }
        }

        StringAssert.Contains("747/747", GameObject.Find("Progress").GetComponent<Text>().text);
        Click("BackButton");
        yield return null;
        StringAssert.Contains("1/10 completed", GameObject.Find("CountryProgress").GetComponent<Text>().text);
    }

    private static Vector2 ScreenCenter(Transform cell) =>
        RectTransformUtility.WorldToScreenPoint(null, cell.position);

    private static void Click(string name)
    {
        var button = GameObject.Find(name)?.GetComponent<Button>();
        Assert.That(button, Is.Not.Null, name);
        button.onClick.Invoke();
    }
}
