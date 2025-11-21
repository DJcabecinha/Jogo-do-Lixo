using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int score = 0;
    public float remainingTime;
    public TextMeshProUGUI timerTextUI;
    public TextMeshProUGUI finalScoreText;
    public GameObject[] screens;
    public bool timerIsRunning;
    private int highScore;
    public UISpawner uiSpawner;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("PontuacaoMaxima");
        remainingTime = 121f;
    }

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            remainingTime = 0;
            timerIsRunning = false;
            screens[0].SetActive(false);
            screens[1].SetActive(true);
            finalScoreText.text = "Pontuação Final: " + score;
            if (highScore < score)
            {
                PlayerPrefs.SetInt("PontuacaoMaxima", score);
            }
            uiSpawner.ClearSpawnedObjects();
        }
    }

    public void UpdateTimerUI()
    {
        TimeSpan time = TimeSpan.FromSeconds(remainingTime);
        timerTextUI.text = "Tempo: " + time.ToString(@"mm\:ss");
    }

    public void UpdateScore(bool correct)
    {
        if (correct == true)
        {
            score++;
        }
        else if (correct == false)
        {
            score--;
        }
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("TelaInicial");
    }
}
