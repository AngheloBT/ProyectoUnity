using UnityEngine;
using System.Collections;

public class AmbientSoundManager : MonoBehaviour
{
    [Header("Clips de ambiente")]
    public AudioClip clip1;
    public AudioClip clip2;

    [Header("Volúmenes individuales")]
    [Range(0f, 1f)] public float volumeClip1 = 0.5f;
    [Range(0f, 1f)] public float volumeClip2 = 0.5f;

    [Header("Tiempo entre clips")]
    public float minDelay = 2f;
    public float maxDelay = 5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = false; // no loop automático, lo controlamos nosotros
        StartCoroutine(AmbientLoop());
    }

    private IEnumerator AmbientLoop()
    {
        AudioClip[] clips = new AudioClip[] { clip1, clip2 };

        while (true)
        {
            // Elegir clip aleatorio
            int index = Random.Range(0, clips.Length);
            AudioClip clip = clips[index];

            // Ajustar volumen según clip
            audioSource.volume = (index == 0) ? volumeClip1 : volumeClip2;

            // Reproducir clip
            audioSource.PlayOneShot(clip);

            // Esperar duración del clip + tiempo aleatorio
            float waitTime = clip.length + Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
