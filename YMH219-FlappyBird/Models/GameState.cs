using System.IO;

namespace YMH219_FlappyBird.Models;

public enum GameStatus
{
    Ready,
    Playing,
    Paused,
    GameOver
}

public enum Difficulty
{
    Kolay,
    Orta,
    Zor
}

/// <summary>
/// Oyunun skor, seviye, hız, zorluk ve en yüksek skor durumunu kapsülleyen sınıf.
/// </summary>
public class GameState
{
    private readonly string _highScorePath;

    public GameStatus Status { get; set; } = GameStatus.Ready;
    public Difficulty Difficulty { get; set; } = Difficulty.Orta;
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Level => 1 + (Score / 5);
    public float BaseSpeed { get; private set; } = 3.8f;
    public int PipeGapHeight { get; private set; } = 155;

    public float CurrentSpeed => BaseSpeed + ((Level - 1) * 0.45f);

    public GameState(string? highScorePath = null)
    {
        _highScorePath = highScorePath ?? Path.Combine(AppContext.BaseDirectory, "highscore.txt");
        LoadHighScore();
        ApplyDifficulty(Difficulty);
    }

    public void ApplyDifficulty(Difficulty difficulty)
    {
        Difficulty = difficulty;
        switch (difficulty)
        {
            case Difficulty.Kolay:
                BaseSpeed = 3.0f;
                PipeGapHeight = 180;
                break;
            case Difficulty.Orta:
                BaseSpeed = 3.8f;
                PipeGapHeight = 155;
                break;
            case Difficulty.Zor:
                BaseSpeed = 4.7f;
                PipeGapHeight = 132;
                break;
        }
    }

    public void ResetRun()
    {
        Score = 0;
        ApplyDifficulty(Difficulty);
    }

    public bool IncrementScore()
    {
        Score++;
        if (Score > HighScore)
        {
            HighScore = Score;
            SaveHighScore();
            return true;
        }
        return false;
    }

    public void LoadHighScore()
    {
        try
        {
            if (File.Exists(_highScorePath))
            {
                string raw = File.ReadAllText(_highScorePath).Trim();
                if (int.TryParse(raw, out int parsed) && parsed >= 0)
                {
                    HighScore = parsed;
                }
            }
        }
        catch
        {
            HighScore = 0;
        }
    }

    public void SaveHighScore()
    {
        try
        {
            File.WriteAllText(_highScorePath, HighScore.ToString());
        }
        catch
        {
            // Dosya yazılamazsa oyunun akışı kesilmez.
        }
    }
}
