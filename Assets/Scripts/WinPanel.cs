using System;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

internal static class WinPanel
{
    internal static RectTransform Show(Transform parent, Vehicle vehicle, Action paintAgain, Action mainMenu)
    {
        var box = ModalPanel.Create("WinPanel", parent, new(.07f, .18f), new(.93f, .82f), "Congratulations!", out var root);

        var display = Panel("WinDisplay", box, new(.06f, .46f), new(.94f, .80f), ModalPanel.Cream);
        var art = Region("WinArtwork", display, new(.04f, .04f), new(.96f, .96f));
        var image = art.gameObject.AddComponent<RawImage>();
        // The reward is the car's full artwork, not the coarse grid that was just painted.
        var artwork = Resources.Load<Texture2D>($"UI_Card_{vehicle.Id}");
        image.texture = artwork != null ? artwork : vehicle.Preview();
        image.raycastTarget = false;
        var aspect = art.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspect.aspectRatio = (float)image.texture.width / image.texture.height;

        Label(Region("WinScore", box, new(.08f, .35f), new(.92f, .44f)),
            $"You painted the {vehicle.Name}!", 44, ModalPanel.Cream);

        var again = MakeButton("PaintAgainButton", box, new(.10f, .19f), new(.90f, .32f), "Try Again", paintAgain,
            ModalPanel.Gold, ModalPanel.Ink);
        again.gameObject.AddComponent<ButtonPunch>();
        var menu = MakeButton("MainMenuButton", box, new(.10f, .04f), new(.90f, .17f), "Main Menu", mainMenu,
            ModalPanel.Gold, ModalPanel.Ink);
        menu.gameObject.AddComponent<ButtonPunch>();
        menu.Select();
        Celebration.Confetti(root);
        return root;
    }
}