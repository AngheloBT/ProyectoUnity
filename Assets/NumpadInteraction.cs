using UnityEngine;
using UnityEngine.InputSystem;

public class NumpadInteraction : MonoBehaviour
{
    [Header("Referencias")]
    public Camera mainCamera;
    public Camera numpadCamera;
    public GameObject numpadUI;
    public HUDController hud;
    public MonoBehaviour playerMovement; // Asignar el script que controla el movimiento del jugador

    private bool isPlayerNear = false;
    private bool codeEntered = false;

    void Start()
    {
        if (hud == null)
            hud = FindFirstObjectByType<HUDController>();

        if (numpadUI != null)
            numpadUI.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (isPlayerNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (numpadUI.activeSelf)
                CloseNumpad();
            else if (!codeEntered)
                OpenNumpad();
        }
    }

    private void OpenNumpad()
    {
        if (mainCamera != null) mainCamera.enabled = false;
        if (numpadCamera != null) numpadCamera.enabled = true;
        if (numpadUI != null) numpadUI.SetActive(true);

        // 🔹 Bloquear movimiento del jugador
        if (playerMovement != null)
            playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        AudioManager.Instance.PlaySound(AudioManager.Instance.entrada_tablet);

        hud?.MostrarInteraccion("", false);
    }

    private void CloseNumpad()
    {
        if (mainCamera != null) mainCamera.enabled = true;
        if (numpadCamera != null) numpadCamera.enabled = false;
        if (numpadUI != null) numpadUI.SetActive(false);

        // 🔹 Desbloquear movimiento del jugador
        if (playerMovement != null)
            playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        AudioManager.Instance.PlaySound(AudioManager.Instance.cerrar_tablet);
    }

    public void NotifyCodeEntered()
    {
        codeEntered = true;
        CloseNumpad();
    }

    public bool IsNumpadActive()
    {
        return numpadUI != null && numpadUI.activeSelf;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            hud?.MostrarInteraccion("[E] Usar panel", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            hud?.MostrarInteraccion("", false);

            // 🔹 Asegurarse de desbloquear al salir del trigger
            if (playerMovement != null)
                playerMovement.enabled = true;
        }
    }
}
