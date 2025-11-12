using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI resultsText;

    void Start()
    {
        // Mostra cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pega dados do GameManager (que persiste entre cenas)
        DisplayResults();
    }

    void DisplayResults()
    {
        // Calcula ranking
        int completedObjectives = 0;
        
        if (GameManager.Instance.objective_Makita) completedObjectives++;
        if (GameManager.Instance.objective_Donuts) completedObjectives++;
        if (GameManager.Instance.objective_Stealth) completedObjectives++;

        string rank = "";
        Color rankColor = Color.white;

        if (completedObjectives == 3)
        {
            rank = "PLATINA";
            rankColor = new Color(0.8f, 0.8f, 0.8f); // Prata brilhante
            titleText.text = "MISSÃO PERFEITA!";
        }
        else if (completedObjectives == 2)
        {
            rank = "OURO";
            rankColor = Color.yellow;
            titleText.text = "MISSÃO COMPLETA!";
        }
        else if (completedObjectives == 1)
        {
            rank = "PRATA";
            rankColor = new Color(0.75f, 0.75f, 0.75f);
            titleText.text = "MISSÃO COMPLETA";
        }

        titleText.color = rankColor;

        // Monta texto de resultados
        string results = $"<size=48>{rank}</size>\n\n";
        results += "━━━━━━━━━━━━━━━━━━━━━\n\n";
        results += $"{(GameManager.Instance.objective_Makita ? "OK" : "X")} Makita Roubada\n\n";
        results += $"{(GameManager.Instance.objective_Donuts ? "OK" : "X")} 10 Donuts Coletados ({GameManager.Instance.donutsCollected}/10)\n\n";
        results += $"{(GameManager.Instance.objective_Stealth ? "OK" : "X")} Não Foi Detectado\n\n";

        resultsText.text = results;
    }

    public void RestartGame()
    {
        // Reseta o GameManager
        GameManager.Instance.ResetGame();
        
        // Carrega cena do jogo
        SceneManager.LoadScene("SampleScene"); // Troca pelo nome da sua cena
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saindo do jogo...");
    }
}