using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GarageMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainControls;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private EventSystem menuEvents;

    private void Awake()
    {
        if (!menuEvents.TryGetComponent<InputSystemUIInputModule>(out _))
            menuEvents.gameObject.AddComponent<InputSystemUIInputModule>();
    }

    private void Update()
    {
        if (settingsPanel.activeSelf && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseSettings();
    }

    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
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
