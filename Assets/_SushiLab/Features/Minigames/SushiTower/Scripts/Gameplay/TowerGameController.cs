using System;
using TMPro;
using UnityEngine;

public class TowerGameController : MonoBehaviour
{
    public int score = 0;
    public bool gameOver = false;

    public TowerSpawner towerSpawner;
    public TowerCamera towerCamera;
    public Collider2D platformCollider;
    public TMP_Text scoreText;
    public TowerUIController towerUI;

    public float highestSupportY;

    public int RunReward { get; private set; }

    void Start()
    {
        highestSupportY = platformCollider.bounds.max.y;
        scoreText.text = "Puntos: 0";
    }

    public void AddPoint(float pieceTop)
    {
        if (gameOver)
            return;

        score++;
        scoreText.text = "Puntos: " + score;

        highestSupportY = Mathf.Max(
            highestSupportY, pieceTop
        );

        towerCamera.UpdateHeight(highestSupportY);

        Debug.Log("Puntuacion: " + score);
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        towerSpawner.StopSpawning();

        RunReward = AwardRunReward();
        towerUI.ShowGameOver(score, RunReward);

        Debug.Log("GAME OVER! Puntuacion final: " + score);
    }

    private int AwardRunReward()
    {
        DailyRewardManager dailyRewards = DailyRewardManager.Instance;
        if (dailyRewards == null || !dailyRewards.CanPlayForReward())
        {
            Debug.Log("Sushi Tower: no hay recompensas diarias disponibles.");
            return 0;
        }

        dailyRewards.RegisterMatchPlayed();

        if (score <= 0)
        {
            return 0;
        }

        if (EconomyManager.Instance == null)
        {
            Debug.LogError("Sushi Tower: no se encontro EconomyManager; no se otorgo la recompensa.");
            return 0;
        }

        string transactionId = "sushi_tower_" + Guid.NewGuid();
        if (!EconomyManager.Instance.AddSushiDollars(score, transactionId))
        {
            Debug.LogError("Sushi Tower: no se pudo registrar la recompensa.");
            return 0;
        }

        Debug.Log("Sushi Tower: +" + score + " SushiDolares.");
        return score;
    }
}
