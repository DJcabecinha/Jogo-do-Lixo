using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private int pontuacaoMaxima;
    public TextMeshProUGUI textMaxPoint;

    void Start()
    {
        pontuacaoMaxima = PlayerPrefs.GetInt("PontuacaoMaxima");
        textMaxPoint.text = "Pontuação Máxima: " + pontuacaoMaxima;
    }

    public void JogarButton()
    {
        SceneManager.LoadScene("Jogo");
    }

    public void SairButton()
    {
        Application.Quit();
    }
}
