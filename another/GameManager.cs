using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int killCount = 0;
    private int highScore = 0;
    public Text killCountText;
    public Text highScoreText;

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        
        UpdateKillCountUI();
        UpdateHighScoreUI();
    }


    public void AddKill()
    {
        killCount++;
        if (killCount > highScore)
        {
            highScore = killCount;
            SaveHighScore(); 
        }

        
        UpdateKillCountUI();
        UpdateHighScoreUI();
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save(); 
    }

  
    private void UpdateKillCountUI()
    {
        if (killCountText != null)
        {
            killCountText.text = " " + killCount;
        }
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            highScoreText.text = " " + highScore;
        }
    }
}
