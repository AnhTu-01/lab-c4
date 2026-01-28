using UnityEngine;
using UnityEngine.Video;

public class Lab7_VideoEvents : MonoBehaviour
{
    [Header("References")]
    public VideoPlayer videoPlayer;
    public GameObject endPanel;

    void Awake()
    {
        if (endPanel != null)
            endPanel.SetActive(false);

        // Đăng ký event
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnDestroy()
    {
        // Hủy đăng ký để tránh lỗi khi đổi scene / stop play
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnPrepared;
            videoPlayer.loopPointReached -= OnVideoEnd;
        }
    }

    // Khi video prepare xong (buffer xong)
    void OnPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared - ready to play");
        // (optional) có thể auto-play ở đây:
        // vp.Play();
    }

    // Khi video chạy đến cuối
    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video finished!");
        if (endPanel != null)
            endPanel.SetActive(true);
    }
}
