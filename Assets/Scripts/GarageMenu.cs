using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class GarageMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainControls;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private EventSystem menuEvents;
    [SerializeField] private RectTransform playButton;
    [SerializeField] private RawImage[] volumeBars;
    private const string VolumeKey = "PixelGarage.VolumeStep";
    private int volumeStep;
    private GaragePainting garage;
    private bool busy;

    private void Awake()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            button.gameObject.AddComponent<MenuButtonHover>();
            button.gameObject.AddComponent<ButtonPunch>();
        }
        SetVolume(PlayerPrefs.GetInt(VolumeKey, volumeBars.Length));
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
        if (settingsPanel.activeSelf && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseSettings();
    }

    public void Play() => AfterPunch(ShowGarage);

    private void ShowGarage()
    {
        if (garage != null)
            return;

        garage = gameObject.AddComponent<GaragePainting>();
        mainControls.SetActive(false);
        garage.Open(GetComponentInParent<Canvas>().transform, () =>
        {
            garage = null;
            mainControls.SetActive(true);
            playButton.GetComponent<Button>().Select();
        });
    }

    public void IncreaseVolume() => AdjustVolume(1);
    public void DecreaseVolume() => AdjustVolume(-1);

    private void AdjustVolume(int delta)
    {
        SetVolume(volumeStep + delta);
        PlayerPrefs.SetInt(VolumeKey, volumeStep);
        PlayerPrefs.Save();
    }

    private void SetVolume(int step)
    {
        volumeStep = Mathf.Clamp(step, 0, volumeBars.Length);
        AudioListener.volume = (float)volumeStep / volumeBars.Length;
        for (int i = 0; i < volumeBars.Length; i++)
            volumeBars[i].color = i < volumeStep
                ? new Color32(255, 186, 91, 255)
                : new Color32(91, 67, 96, 255);
    }

    public void OpenSettings() => AfterPunch(ShowSettings);

    private void ShowSettings()
    {
        mainControls.SetActive(false);
        settingsPanel.SetActive(true);
        backButton.Select();
    }

    public void CloseSettings() => AfterPunch(HideSettings);

    private void HideSettings()
    {
        settingsPanel.SetActive(false);
        mainControls.SetActive(true);
        settingsButton.Select();
    }

    public void Quit() => AfterPunch(ExitGame);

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
