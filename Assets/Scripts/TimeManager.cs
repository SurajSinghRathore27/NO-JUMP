using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Only needed if you update UI Text directly

public class TimerManager : MonoBehaviour
{
    public static TimerManager instance; // Singleton

    [Header("Timer Settings")]
    public float totalTime = 300f; // total seconds (e.g., 5 minutes)
    private float currentTime;
    private bool isTimerRunning = true;

    private void Awake()
    {
        // Singleton Pattern (only 1 TimerManager exists)
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Survive scene changes
            currentTime = totalTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0f)
            {
                currentTime = 0f;
                isTimerRunning = false;
                OnTimerEnd();
            }
        }
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }

    public void OnTimerEnd()
    {
        Debug.Log("Time's Up!");
        // Optional: Load Game Over scene or show retry button
        // SceneManager.LoadScene("GameOverScene");
    }

    public void SaveFinalTimeAndLoadResults()
    {
        PlayerPrefs.SetFloat("FinalTime", currentTime);
        PlayerPrefs.Save();
        SceneManager.LoadScene("FinalScene"); // load the result scene
    }
}
