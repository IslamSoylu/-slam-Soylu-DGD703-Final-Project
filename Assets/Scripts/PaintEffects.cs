using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Light feedback for every painted cell: the cell pops, a few sparks fly and a soft blip plays.
public sealed class PaintEffects : MonoBehaviour
{
    private const int MaxSparks = 36;
    private const float ComboWindow = .35f;
    private static AudioClip blip;

    private AudioSource audioSource;
    private float lastSparks;
    private float lastBlip;
    private float lastCell;
    private int combo;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        if (blip == null)
            blip = CreateBlip();
    }

    internal void Play(RectTransform cell, Color color)
    {
        float now = Time.unscaledTime;
        combo = now - lastCell < ComboWindow ? Mathf.Min(combo + 1, 16) : 0;
        lastCell = now;

        cell.DOKill();
        cell.localScale = Vector3.one * .55f;
        cell.DOScale(1, .18f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(cell.gameObject);

        // Fast strokes paint many cells per frame, so sparks and sound are rate limited.
        if (now - lastSparks > .04f && transform.childCount < MaxSparks)
        {
            lastSparks = now;
            for (int i = 0; i < 3; i++)
                Spark(cell, i == 0 ? Color.white : color);
        }
        if (now - lastBlip > .05f)
        {
            lastBlip = now;
            audioSource.pitch = 1f + combo * .04f;
            audioSource.PlayOneShot(blip, .35f);
        }
    }

    private void Spark(RectTransform cell, Color color)
    {
        var spark = UiFactory.Panel("Spark", transform, new(.5f, .5f), new(.5f, .5f), color);
        float size = Mathf.Max(8, cell.rect.width * .35f);
        spark.sizeDelta = Vector2.one * size;
        spark.position = cell.position;

        var direction = Random.insideUnitCircle.normalized * (size * Random.Range(2.5f, 4.5f));
        spark.DOAnchorPos(spark.anchoredPosition + direction, .35f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(spark.gameObject);
        spark.DOScale(.2f, .35f).SetUpdate(true).SetLink(spark.gameObject);
        spark.GetComponent<Image>().DOFade(0, .35f).SetEase(Ease.InQuad).SetUpdate(true).SetLink(spark.gameObject)
            .OnComplete(() => Destroy(spark.gameObject));
    }

    private static AudioClip CreateBlip()
    {
        const int rate = 22050;
        var samples = new float[rate / 16];
        for (int i = 0; i < samples.Length; i++)
        {
            float fade = 1f - (float)i / samples.Length;
            samples[i] = Mathf.Sin(2 * Mathf.PI * 660 * i / rate) * fade * fade * .5f;
        }
        var clip = AudioClip.Create("PaintBlip", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}