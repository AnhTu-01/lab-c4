using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class Lab5_VideoTrigger : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.vKey.wasPressedThisFrame)
        {
            // Gọi Prepare để chắc chắn bắn event prepareCompleted
            if (!videoPlayer.isPrepared)
            {
                videoPlayer.Prepare();
            }

            videoPlayer.Play();
            Debug.Log("Video Play");
        }
    }
}
