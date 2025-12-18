using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("AudioSource principal")]
    public AudioSource sfxSource;

    [Header("Sonidos + volumen individual")]
    public AudioClip cerrar_tablet;
    [Range(0f, 1f)] public float cerrar_tablet_volumen = 0.7f;

    public AudioClip click_numpad;
    [Range(0f, 1f)] public float click_numpad_volumen = 1f;

    public AudioClip codigo_recibido;
    [Range(0f, 1f)] public float codigo_recibido_volumen = 0.8f;

    public AudioClip codigo_incorrecto;
    [Range(0f, 1f)] public float codigo_incorrecto_volumen = 0.8f;

    public AudioClip codigo_confirmado;
    [Range(0f, 1f)] public float codigo_confirmado_volumen = 0.8f;

    public AudioClip encender_energia;
    [Range(0f, 1f)] public float encender_energia_volumen = 1f;

    public AudioClip entrada_tablet;
    [Range(0f, 1f)] public float entrada_tablet_volumen = 0.9f;

    public AudioClip sonido_ambiente;
    [Range(0f, 1f)] public float sonido_ambiente_volumen = 0.5f;

    public AudioClip tablet_sonido;
    [Range(0f, 1f)] public float tablet_sonido_volumen = 0.6f;

    public AudioClip usb_recogido;
    [Range(0f, 1f)] public float usb_recogido_volumen = 0.8f;

    public AudioClip computadora_interaccion;
    [Range(0f, 1f)] public float computadora_interaccion_volumen = 0.5f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: Clip no asignado.");
            return;
        }

        float volume = GetVolumeForClip(clip);
        sfxSource.PlayOneShot(clip, volume);
    }

    // 🔎 Devuelve el volumen correspondiente según el clip
    private float GetVolumeForClip(AudioClip clip)
    {
        if (clip == cerrar_tablet) return cerrar_tablet_volumen;
        if (clip == click_numpad) return click_numpad_volumen;
        if (clip == codigo_recibido) return codigo_recibido_volumen;
        if (clip == codigo_incorrecto) return codigo_incorrecto_volumen;
        if (clip == codigo_confirmado) return codigo_confirmado_volumen;
        if (clip == encender_energia) return encender_energia_volumen;
        if (clip == entrada_tablet) return entrada_tablet_volumen;
        if (clip == sonido_ambiente) return sonido_ambiente_volumen;
        if (clip == tablet_sonido) return tablet_sonido_volumen;
        if (clip == usb_recogido) return usb_recogido_volumen;
        if (clip == computadora_interaccion) return computadora_interaccion_volumen;

        // valor por defecto si no coincide con ninguno
        return 1f;
    }
}
