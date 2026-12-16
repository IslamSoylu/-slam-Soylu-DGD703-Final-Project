using UnityEngine;
using UnityEngine.SceneManagement;

// Starts the painting screens in the Game scene.
public sealed class GameController : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private SettingsPanel settingsPanel;

    private void Start()
    {
        SettingsPanel.ApplySavedVolume();
        gameObject.AddComponent<GaragePainting>().Open(canvas.transform, settingsPanel,
            () => SceneManager.LoadScene("MainMenu"));
    }
}