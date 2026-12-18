using DG.Tweening;
using UnityEngine;

// Rewards: falling confetti with a fanfare for a finished car, and praise words for long paint combos.
internal static class Celebration
{
    private static AudioClip fanfare;

    private static readonly Color32[] Colors =
    {
        new(255, 200, 69, 255), new(255, 138, 61, 255), new(96, 214, 160, 255),
        new(92, 179, 255, 255), new(255, 110, 150, 255), new(255, 241, 220, 255)
    };

    internal static void Confetti(RectTransform root)
    {
        for (int i = 0; i < 70; i++)
        {
            var start = new Vector2(Random.value, Random.Range(1.02f, 1.35f));
            var piece = UiFactory.Panel("Confetti", root, start, start, Colors[i % Colors.Length]);
            piece.sizeDelta = new Vector2(Random.Range(14f, 24f), Random.Range(22f, 38f));

            var end = new Vector2(start.x + Random.Range(-.15f, .15f), -.08f);
            float time = Random.Range(1.6f, 3f);
            float delay = Random.value * .6f;
            piece.DOAnchorMin(end, time).SetDelay(delay).SetEase(Ease.InSine).SetUpdate(true).SetLink(piece.gameObject);
            piece.DOAnchorMax(end, time).SetDelay(delay).SetEase(Ease.InSine).SetUpdate(true).SetLink(piece.gameObject)
                .OnComplete(() => Object.Destroy(piece.gameObject));
            piece.DORotate(new Vector3(0, 0, Random.Range(-720f, 720f)), time, RotateMode.FastBeyond360)
                .SetDelay(delay).SetUpdate(true).SetLink(piece.gameObject);
        }

        var source = root.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        if (fanfare == null)
            fanfare = CreateFanfare();
        source.PlayOneShot(fanfare, .8f);
    }

    internal static void Praise(Transform parent, string word)
    {
        var old = parent.Find("ComboText");
        if (old != null)
            Object.Destroy(old.gameObject);

        var rect = UiFactory.Region("ComboText", parent, new(.1f, .60f), new(.9f, .72f));
        var label = UiFactory.Label(rect, word, 120, Colors[0]);
        label.fontStyle = TMPro.FontStyles.Bold;
        label.outlineWidth = .25f;
        label.outlineColor = new Color32(42, 30, 63, 255);

        rect.localScale = Vector3.one * .3f;
        DOTween.Sequence()
            .Append(rect.DOScale(1, .25f).SetEase(Ease.OutBack))
            .AppendInterval(.35f)
            .Append(label.DOFade(0, .3f))
            .SetUpdate(true)
            .SetLink(rect.gameObject)
            .OnComplete(() => Object.Destroy(rect.gameObject));
    }

    // Four rising notes.
    private static AudioClip CreateFanfare()
    {
        const int rate = 22050;
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
        int length = rate / 8;
        var samples = new float[length * notes.Length + rate / 3];
        for (int i = 0; i < samples.Length; i++)
        {
            int note = Mathf.Min(i / length, notes.Length - 1);
            int since = i - note * length;
            float duration = note == notes.Length - 1 ? length + rate / 3 : length;
            float fade = 1f - since / duration;
            samples[i] = Mathf.Sign(Mathf.Sin(2 * Mathf.PI * notes[note] * i / rate)) * fade * .22f;
        }
        var clip = AudioClip.Create("Fanfare", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
