using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroCutsceneController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource bgm;
    public string gameplaySceneName = "GameplayScene";

    void Start()
    {
        // đảm bảo video phát
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoEnd;
            videoPlayer.Play();
        }

        // nhạc nền
        if (bgm != null)
        {
            bgm.loop = true;
            bgm.Play();
        }
    }

    public void Skip()
    {
        GoToGameplay();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        GoToGameplay();
    }

    void GoToGameplay()
    {
        if (bgm != null) bgm.Stop();
        if (videoPlayer != null) videoPlayer.Stop();

        SceneManager.LoadScene(gameplaySceneName);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoEnd;
    }
}
