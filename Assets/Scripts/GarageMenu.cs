using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GarageMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainControls;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private Button settingsButton;
    [SerializeField] private EventSystem menuEvents;
    [SerializeField] private RectTransform playButton;
    private bool busy;

    private void Awake()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            button.gameObject.AddComponent<MenuButtonHover>();
            button.gameObject.AddComponent<ButtonPunch>();
        }

        SettingsPanel.ApplySavedVolume();
        settingsPanel.Closed = ShowMainControls;
        if (!menuEvents.TryGetComponent<InputSystemUIInputModule>(out _))
            menuEvents.gameObject.AddComponent<InputSystemUIInputModule>();
    }

    private void Update()
    {
        // The idle pulse steps aside while the click punch is running.
        if (mainControls.activeSelf && !DOTween.IsTweening(playButton))
        {
            float pulse = (1f - Mathf.Cos(Time.unscaledTime * Mathf.PI * 2f / 2.6f)) * 0.5f;
            playButton.localScale = Vector3.one * (1f + 0.035f * pulse);
        }
        if (settingsPanel.gameObject.activeSelf && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            settingsPanel.Close();
    }

    public void Play() => AfterPunch(() => SceneManager.LoadScene("Game"));

    public void OpenSettings() => AfterPunch(() =>
    {
        mainControls.SetActive(false);
        settingsPanel.Open();
    });

    public void Quit() => AfterPunch(ExitGame);

    private void ShowMainControls()
    {
        mainControls.SetActive(true);
        settingsButton.Select();
    }

    // Lets the button punch be seen before the screen changes, and ignores double clicks meanwhile.
    private void AfterPunch(Action action)
    {
        if (busy)
            return;

        busy = true;
        DOVirtual.DelayedCall(ButtonPunch.Duration, () =>
        {
            busy = false;
            action();
        }).SetLink(gameObject);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}