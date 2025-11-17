using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI bestScore;
    [SerializeField] private TextMeshProUGUI currentScore;
    [SerializeField] private TextMeshProUGUI goal;

    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject exitButton;
    [SerializeField] private TextMeshProUGUI finalScore;

    [SerializeField] private TimeCounter timeCounter;

    private void Awake()
    {
        Instance = this;
    }
    public void ScoreUpdate()
    {
        currentScore.text = $"Score : {Managers.Game.CurScore}";
        goal.text = $"Goal : {Managers.Game.CurNum} / {Managers.Game.GoalNum}";
    }
    public void RestartButtonClick()
    {
        Time.timeScale = 1.0f;
        resultPanel.SetActive(false);
        timeCounter.ResetTimer();
        SoundManager.Instance.PlayGameBGM();
        ItemSpawner.Instance.ReSpawn();
        Managers.Game.InitGame();
        ScoreUpdate();
    }
    public void ExitButtonClick()
    {
        Application.Quit();
    }
    public void GetGameResult()
    {
        resultPanel.SetActive(true);
        bestScore.text = $"Best Score : {Managers.Game.BestScore}";
        finalScore.text = $"{Managers.Game.CurScore}";
    }
}
