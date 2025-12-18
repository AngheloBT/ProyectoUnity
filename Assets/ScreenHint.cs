using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class ScreenHint : MonoBehaviour
{
    [Header("Referencias")]     
    public GameObject screenUI;       
    public LeverActivator lever;

    [Header("Cámaras")]
    public Camera mainCamera;
    public Camera screenCamera;

    [Header("HUD principal")]
    public HUDController hud;  // ✅ ahora usamos directamente tu HUDController

    private bool isPlayerNear = false;
    private bool isScreenActive = false;
    private Coroutine typingRoutine;  
    private AudioSource tabletSource; // 🎧 fuente exclusiva de la tablet

    void Start()
    {
        if (screenUI != null)
            screenUI.SetActive(false);

        if (screenCamera != null)
            screenCamera.enabled = false;

        if (hud == null)
            hud = FindFirstObjectByType<HUDController>();

        // 🔊 Crear un AudioSource exclusivo para controlar los sonidos de la tablet
        tabletSource = gameObject.AddComponent<AudioSource>();
        tabletSource.playOnAwake = false;
        tabletSource.volume = AudioManager.Instance.sfxSource.volume;
    }

    void Update()
    {
        if (!isPlayerNear || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isScreenActive)
                OpenScreen();
            else
                CloseScreen();
        }
    }

    private void OpenScreen()
    {
        if (isScreenActive) return;
        isScreenActive = true;

        AudioManager.Instance.PlaySound(AudioManager.Instance.entrada_tablet);

        // 🔹 Ocultar el HUD completo mientras está la tablet
        if (hud != null)
            hud.gameObject.SetActive(false);

        if (screenUI != null)
            screenUI.SetActive(true);

        if (mainCamera != null)
            mainCamera.enabled = false;
        if (screenCamera != null)
            screenCamera.enabled = true;

        // Mostrar texto en la tablet
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (typingRoutine == null)
            typingRoutine = StartCoroutine(PlayTabletTypingSound(4, 2.6f));
    }

    private IEnumerator PlayTabletTypingSound(int repeatCount, float delay)
    {
        for (int i = 0; i < repeatCount && isScreenActive; i++)
        {
            if (AudioManager.Instance.tablet_sonido != null)
            {
                tabletSource.clip = AudioManager.Instance.tablet_sonido;
                tabletSource.Play();
            }
            yield return new WaitForSeconds(delay);
        }

        typingRoutine = null;
    }

    private void CloseScreen()
    {
        if (!isScreenActive) return;

        isScreenActive = false;

        if (tabletSource.isPlaying)
            tabletSource.Stop();

        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
            typingRoutine = null;
        }

        AudioManager.Instance.PlaySound(AudioManager.Instance.cerrar_tablet);

        if (screenUI != null)
            screenUI.SetActive(false);
        if (screenCamera != null)
            screenCamera.enabled = false;
        if (mainCamera != null)
            mainCamera.enabled = true;

        // 🔹 Reactivar el HUD al cerrar
        if (hud != null)
            hud.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;

            // ✅ Mostrar mensaje en el HUD de interacción
            if (hud != null)
                hud.MostrarInteraccion("[E] Revisar terminal", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            CloseScreen();

            // ✅ Ocultar mensaje del HUD de interacción
            if (hud != null)
                hud.MostrarInteraccion("", false);
        }
    }
}
