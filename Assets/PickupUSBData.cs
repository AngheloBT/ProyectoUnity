using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PickupUSB_Data : MonoBehaviour
{
    [Header("HUD")]
    public HUDController hud;  // Referencia a tu HUD

    public float messageDuration = 3f;

    private bool isPlayerNear = false;
    private bool hasPickedUp = false;

    void Update()
    {
        if (isPlayerNear && !hasPickedUp && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            PickUp();
        }
    }

    private void PickUp()
    {
        hasPickedUp = true;

        AudioManager.Instance.PlaySound(AudioManager.Instance.usb_recogido);

        // Guardar que el USB fue recogido
        PlayerPrefs.SetInt("HasDataUSB", 1);
        PlayerPrefs.Save();

        // Ocultar mensaje de interacción si estaba visible
        hud?.MostrarInteraccion("", false);

        // Mostrar diálogo y actualizar progreso después
        StartCoroutine(MostrarDialogoYActualizarProgreso());
    }

    private IEnumerator MostrarDialogoYActualizarProgreso()
    {
        // Mostrar mensaje
        hud?.MostrarDialogo("Has recogido la USB key. Llévalo a la laptop.", messageDuration);

        // Esperar a que se vea el mensaje
        yield return new WaitForSeconds(messageDuration);

        // ✅ Actualizar progreso global del HUD
        GameProgressManager.IncrementarProgreso(hud);

        // Desactivar objeto USB después de mostrar todo
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPickedUp)
        {
            isPlayerNear = true;
            hud?.MostrarInteraccion("[E] recoger el USB", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            hud?.MostrarInteraccion("", false);
        }
    }

    // ← Línea agregada para LaptopInteraction
    public bool HasPickedUp => hasPickedUp;
}
