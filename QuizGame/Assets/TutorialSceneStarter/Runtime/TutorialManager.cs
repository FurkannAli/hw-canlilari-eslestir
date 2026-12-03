
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("Text References")]
    public TMP_Text speechText;
    public TMP_Text instructionText;

    [Header("Demonstration References")]
    public RectTransform dogImage;
    public RectTransform animalCategoryBox;
    public GameObject successCheckmark;
    public GameObject startGameButton;

    [Header("Optional Audio")]
    public AudioSource audioSource;
    public AudioClip successClip;

    [Header("Animation Settings")]
    public float dogMoveDuration = 2.5f;

    private Vector3 dogStartPosition;
    private Vector3 dogEndPosition;
    private bool tutorialFinished = false;

    private void Start()
    {
        if (dogImage != null)
            dogStartPosition = dogImage.localPosition;

        if (animalCategoryBox != null)
            dogEndPosition = animalCategoryBox.localPosition;

        if (successCheckmark != null)
            successCheckmark.SetActive(false);

        if (startGameButton != null)
            startGameButton.SetActive(false);

        StartCoroutine(PlayTutorial());
    }

    private IEnumerator PlayTutorial()
    {
        // 0–3 seconds
        SetText(
            "Merhaba! Haydi eşleştirelim!",
            "Önce nasıl oynandığını izleyelim."
        );

        yield return new WaitForSeconds(3f);

        // 3–6 seconds
        SetText(
            "Bu bir köpek!",
            "Önce resme dikkatlice bak."
        );

        yield return new WaitForSeconds(3f);

        // 6–11 seconds
        SetText(
            "Köpek bir hayvandır.",
            "Fareyle resmi tut ve doğru kutuya sürükle!"
        );

        yield return MoveDogToCategory();

        // Keep the demonstration section at 5 seconds total.
        yield return new WaitForSeconds(
            Mathf.Max(0f, 5f - dogMoveDuration)
        );

        // 11–13 seconds
        SetText(
            "Harika! Doğru eşleştirme!",
            "Köpeği HAYVAN kutusuna yerleştirdin."
        );

        if (successCheckmark != null)
            successCheckmark.SetActive(true);

        if (audioSource != null && successClip != null)
            audioSource.PlayOneShot(successClip);

        yield return new WaitForSeconds(2f);

        // 13–15 seconds
        SetText(
            "Şimdi sıra sende!",
            "Hazırsan oyuna başlayabilirsin."
        );

        yield return new WaitForSeconds(2f);

        tutorialFinished = true;

        if (startGameButton != null)
            startGameButton.SetActive(true);
    }

    private IEnumerator MoveDogToCategory()
    {
        if (dogImage == null || animalCategoryBox == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < dogMoveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / dogMoveDuration);

            // Smooth movement
            t = t * t * (3f - 2f * t);

            dogImage.localPosition = Vector3.Lerp(
                dogStartPosition,
                dogEndPosition,
                t
            );

            yield return null;
        }

        dogImage.localPosition = dogEndPosition;
    }

    private void SetText(string speech, string instruction)
    {
        if (speechText != null)
            speechText.text = speech;

        if (instructionText != null)
            instructionText.text = instruction;
    }

    public void StartGame()
    {
        if (!tutorialFinished)
            return;

        SceneManager.LoadScene("GameScene");
    }

    public void ReplayTutorial()
    {
        StopAllCoroutines();

        tutorialFinished = false;

        if (dogImage != null)
            dogImage.localPosition = dogStartPosition;

        if (successCheckmark != null)
            successCheckmark.SetActive(false);

        if (startGameButton != null)
            startGameButton.SetActive(false);

        StartCoroutine(PlayTutorial());
    }
}
