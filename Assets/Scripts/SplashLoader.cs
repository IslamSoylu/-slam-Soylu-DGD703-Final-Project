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
        AnimateLogo();
        DOTween.Sequence()
            .Append(loadingFill.DOFillAmount(1, 1.6f).SetEase(Ease.InOutSine))
            .Append(loadingBar.DOPunchScale(Vector3.one * .12f, .35f, 8, .6f))
            .AppendInterval(.15f)
            .Append(loadingBar.GetComponentInParent<Canvas>().gameObject.AddComponent<CanvasGroup>().DOFade(0, .4f))
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => SceneManager.LoadScene("MainMenu"));
    }

    // The logo drops in and fades up; its breathing loop only touches the scale.
    private void AnimateLogo()
    {
        var logo = (RectTransform)loadingBar.parent.Find("TitleImage");
        var group = logo.gameObject.AddComponent<CanvasGroup>();
        logo.DOAnchorPosY(logo.anchoredPosition.y + 260, .7f).From().SetEase(Ease.OutBack).SetUpdate(true).SetLink(logo.gameObject);
        group.DOFade(1, .5f).From(0).SetUpdate(true).SetLink(logo.gameObject);
    }
}