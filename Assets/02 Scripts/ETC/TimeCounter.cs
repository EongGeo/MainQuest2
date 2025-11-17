using TMPro;
using UnityEngine;

public class TimeCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timer;
    [SerializeField] private float timeLimit = 30.0f;
    private float currentTime;

    private void Start()
    {
        ResetTimer();
    }

    private void Update()
    {
        currentTime -= Time.deltaTime;
        timer.text = $"{currentTime:F1}";

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timer.text = $"{currentTime:F1}";
            Managers.Game.GameOver(false);
        }
    }
    public void ResetTimer()
    {
        currentTime = timeLimit;
        timer.text = $"{currentTime:F1}";
    }

}
