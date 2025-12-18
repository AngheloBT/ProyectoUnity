using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PickupUSB : MonoBehaviour
{
    [Header("Referencias HUD")]
    public HUDController hud; // ✅ Asigna el HUD en el inspector

    [Header("Interfaz y numpad")]
    public float messageDuration = 3f;
    public NumpadButtons numpadButtons;

    [Header("Entrega al compañero")]
    public Transform companionZone;
    public Transform player;
    public float deliveryDistance = 2f;

    private bool isPlayerNear = false;
    private bool hasPickedUp = false;
    private bool hasDelivered = false;
    private bool isNearCompanion = false;
    private bool canDeliver = false;
    private bool canShowDeliveryMessage = false;

    void Update()
    {
        if (Keyboard.current == null) return;

        // --- Recoger el USB ---
        if (!hasPickedUp && isPlayerNear && Keyboard.current.eKey.wasPressedThisFrame)
            PickUp();

        // --- Detectar si estoy cerca del compañero ---
        if (hasPickedUp && !hasDelivered && companionZone != null && player != null)
        {
            float distance = Vector3.Distance(companionZone.position, player.position);
            bool wasNear = isNearCompanion;
            isNearCompanion = distance <= deliveryDistance;

            if (isNearCompanion && !wasNear && canShowDeliveryMessage)
                hud.MostrarInteraccion("[E] Entregar USB a tu companero", true);
            else if (!isNearCompanion && wasNear)
                hud.MostrarInteraccion("", false);

            if (isNearCompanion && canDeliver && Keyboard.current.eKey.wasPressedThisFrame)
                StartCoroutine(DeliverUSBConversation());
        }
    }

    private void PickUp()
    {
        hasPickedUp = true;
        AudioManager.Instance.PlaySound(AudioManager.Instance.usb_recogido);
        hud.MostrarDialogo("Has recogido el USB. Llévaselo a tu compañero.", messageDuration);

        StartCoroutine(EnableDeliveryAfterDelay());
        StartCoroutine(EnableDeliveryMessageAfterDelay());
        StartCoroutine(MoveUSBOutAfterDelay(2f));
    }

    private IEnumerator MoveUSBOutAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        transform.position = new Vector3(0, -100, 0);
    }

    private IEnumerator EnableDeliveryAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        canDeliver = true;
    }

    private IEnumerator EnableDeliveryMessageAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        canShowDeliveryMessage = true;
    }

    private IEnumerator DeliverUSBConversation()
    {
        hasDelivered = true;
        hud.MostrarInteraccion("", false);

        hud.MostrarDialogo("Yo: Encontré un USB, ¿podrías revisar a ver qué tiene?");
        yield return new WaitForSeconds(2.5f);

        hud.MostrarDialogo("Compañero: Ok, revisando... veamos qué hay...");
        yield return new WaitForSeconds(2.5f);

        string itemCode = Random.Range(1000, 9999).ToString("0000");
        Debug.Log("[USB] Código generado al entregar: " + itemCode);

        if (numpadButtons != null)
        {
            numpadButtons.SetCorrectCode(itemCode);
        }

        AudioManager.Instance.PlaySound(AudioManager.Instance.codigo_recibido);
        // ✅ Actualizar progreso global
        GameProgressManager.IncrementarProgreso(hud);

        hud.MostrarDialogo("Compañero: He encontrado algo... parece que tiene un código oculto: " + itemCode, 4f);
        yield return new WaitForSeconds(4f);


        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (!hasPickedUp)
                hud.MostrarInteraccion("[E] Recoger USB", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            hud.MostrarInteraccion("", false);
        }
    }
}
