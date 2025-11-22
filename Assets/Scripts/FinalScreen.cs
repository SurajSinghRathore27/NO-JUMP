using UnityEngine;
using UnityEngine.UI;

public class FinalScreen : MonoBehaviour
{
    public Text totalTimeText; 

    void Start()
    {
        
        float level1Time = PlayerPrefs.GetFloat("Level1Time", 0f);
        float level2Time = PlayerPrefs.GetFloat("Level2Time", 0f);
        float level3Time = PlayerPrefs.GetFloat("Level3Time", 0f);
        float level4Time = PlayerPrefs.GetFloat("Level4Time", 0f);
        float level5Time = PlayerPrefs.GetFloat("Level5Time", 0f);

        
        float totalTime = level1Time + level2Time + level3Time + level4Time + level5Time;

     
        totalTimeText.text = "Total Time Remaining: " + totalTime.ToString("F2") + " seconds";
    }
}
