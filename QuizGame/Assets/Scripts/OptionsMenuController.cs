using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class OptionsMenuController : MonoBehaviour
{
    [Header("UI References")]
    public Slider volumeSlider;
    public Toggle musicToggle;
    public Button backButton;

    private void Start()
    {
        AudioSettingsManager settings = AudioSettingsManager.Instance;

        // Load saved settings into UI
        volumeSlider.SetValueWithoutNotify(settings.MasterVolume);
        musicToggle.SetIsOnWithoutNotify(settings.SoundEnabled);

        // Connect UI events
        volumeSlider.onValueChanged.AddListener(settings.SetVolume);
        musicToggle.onValueChanged.AddListener(settings.SetSoundEnabled);

        backButton.onClick.AddListener(GoBack);
    }

    private void GoBack()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}