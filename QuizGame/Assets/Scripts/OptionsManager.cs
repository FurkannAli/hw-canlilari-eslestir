using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OptionsManager : MonoBehaviour
{
    [Header("UI References")]
    public Slider volumeSlider;

    private const string VolumeKey = "GameVolume";

    void Start()
    {
        // Load saved volume
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);

        AudioListener.volume = savedVolume;

        // Set slider position
        volumeSlider.SetValueWithoutNotify(savedVolume);

        // Listen for slider changes
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    // Called whenever the slider moves
    public void ChangeVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();

        Debug.Log("Volume changed to: " + volume);
    }

    // Back button functionality
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
