using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    [Header("Mission Status")]
    public int donutsCollected = 0;
    public int totalDonuts = 10;
    public bool hasMakita = false;
    public bool wasDetected = false;

    [Header("Mission Objectives")]
    public bool objective_Makita = false; // OBRIGATÓRIO
    public bool objective_Donuts = false; // OPCIONAL
    public bool objective_Stealth = true; // OPCIONAL (começa true, vira false se detectado)

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Método chamado quando coleta donut
    public void CollectDonut()
    {
        donutsCollected++;
        Debug.Log($"Donuts: {donutsCollected}/{totalDonuts}");

        if (donutsCollected >= totalDonuts)
        {
            objective_Donuts = true;
            Debug.Log("✅ Missão DONUTS completa!");
        }
    }

    // Método chamado quando pega a Makita
    public void CollectMakita()
    {
        hasMakita = true;
        objective_Makita = true;
        Debug.Log("✅ MAKITA coletada! Volte pro ponto de fuga!");
    }

    // Método chamado quando inimigo te vê
    public void PlayerDetected()
    {
        if (!wasDetected) // Só marca uma vez
        {
            wasDetected = true;
            objective_Stealth = false;
            Debug.Log("❌ Você foi DETECTADO! Missão Stealth falhou.");
        }
    }

    // Método chamado no ponto de saída
    public void ReachExit()
    {
        if (!hasMakita)
        {
            Debug.Log("❌ Você precisa da MAKITA pra sair!");
            return;
        }

        // Calcular ranking
        CalculateRank();
    }

    void CalculateRank()
    {
        int completedObjectives = 0;

        if (objective_Makita) completedObjectives++; // Obrigatório
        if (objective_Donuts) completedObjectives++;
        if (objective_Stealth) completedObjectives++;

        Debug.Log("====== MISSÃO COMPLETA ======");
        Debug.Log($"Makita: {(objective_Makita ? "✅" : "❌")}");
        Debug.Log($"10 Donuts: {(objective_Donuts ? "✅" : "❌")}");
        Debug.Log($"Stealth: {(objective_Stealth ? "✅" : "❌")}");

        if (completedObjectives == 3)
        {
            Debug.Log("🏆 PLATINA! Perfeito!");
        }
        else if (completedObjectives == 2)
        {
            Debug.Log("🥇 OURO! Muito bem!");
        }
        else if (completedObjectives == 1)
        {
            Debug.Log("🥈 PRATA! Passou!");
        }

        // Aqui você pode carregar tela de vitória depois
        SceneManager.LoadScene("GameOver");
    }
    
    public void ResetGame()
    {
        // Reseta todos os valores
        donutsCollected = 0;
        hasMakita = false;
        wasDetected = false;
        objective_Makita = false;
        objective_Donuts = false;
        objective_Stealth = true;
    
        Debug.Log("Game resetado!");
    }
}