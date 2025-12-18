using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;
    public float autoCloseDelay = 1f;
    public float animationDuration = 2f;

    [Header("HUD")]
    public HUDController hud;           // Referencia a tu HUD
    public float dialogoDuration = 3f;  // Duración del diálogo temporal

    [HideInInspector]
    public bool canOpen = false;

    private bool playerInRange = false;
    private bool isAnimating = false;

    private PlayerInput playerInput;
    private InputAction interactAction;

    private void Awake()
    {
        playerInput = Object.FindFirstObjectByType<PlayerInput>();
        if (playerInput != null)
            interactAction = playerInput.actions["Interact"];
    }

    private void OnEnable()
    {
        if (interactAction != null)
            interactAction.performed += OnInteract;
    }

    private void OnDisable()
    {
        if (interactAction != null)
            interactAction.performed -= OnInteract;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            // Mostrar mensaje de interacción mientras el jugador esté cerca
            hud?.MostrarInteraccion("[E] Abrir puerta", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            // Ocultar mensaje de interacción
            hud?.MostrarInteraccion("", false);
        }
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!playerInRange) return;

        if (!canOpen)
        {
            // 🔊 Sonido de código incorrecto
            AudioManager.Instance.PlaySound(AudioManager.Instance.codigo_incorrecto);

            // Mostrar diálogo temporal de puerta bloqueada
            hud?.MostrarDialogo("La puerta está bloqueada. Ingresa el código de seguridad.", dialogoDuration);
            return;
        }

        if (doorAnimator != null && !isAnimating)
            StartCoroutine(OpenAndAutoClose());
    }

    private IEnumerator OpenAndAutoClose()
    {
        isAnimating = true;
        doorAnimator.Play("OpenDoor");

        yield return new WaitForSeconds(animationDuration + autoCloseDelay);

        doorAnimator.Play("CloseDoor");

        yield return new WaitForSeconds(animationDuration);

        doorAnimator.Play("idle");
        isAnimating = false;
    }
}
