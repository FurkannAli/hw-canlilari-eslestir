using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameBoard : MonoBehaviour
{
    [SerializeField] private DraggableEntity entity;
    [SerializeField] private Image entityImage;
    [SerializeField] private TextMeshProUGUI entityNameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    private const int RoundSize = 10;
    private const int FirstTryPoints = 10;
    private const int RetryPoints = 5;

    private Queue<EntityData> queue;
    private int score;
    private int wrongThisEntity;

    private void Start()
    {
        List<EntityData> pool = EntityLoader.Load();

        if (pool.Count == 0)
        {
            Debug.LogError("Varlık listesi boş, oyun başlatılamadı.");
            return;
        }

        // Havuzu karıştır
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        // Havuzda 10'dan az varsa hepsini, varsa ilk 10'u al
        int count = Mathf.Min(RoundSize, pool.Count);
        queue = new Queue<EntityData>(pool.GetRange(0, count));

        UpdateScoreText();
        NextEntity();
    }

    private void NextEntity()
    {
        if (queue.Count == 0)
        {
            EndGame();
            return;
        }

        EntityData current = queue.Dequeue();
        wrongThisEntity = 0;

        entityImage.sprite = EntityLoader.LoadSprite(current.spriteKey);
        entityNameText.text = current.name;
        entity.Setup(current, this);
    }

    // DraggableEntity yanlış bırakınca çağırır
    public void OnWrong()
    {
        wrongThisEntity++;
    }

    // DraggableEntity doğru bırakınca çağırır
    public void OnCorrect()
    {
        score += wrongThisEntity == 0 ? FirstTryPoints : RetryPoints;
        UpdateScoreText();
        NextEntity();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Puan: " + score + " / " + (RoundSize * FirstTryPoints);
        }
    }

    private void EndGame()
    {
        GameSession.SetFinalScore(score);
        SceneManager.LoadScene("GameOverScene");
    }
}