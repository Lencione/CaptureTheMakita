using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ExtractionZone : MonoBehaviour
{
    [Header("Error Message")]
    public GameObject errorMessagePanel;
    public TextMeshProUGUI errorMessageText;

    [Header("Result Modal")]
    public GameObject resultModal;
    public TextMeshProUGUI resultTitle;
    public TextMeshProUGUI resultDetails;

    private bool playerInZone = false;
    private bool showingResult = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            CheckExtraction();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            HideErrorMessage();
        }
    }

    void Update()
    {
        // Se tá mostrando resultado, espera ESPAÇO
        if (showingResult && Input.GetKeyDown(KeyCode.Space))
        {
            LoadGameOverScene();
        }
    }

    void CheckExtraction()
    {
        if (GameManager.Instance.hasMakita)
        {
            // TEM MAKITA - Mostra resultado
            GameManager.Instance.ReachExit(); // Calcula ranking
            ShowResultModal();
        }
        else
        {
            // NÃO TEM - Mostra erro
            ShowErrorMessage("VOCÊ DEVE CAPTURAR A MAKITA\nANTES DE SAIR DA CASA");
        }
    }

    void ShowErrorMessage(string text)
    {
        if (errorMessagePanel != null)
        {
            errorMessagePanel.SetActive(true);
            errorMessageText.text = text;
            StartCoroutine(HideErrorMessageAfterDelay(3f));
        }
    }

    void HideErrorMessage()
    {
        if (errorMessagePanel != null)
        {
            errorMessagePanel.SetActive(false);
        }
    }

    IEnumerator HideErrorMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideErrorMessage();
    }

    void ShowResultModal()
    {
        showingResult = true;
        resultModal.SetActive(true);

        // Pausa o jogo
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Calcula ranking
        int completedObjectives = 0;
        if (GameManager.Instance.objective_Makita) completedObjectives++;
        if (GameManager.Instance.objective_Donuts) completedObjectives++;
        if (GameManager.Instance.objective_Stealth) completedObjectives++;

        string rank = "";
        Color rankColor = Color.white;

        if (completedObjectives == 3)
        {
            rank = "PLATINA - PERFEITO!";
            rankColor = new Color(0.9f, 0.9f, 1f);
        }
        else if (completedObjectives == 2)
        {
            rank = "OURO - MUITO BEM!";
            rankColor = Color.yellow;
        }
        else
        {
            rank = "PRATA - PASSOU!";
            rankColor = new Color(0.75f, 0.75f, 0.75f);
        }

        resultTitle.text = rank;
        resultTitle.color = rankColor;

        // Detalhes
        string details = "";
        details += $"{(GameManager.Instance.objective_Makita ? "OK" : "X")} Makita Capturada\n\n";
        details += $"{(GameManager.Instance.objective_Donuts ? "OK" : "X")} 10 Donuts ({GameManager.Instance.donutsCollected}/10)\n\n";
        details += $"{(GameManager.Instance.objective_Stealth ? "OK" : "X")} Não Detectado\n";

        resultDetails.text = details;
    }

    void LoadGameOverScene()
    {
        Time.timeScale = 1f; // Despausa antes de trocar cena
        SceneManager.LoadScene("GameOver");
    }
}