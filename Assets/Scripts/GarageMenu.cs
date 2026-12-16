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

    private void Awake()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
            button.gameObject.AddComponent<MenuButtonHover>();
        SetVolume(PlayerPrefs.GetInt(VolumeKey, volumeBars.Length));
        if (!menuEvents.TryGetComponent<InputSystemUIInputModule>(out _))
            menuEvents.gameObject.AddComponent<InputSystemUIInputModule>();
    }

    private void Update()
    {
        if (mainControls.activeSelf)
        {
            float pulse = (1f - Mathf.Cos(Time.unscaledTime * Mathf.PI * 2f / 2.6f)) * 0.5f;
            playButton.localScale = Vector3.one * (1f + 0.035f * pulse);
        }
        if (settingsPanel.activeSelf && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseSettings();
    }

    public void Play()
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

    public void OpenSettings()
    {
        mainControls.SetActive(false);
        settingsPanel.SetActive(true);
        backButton.Select();
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainControls.SetActive(true);
        settingsButton.Select();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
