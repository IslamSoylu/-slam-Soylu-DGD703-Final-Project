using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class GaragePainting
{
    private static readonly string[] CountryNames = { "German Cars", "Japanese Cars", "Italian Cars" };
    private static readonly Color32[][] FlagColors =
    {
        new Color32[] { new(30, 33, 42, 255), new(205, 46, 51, 255), new(246, 190, 52, 255) },
        new Color32[] { new(255, 255, 255, 255), new(194, 33, 65, 255) },
        new Color32[] { new(34, 145, 97, 255), new(255, 255, 255, 255), new(203, 55, 66, 255) }
    };
    private static readonly Color Muted = new Color32(80, 96, 119, 255);
    private static readonly Color Border = new Color32(214, 225, 239, 255);
    private static readonly Color Stage = new Color32(230, 239, 248, 255);
    private Action navigateBack;

    private int CompletedCount => progress == total ? 1 : 0;

    private void ShowCollection()
    {
        NewScreen("Vehicle Selection", "Vehicle Collection", "Main menu", Close);
        CollectionText("Category heading", screen, new(.055f, .77f), new(.945f, .85f), "Choose a country", 43, Ink, true);
        Button first = null;
        for (int i = 0; i < CountryNames.Length; i++)
        {
            int country = i;
            float top = .735f - i * .205f;
            Button category = MakeButton(CountryNames[i], screen, new(.055f, top - .17f), new(.945f, top),
                "", () => ShowCountry(country), Border, Ink);
            var panel = Panel("Category card", category.transform, Vector2.zero, Vector2.one, Surface);
            panel.offsetMin = Vector2.one * 2;
            panel.offsetMax = Vector2.one * -2;
            Panel("Category accent", panel, Vector2.zero, new(.009f, 1), Blue);
            var flagArea = Region("Flag area", panel, new(.05f, .20f), new(.23f, .80f));
            DrawFlag(flagArea, country);
            CollectionText("Category name", panel, new(.28f, .44f), new(.84f, .86f), CountryNames[i], 44, Ink, true);
            CollectionText("Collection progress", panel, new(.28f, .11f), new(.84f, .45f),
                $"{(i == 0 ? CompletedCount : 0)}/10 completed", 27, Muted);
            CollectionText("Open category", panel, new(.88f, .22f), new(.96f, .77f), "›", 45, Blue, true);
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
        NewScreen("Country Vehicles", CountryNames[country], "Collections", ShowCollection);
        CollectionText("Country progress", screen, new(.055f, .77f), new(.945f, .85f),
            $"{(country == 0 ? CompletedCount : 0)}/10 completed", 37, Muted);

        if (country != 0)
        {
            var empty = Panel("Empty collection", screen, new(.055f, .19f), new(.945f, .73f), Surface);
            DrawFlag(Region("Flag area", empty, new(.40f, .58f), new(.60f, .84f)), country);
            Label(Region("Empty title", empty, new(.10f, .30f), new(.90f, .55f)),
                "No vehicles available yet", 51, Ink).fontStyle = FontStyle.Bold;
            return;
        }

        var card = MakeButton("BMW M8", screen, new(.055f, .12f), new(.945f, .75f), "", ShowPainting, Border, Ink);
        var cardBody = Panel("Vehicle card", card.transform, Vector2.zero, Vector2.one, Color.white);
        cardBody.offsetMin = Vector2.one * 2;
        cardBody.offsetMax = Vector2.one * -2;
        var imageArea = Panel("Vehicle display", cardBody, new(.014f, .32f), new(.986f, .978f), Stage);
        var imageInset = Region("Preview area", imageArea, new(.04f, .015f), new(.96f, .985f));
        var artwork = Resources.Load<Texture2D>("BmwM8Card");
        DisplayArt(imageInset, "BMW M8 preview", artwork != null ? artwork : preview);

        CollectionText("Vehicle name", cardBody, new(.05f, .14f), new(.62f, .30f), "BMW M8", 67, Ink, true);
        CollectionText("Vehicle progress", cardBody, new(.05f, .05f), new(.58f, .14f),
            progress == total ? "Complete" : $"{progress}/{total} cells painted", 31, Muted);
        var action = Panel("Paint action", cardBody, new(.60f, .075f), new(.95f, .235f), Blue);
        Label(Region("Paint action label", action, new(.06f, .07f), new(.94f, .93f)),
            progress == total ? "Open painting" : progress > 0 ? "Continue painting" : "Start painting", 35, Color.white).fontStyle = FontStyle.Bold;
        var navigation = card.colors;
        navigation.highlightedColor = new Color32(82, 134, 241, 255);
        navigation.selectedColor = navigation.highlightedColor;
        card.colors = navigation;
        card.Select();
    }

    private void DrawFlag(RectTransform area, int country)
    {
        var flag = Panel("Flag", area, Vector2.zero, Vector2.one, Border);
        var aspect = flag.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = 1.5f;
        var center = Panel("Flag interior", flag, new(.02f, .025f), new(.98f, .975f), Color.white);
        var colors = FlagColors[country];
        if (country == 1)
        {
            Label(Region("Flag disc", center, new(.22f, .08f), new(.78f, .92f)), "●", 160, colors[1]);
            return;
        }

        for (int i = 0; i < colors.Length; i++)
        {
            float start = i / 3f;
            float end = (i + 1) / 3f;
            if (country == 0)
                Panel("Flag stripe", center, new(0, 1 - end), new(1, 1 - start), colors[i]);
            else
                Panel("Flag stripe", center, new(start, 0), new(end, 1), colors[i]);
        }
    }

    private static RectTransform Panel(string name, Transform parent, Vector2 low, Vector2 high, Color color)
    {
        var panel = Region(name, parent, low, high);
        var image = panel.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return panel;
    }

    private void CollectionText(string name, Transform parent, Vector2 low, Vector2 high, string value, int size, Color color, bool bold = false)
    {
        var text = Label(Region(name, parent, low, high), value, size, color, TextAnchor.MiddleLeft);
        if (bold)
            text.fontStyle = FontStyle.Bold;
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
