using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text finalScoreText;
    public TMP_Text bestScoreText;

    [Header("Buttons")]
    public Button playAgainButton;
    public Button mainMenuButton;

    private void Start()
    {
        // Display scores
        finalScoreText.text = "Your Score: " + GameSession.FinalScore;
        bestScoreText.text = "Best Score: " + GameSession.BestScore;

        // Button listeners
        playAgainButton.onClick.AddListener(PlayAgain);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private void PlayAgain()
    {
        SceneManager.LoadScene("TutorialScene");
    }

    private void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
