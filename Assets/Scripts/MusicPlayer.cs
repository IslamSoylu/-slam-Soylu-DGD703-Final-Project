using UnityEngine;

// Keeps one looping music source alive across every scene.
public sealed class MusicPlayer : MonoBehaviour
{
    private const string Key = "PixelGarage.Music";
    private static AudioSource source;

    internal static bool Enabled
    {
        get => PlayerPrefs.GetInt(Key, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
            if (source != null)
                source.mute = !value;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var host = new GameObject("MusicPlayer");
        DontDestroyOnLoad(host);
        host.AddComponent<MusicPlayer>();
        source = host.AddComponent<AudioSource>();
        source.clip = Resources.Load<AudioClip>("Music_GarageLoop");
        source.loop = true;
        source.volume = .9f;
        source.mute = !Enabled;
        source.Play();
    }
}