using System;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Lives on the SettingsPanel prefab, used by the main menu and the pause screen.
public sealed class SettingsPanel : MonoBehaviour
{
    private const string VolumeKey = "PixelGarage.VolumeStep";
    private const int Steps = 10;

    [SerializeField] private RawImage[] volumeBars;
    [SerializeField] private Button volumeDownButton;
    [SerializeField] private Button volumeUpButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Text musicLabel;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    internal Action Closed;
    private bool closing;
    private bool hiding;
    private TextMeshProUGUI volumeText;
    private RectTransform knob;

    internal static void ApplySavedVolume() =>
        AudioListener.volume = (float)Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, Steps), 0, Steps) / Steps;

    private void Awake()
    {
        foreach (var button in new[] { volumeDownButton, volumeUpButton, backButton })
        {
            if (!button.TryGetComponent<MenuButtonHover>(out _))
                button.gameObject.AddComponent<MenuButtonHover>();
            if (!button.TryGetComponent<ButtonPunch>(out _))
                button.gameObject.AddComponent<ButtonPunch>();
        }

        volumeDownButton.onClick.AddListener(() => ChangeVolume(-1));
        volumeUpButton.onClick.AddListener(() => ChangeVolume(1));
        backButton.onClick.AddListener(Back);
        musicToggle.onValueChanged.AddListener(ChangeMusic);
        qualityDropdown.onValueChanged.AddListener(QualityOption.Choose);
        BuildSlider();
    }

    // Turns the meter into a draggable slider and writes the level in words above it.
    private void BuildSlider()
    {
        var meter = (RectTransform)volumeBars[0].transform.parent;
        if (!meter.TryGetComponent<Graphic>(out _))
            meter.gameObject.AddComponent<Image>().color = Color.clear;
        var drag = meter.gameObject.AddComponent<VolumeDrag>();
        drag.First = volumeBars[0].rectTransform;
        drag.Last = volumeBars[volumeBars.Length - 1].rectTransform;
        drag.Changed = level => SetVolume(Mathf.RoundToInt(level * Steps));

        knob = UiFactory.Panel("VolumeKnob", meter, new(.5f, .5f), new(.5f, .5f), new Color32(255, 241, 220, 255));

        // The small picture lettering was hard to read, so a text label replaces it.
        var icon = GetComponentsInChildren<Graphic>(true).First(g => g.name == "VolumeIcon");
        icon.enabled = false;
        var area = UiFactory.Region("VolumeText", icon.transform, new(.5f, .5f), new(.5f, .5f));
        area.sizeDelta = new Vector2(520, 70);
        volumeText = UiFactory.Label(area, "", 52, new Color32(255, 241, 220, 255));
    }

    internal void Open()
    {
        closing = false;
        gameObject.SetActive(true);
        ShowVolume();
        ShowOptions();
        backButton.Select();
        Canvas.ForceUpdateCanvases();
        ShowVolume();
        Animate(true);
    }

    internal void Close()
    {
        if (hiding || !gameObject.activeSelf)
            return;

        hiding = true;
        Animate(false).OnComplete(() =>
        {
            hiding = false;
            gameObject.SetActive(false);
            Closed?.Invoke();
        });
    }

    // Pops in when opening and shrinks away when closing.
    private Tween Animate(bool show)
    {
        if (!TryGetComponent(out CanvasGroup group))
            group = gameObject.AddComponent<CanvasGroup>();

        DOTween.Kill(this);
        group.interactable = show;
        if (show)
        {
            hiding = false;
            group.alpha = 0;
            transform.localScale = Vector3.one * .85f;
        }

        float time = show ? .25f : .15f;
        return DOTween.Sequence()
            .Append(group.DOFade(show ? 1 : 0, time))
            .Join(transform.DOScale(show ? 1 : .85f, time).SetEase(show ? Ease.OutBack : Ease.InQuad))
            .SetUpdate(true)
            .SetId(this)
            .SetLink(gameObject);
    }

    // Waits for the button punch before leaving.
    private void Back()
    {
        if (closing)
            return;

        closing = true;
        DOVirtual.DelayedCall(ButtonPunch.Duration, Close).SetLink(gameObject, LinkBehaviour.KillOnDisable);
    }

    private void ChangeVolume(int delta) => SetVolume(PlayerPrefs.GetInt(VolumeKey, Steps) + delta);

    private void SetVolume(int value)
    {
        int step = Mathf.Clamp(value, 0, Steps);
        PlayerPrefs.SetInt(VolumeKey, step);
        PlayerPrefs.Save();
        ShowVolume();
    }

    private void ChangeMusic(bool on)
    {
        ClickSound.Play();
        MusicPlayer.Enabled = on;
        ShowOptions();
        musicToggle.transform.DOKill(true);
        musicToggle.transform.DOPunchScale(Vector3.one * .1f, ButtonPunch.Duration).SetUpdate(true).SetLink(gameObject);
    }

    private void ShowOptions()
    {
        musicToggle.SetIsOnWithoutNotify(MusicPlayer.Enabled);
        musicLabel.text = MusicPlayer.Enabled ? "Music: On" : "Music: Off";
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(QualitySettings.names.Select(level => $"Quality: {level}").ToList());
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
    }

    private void ShowVolume()
    {
        ApplySavedVolume();
        int step = Mathf.RoundToInt(AudioListener.volume * Steps);
        for (int i = 0; i < volumeBars.Length; i++)
            volumeBars[i].color = i < step
                ? new Color32(255, 186, 91, 255)
                : new Color32(91, 67, 96, 255);

        volumeText.text = $"Volume: {step * 100 / Steps}%";
        PlaceKnob(step);
    }

    private void PlaceKnob(int step)
    {
        var first = volumeBars[0].rectTransform;
        var last = volumeBars[volumeBars.Length - 1].rectTransform;
        Vector3 from = first.TransformPoint(new Vector3(first.rect.xMin, first.rect.center.y));
        Vector3 to = last.TransformPoint(new Vector3(last.rect.xMax, last.rect.center.y));
        float height = first.rect.height;
        knob.sizeDelta = new Vector2(height * .45f, height * 1.6f);
        knob.position = Vector3.Lerp(from, to, (float)step / Steps);
        knob.SetAsLastSibling();
    }

    // The bars get their final size only after the first layout pass.
    private void OnRectTransformDimensionsChange()
    {
        if (knob != null)
            PlaceKnob(PlayerPrefs.GetInt(VolumeKey, Steps));
    }
}