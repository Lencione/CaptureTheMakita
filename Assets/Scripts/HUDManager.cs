using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI donutsText;
    public TextMeshProUGUI makitaText;
    public TextMeshProUGUI stealthText;

    void Update()
    {
        UpdateHUD();
    }

    void UpdateHUD()
    {
        // Atualiza Donuts
        donutsText.text = $"Donuts: {GameManager.Instance.donutsCollected}/{GameManager.Instance.totalDonuts}";

        // Atualiza Makita
        if (GameManager.Instance.hasMakita)
        {
            makitaText.text = "Makita: OK";
            makitaText.color = Color.green;
        }
        else
        {
            makitaText.text = "Makita: X";
            makitaText.color = Color.red;
        }

        // Atualiza Stealth
        if (GameManager.Instance.wasDetected)
        {
            stealthText.text = "Avistado: X";
            stealthText.color = Color.red;
        }
        else
        {
            stealthText.text = "Avistado: OK";
            stealthText.color = Color.green;
        }
    }
}