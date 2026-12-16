using UnityEngine;

// A short generated tick for button presses. It survives scene loads so the click is not cut off.
internal static class ClickSound
{
    private static AudioSource source;
    private static float lastPlayed;

    internal static void Play()
    {
        if (source == null)
        {
            var host = new GameObject("ClickSound");
            Object.DontDestroyOnLoad(host);
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = Create();
            lastPlayed = -1;
        }

        // A button can report one press twice (factory listener and punch).
        if (Time.unscaledTime - lastPlayed < .05f)
            return;

        lastPlayed = Time.unscaledTime;
        source.Play();
    }

    private static AudioClip Create()
    {
        const int rate = 22050;
        var samples = new float[rate / 18];
        for (int i = 0; i < samples.Length; i++)
        {
            float fade = 1f - (float)i / samples.Length;
            // Falling square-ish tone, like a chunky pixel button.
            float frequency = 520f - 260f * i / samples.Length;
            samples[i] = Mathf.Sign(Mathf.Sin(2 * Mathf.PI * frequency * i / rate)) * fade * fade * .28f;
        }
        var clip = AudioClip.Create("ButtonClick", samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
