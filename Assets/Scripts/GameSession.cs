using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
  [SerializeField] TextMeshProUGUI livesText;
  [SerializeField] TextMeshProUGUI scoreText;
  [SerializeField] int playerLives = 3;
  [SerializeField] public int score = 0;
    void Awake()
    {
        int numGameSessions = FindObjectsOfType<GameSession>().Length;
        if(numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        livesText.text = playerLives.ToString();
        scoreText.text = score.ToString();
    }
    public void ProcessPlayerDeath()
    {
        if(playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            ResetGameSession();
        }
    }
    public void AddScore(int pointsToAdd)
    {
        score += pointsToAdd;
        scoreText.text = score.ToString();
    }
    public void TakeLife()
{
    playerLives --;
    int CurrentScene = SceneManager.GetActiveScene().buildIndex;
    SceneManager.LoadScene(CurrentScene);
    livesText.text = playerLives.ToString();
}
void ResetGameSession()
{
    FindObjectOfType<ScenePersist>().ResetSceneRepsist();
    SceneManager.LoadScene(0);
    Destroy(gameObject);
}
}
