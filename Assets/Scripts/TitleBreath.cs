using DG.Tweening;
using UnityEngine;

public sealed class TitleBreath : MonoBehaviour
{
    private Tween breath;

    private void OnEnable()
    {
        transform.localScale = Vector3.one;
        breath = transform.DOScale(1.05f, 1.8f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        breath?.Kill();
        transform.localScale = Vector3.one;
    }
}