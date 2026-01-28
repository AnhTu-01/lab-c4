using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GeneratedBeepAudio : MonoBehaviour
{
    public float frequency = 440f;
    public float duration = 0.5f;

    void Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        source.clip = CreateSineWave();
        source.playOnAwake = false;
    }

    AudioClip CreateSineWave()
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            data[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate);
        }

        AudioClip clip = AudioClip.Create(
            "GeneratedBeep",
            samples,
            1,
            sampleRate,
            false
        );

        clip.SetData(data, 0);
        return clip;
    }
}
