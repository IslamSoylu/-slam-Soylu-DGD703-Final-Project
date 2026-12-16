using System;
using UnityEngine;
using static UiFactory;

internal static class PausePanel
{
    internal static RectTransform Show(Transform parent, Action resume, Action settings, Action mainMenu)
    {
        var box = ModalPanel.Create("PausePanel", parent, new(.12f, .24f), new(.88f, .76f), "Paused", out var root);
        Add(box, "ResumeButton", .58f, "Resume", resume).Select();
        Add(box, "PauseSettingsButton", .34f, "Settings", settings);
        Add(box, "MainMenuButton", .10f, "Main Menu", mainMenu);
        return root;
    }

    private static UnityEngine.UI.Button Add(Transform box, string name, float bottom, string caption, Action action)
    {
        var button = MakeButton(name, box, new(.10f, bottom), new(.90f, bottom + .18f), caption, action,
            ModalPanel.Gold, ModalPanel.Ink);
        button.gameObject.AddComponent<ButtonPunch>();
        return button;
    }
}