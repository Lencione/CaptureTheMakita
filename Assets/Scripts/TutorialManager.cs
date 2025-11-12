using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialModal; // Referência ao modal
    private bool tutorialActive = true;

    void Start()
    {
        // Mostra o modal
        tutorialModal.SetActive(true);
        
        // PAUSA o jogo
        Time.timeScale = 0f;
        
        // Desabilita movimento do player (opcional)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // Espera apertar ESPAÇO pra fechar
        if (tutorialActive && Input.GetKeyDown(KeyCode.Space))
        {
            CloseTutorial();
        }
    }

    void CloseTutorial()
    {
        tutorialActive = false;
        tutorialModal.SetActive(false);
        
        // DESPAUSA o jogo
        Time.timeScale = 1f;
        
        // Trava cursor de novo pro jogo
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        Debug.Log("Tutorial fechado - Jogo iniciado!");
    }
}