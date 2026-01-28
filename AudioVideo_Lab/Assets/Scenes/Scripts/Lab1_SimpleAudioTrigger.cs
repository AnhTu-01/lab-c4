using UnityEngine;
using UnityEngine.InputSystem;

public class Lab1_SimpleAudioTrigger : MonoBehaviour
{
    public AudioSource audioSource;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.wasPressedThisFrame)
            audioSource.Play();

        if (kb.sKey.wasPressedThisFrame)
            audioSource.Stop();
    }
}
