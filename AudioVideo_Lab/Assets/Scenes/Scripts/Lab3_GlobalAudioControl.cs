using UnityEngine;
using UnityEngine.InputSystem;

public class Lab3_GlobalAudioControl : MonoBehaviour
{
    private bool muted = false;
    private bool paused = false;
    private float lastVolume = 1f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // M: Mute / Unmute (AudioListener.volume)
        if (kb.mKey.wasPressedThisFrame)
        {
            muted = !muted;

            if (muted)
            {
                lastVolume = AudioListener.volume;
                AudioListener.volume = 0f;
            }
            else
            {
                AudioListener.volume = (lastVolume <= 0f) ? 1f : lastVolume;
            }

            Debug.Log($"Muted = {muted}, Volume = {AudioListener.volume}");
        }

        // P: Pause / Resume toàn bộ audio
        if (kb.pKey.wasPressedThisFrame)
        {
            paused = !paused;
            AudioListener.pause = paused;

            Debug.Log($"Paused = {paused}");
        }
    }
}
