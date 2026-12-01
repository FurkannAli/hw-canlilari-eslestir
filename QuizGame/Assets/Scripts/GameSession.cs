using UnityEngine;

public static class GameSession
{
    public static int FinalScore { get; private set; }

    private const string BestScoreKey = "BestScore";

    public static int BestScore
    {
        get { return PlayerPrefs.GetInt(BestScoreKey, 0); }
    }

    public static void SetFinalScore(int score)
    {
        FinalScore = score;

        if (score > BestScore)
        {
            PlayerPrefs.SetInt(BestScoreKey, score);
            PlayerPrefs.Save();
        }
    }
}
