using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    public string gameSceneName = "SampleScene"; // Nome da sua cena de jogo

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        
        // Quando vídeo terminar, carrega o jogo
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void Update()
    {
        // Pressiona qualquer tecla pra pular
        if (Input.anyKeyDown)
        {
            LoadGameScene();
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameScene();
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}