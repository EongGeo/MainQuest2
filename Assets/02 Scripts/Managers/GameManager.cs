using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int goalItemNumber = 10;
    private int bestScore = 0;
    private int currentScore = 0;
    private int currentItemNumber = 0;
    public int BestScore {  get { return bestScore; } }
    public int CurScore {  get { return currentScore; } }
    public int CurNum { get { return currentItemNumber; } }
    public int GoalNum { get { return goalItemNumber; } }

    public void GetItem(Item item)
    {
        currentScore += item.Score;
        currentItemNumber++;
        UIManager.Instance.ScoreUpdate();
    }

    public void GameOver(bool gameClear)
    {
        if (gameClear) currentScore += 20;
        bestScore = bestScore > currentScore ? bestScore : currentScore;

        UIManager.Instance.GetGameResult();
        SoundManager.Instance.StopBGM();

        Time.timeScale = 0f;
    }
    public void InitGame()
    {
        currentScore = 0;
        currentItemNumber = 0;
    }

}
