using UnityEngine;


public class AudioSettingsManager : MonoBehaviour
{
    public static AudioSettingsManager Instance;

    public float MasterVolume { get; private set; }
    public bool SoundEnabled { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        SoundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        ApplySettings();
    }

    public void SetVolume(float volume)
    {
        MasterVolume = volume;

        PlayerPrefs.SetFloat("MasterVolume", volume);
        ApplySettings();
    }

    public void SetSoundEnabled(bool enabled)
    {
        SoundEnabled = enabled;

        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);
        ApplySettings();
    }

    private void ApplySettings()
    {
        AudioListener.volume = SoundEnabled ? MasterVolume : 0f;
        PlayerPrefs.Save();
    }
}