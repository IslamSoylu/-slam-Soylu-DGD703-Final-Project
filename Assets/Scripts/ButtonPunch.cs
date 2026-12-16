using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class ButtonPunch : MonoBehaviour
{
    internal const float Duration = 0.25f;
    private Tween punch;

    private void Awake() => GetComponent<Button>().onClick.AddListener(Punch);

    private void Punch()
    {
        ClickSound.Play();

        // A click can deactivate its own panel before this listener runs.
        if (!isActiveAndEnabled)
            return;

        ResetScale();
        punch = transform.DOPunchScale(Vector3.one * 0.12f, Duration, 8, 0.6f)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void ResetScale()
    {
        punch?.Kill();
        punch = null;
        transform.localScale = Vector3.one;
    }

    private void OnDisable() => ResetScale();
}