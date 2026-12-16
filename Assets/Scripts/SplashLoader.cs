using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SplashLoader : MonoBehaviour
{
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingFill;

    private void Start()
    {
        SettingsPanel.ApplySavedVolume();
        loadingFill.fillAmount = 0;
        DOTween.Sequence()
            .Append(loadingFill.DOFillAmount(1, 1.6f).SetEase(Ease.InOutSine))
            .Append(loadingBar.DOPunchScale(Vector3.one * .12f, .35f, 8, .6f))
            .AppendInterval(.15f)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => SceneManager.LoadScene("MainMenu"));
    }
}