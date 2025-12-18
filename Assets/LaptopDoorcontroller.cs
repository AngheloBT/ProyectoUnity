using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class LaptopDoorController : MonoBehaviour
{
    public Animator doorAnimator;
    public float animationDuration = 2f;
    public float autoCloseDelay = 1f;

    [Header("HUD")]
    public HUDController hud;       // Referencia al HUD en la escena
    public float dialogoDuration = 3f; // Duración del diálogo temporal

    [Header("Menu")]
    public GameMenuController menuController; // Referencia al menú principal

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
            hud?.MostrarInteraccion("[E] Abrir puerta", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            hud?.MostrarInteraccion("", false);
        }
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!playerInRange) return;

        if (!canOpen)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.codigo_incorrecto);
            hud?.MostrarDialogo("La puerta está bloqueada por la terminal.", dialogoDuration);
            return;
        }

        if (doorAnimator != null && !isAnimating)
            StartCoroutine(OpenAndAutoClose());
    }

    private IEnumerator OpenAndAutoClose()
    {
        isAnimating = true;

        doorAnimator.Play("OpenDoor");

        menuController?.ShowLevelComplete();

        yield return new WaitForSeconds(animationDuration + autoCloseDelay);

        doorAnimator.Play("CloseDoor");

        yield return new WaitForSeconds(animationDuration);

        doorAnimator.Play("idle");
        isAnimating = false;

        // 🔹 Aquí termina la animación y se muestra el panel de nivel completo
    }
}
