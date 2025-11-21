using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int pontuacao = 0;
    public float totalTime;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI pontuacaoFinal;
    public GameObject[] telas;
    public bool timerIsRunning;
    private int pontuacaoMaxima;
    public UISpawner spawner;

    void Start()
    {
        pontuacaoMaxima = PlayerPrefs.GetInt("PontuacaoMaxima");
        totalTime = 121f;
    }

    void Update()
    {
        if (totalTime > 0)
        {
            totalTime -= Time.deltaTime;
            UpdateTimerDisplay();
        }
        else
        {
            totalTime = 0;
            timerIsRunning = false;
            telas[0].SetActive(false);
            telas[1].SetActive(true);
            pontuacaoFinal.text = "Pontuação Final: " + pontuacao;
            if (pontuacaoMaxima < pontuacao)
            {
                PlayerPrefs.SetInt("PontuacaoMaxima", pontuacao);
            }
            spawner.DeletarObjetosSpawnados();
        }
    }

    public void UpdateTimerDisplay()
    {
        TimeSpan time = TimeSpan.FromSeconds(totalTime);
        timerText.text = "Tempo: " + time.ToString(@"mm\:ss");
    }

    public void UpdatePontuacao(bool ponto)
    {
        if (ponto == true)
        {
            pontuacao++;
        }
        else if (ponto == false)
        {
            pontuacao--;
        }
    }
    

    public void MenuButton()
    {
        SceneManager.LoadScene("TelaInicial");
    }
}
