using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private int highScore;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("PontuacaoMaxima");
        highScoreText.text = "Pontuação Máxima: " + highScore;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Jogo");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
