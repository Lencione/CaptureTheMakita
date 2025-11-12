using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        // Singleton: só existe uma música
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Não destrói ao trocar de cena
        }
        else
        {
            Destroy(gameObject); // Se já existe, destrói o duplicado
        }
    }
}