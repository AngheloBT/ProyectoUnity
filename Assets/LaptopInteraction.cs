using UnityEngine;
using UnityEngine.InputSystem;

public class LaptopInteraction : MonoBehaviour
{
    [Header("Referencias")]
    public HUDController hud;          // HUD principal
    public LaptopTerminalUI laptopUI;  // UI de la laptop
    public PickupUSB_Data usb;         // USB key
    public LeverActivator lever;       // Palanca/energía
    public Camera mainCamera;
    public Camera laptopCamera;
    public GameMenuController menuController; // Referencia al menú principal
    [Header("Player")]
    public MonoBehaviour playerMovementScript; // arrastra aquí tu script de movimiento


    [Header("Distancia de interacción")]
    public float interactDistance = 2f;

    private bool isPlayerNear = false;
    private bool isUIOpen = false;

    private AudioSource laptopAudioSource;

    // Player control
    private PlayerInput playerInput;

    void Start()
    {
        if (hud == null)
            hud = FindFirstObjectByType<HUDController>();

        if (menuController == null)
            Debug.LogWarning("No se asignó GameMenuController en LaptopInteraction.");

        // AudioSource para laptop
        laptopAudioSource = gameObject.AddComponent<AudioSource>();
        laptopAudioSource.playOnAwake = false;
        laptopAudioSource.loop = true; 
        laptopAudioSource.volume = AudioManager.Instance.sfxSource.volume;

        // PlayerInput
        playerInput = FindFirstObjectByType<PlayerInput>();
    }

    void Update()
    {
        if (!isPlayerNear || Keyboard.current == null) return;

        // Interactuar con laptop (E)
        if (Keyboard.current.eKey.wasPressedThisFrame && !isUIOpen)
        {
            if (!lever.IsActivated())
            {
                hud.MostrarDialogo("No hay energía. Activa el panel primero.");
                return;
            }

            if (!usb.HasPickedUp)
            {
                hud.MostrarDialogo("Necesitas la USB key para usar la laptop.");
                return;
            }

            OpenLaptopUI();
        }

        // Cerrar laptop con Esc
        if (Keyboard.current.escapeKey.wasPressedThisFrame && isUIOpen)
        {
            CloseLaptopUI();
        }
    }

    private void OpenLaptopUI()
    {
        isUIOpen = true;

        // Bloquear pausa
        menuController?.EnterLaptop();

        // Desactivar movimiento del jugador
        SetPlayerControl(false);

        // Activar UI y cámara de laptop
        if (laptopUI != null)
            laptopUI.gameObject.SetActive(true);

        if (mainCamera != null)
            mainCamera.enabled = false;

        if (laptopCamera != null)
            laptopCamera.enabled = true;

        // Ocultar HUD objetivo e interacción
        hud.MostrarObjetivo(false);
        hud.MostrarInteraccion("", false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Reproducir sonido ambiental de laptop
        if (AudioManager.Instance.computadora_interaccion != null)
        {
            laptopAudioSource.clip = AudioManager.Instance.computadora_interaccion;
            laptopAudioSource.Play();
        }
    }

    private void CloseLaptopUI()
    {
        if (!isUIOpen) return;

        isUIOpen = false;

        // Permitir pausa
        menuController?.ExitLaptop();

        // Reactivar movimiento
        SetPlayerControl(true);

        // Desactivar UI y volver a cámara principal
        if (laptopUI != null)
            laptopUI.gameObject.SetActive(false);

        if (laptopCamera != null)
            laptopCamera.enabled = false;

        if (mainCamera != null)
            mainCamera.enabled = true;

        // Restaurar HUD objetivo
        hud.MostrarObjetivo(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Detener sonido
        if (laptopAudioSource.isPlaying)
            laptopAudioSource.Stop();
    }

    private void SetPlayerControl(bool enabled)
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = enabled;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = true;

        if (!lever.IsActivated())
            hud.MostrarDialogo("No hay energía. Activa el panel primero.");
        else if (!usb.HasPickedUp)
            hud.MostrarDialogo("Necesitas la USB key para interactuar.");
        else
            hud.MostrarInteraccion("[E] Usar terminal", true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = false;
        hud.MostrarInteraccion("", false);

        CloseLaptopUI();
    }
}
