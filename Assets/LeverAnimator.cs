using UnityEngine;
using UnityEngine.InputSystem;

public class LeverActivator : MonoBehaviour
{
    public Animator leverAnimator;

    [Header("HUD")]
    public HUDController hud;  // Referencia a tu HUD

    [Header("Luces del tablero")]
    public Light lightToTurnOn;   // Luz que se encenderá
    public Light lightToTurnOff;  // Luz que se apagará

    private bool playerNear = false;
    private bool hasActivated = false;

    void Update()
    {
        if (playerNear && !hasActivated && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            leverAnimator.SetTrigger("activate");
            hasActivated = true;

            // 🔊 Reproducir sonido de encender energía
            AudioManager.Instance.PlaySound(AudioManager.Instance.encender_energia);

            // 🔹 Cambiar luces
            if (lightToTurnOn != null) lightToTurnOn.enabled = true;
            if (lightToTurnOff != null) lightToTurnOff.enabled = false;

            // Ocultar mensaje de interacción
            hud?.MostrarInteraccion("", false);

            // ✅ Actualizar progreso global solo al activar la palanca
            GameProgressManager.IncrementarProgreso(hud);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasActivated)
        {
            playerNear = true;
            hud?.MostrarInteraccion("[E] activar la palanca", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            hud?.MostrarInteraccion("", false);
        }
    }

    public bool IsActivated()
    {
        return hasActivated;
    }
}
