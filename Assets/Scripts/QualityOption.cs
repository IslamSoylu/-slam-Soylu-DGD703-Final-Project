using UnityEngine;

// Remembers the quality level picked in the settings.
internal static class QualityOption
{
    private const string Key = "PixelGarage.Quality";

    internal static void Choose(int level)
    {
        ClickSound.Play();
        PlayerPrefs.SetInt(Key, level);
        PlayerPrefs.Save();
        QualitySettings.SetQualityLevel(level, true);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySaved()
    {
        if (PlayerPrefs.HasKey(Key))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt(Key), true);
    }
}