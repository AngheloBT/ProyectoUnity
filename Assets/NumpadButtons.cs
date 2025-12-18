using UnityEngine;
using TMPro;
using System.Collections;

public class NumpadButtons : MonoBehaviour
{
    public TMP_Text displayText;
    public Animator doorAnimator;
    public int codeLength = 4;
    public NumpadInteraction interaction;

    [Header("Puerta")]
    public GameObject doorTriggerObject; // referencia al cubo que tiene DoorTrigger

    [Header("HUD y progreso")]
    public HUDController hud; // ✅ Referencia al HUD (arrástralo desde el Canvas)

    [Header("Tiempo de mensaje correcto")]
    public float correctMessageDelay = 1.5f; // tiempo que se muestra "Correcto" antes de cerrar el numpad

    private string enteredCode = "";
    private string correctCode = "";

    public void SetCorrectCode(string code)
    {
        correctCode = code.Trim();
        Debug.Log("[Numpad] Código correcto configurado: " + correctCode);
    }

    public void PressNumber(string number)
    {
        if (interaction == null)
        {
            Debug.LogWarning("[Numpad] Interaction es null");
            return;
        }
        if (!interaction.IsNumpadActive())
        {
            Debug.Log("[Numpad] Numpad no activo, ignorando input");
            return;
        }

        if (enteredCode.Length < codeLength)
        {
            enteredCode += number;
            displayText.text = enteredCode;
            Debug.Log("[Numpad] Número presionado: " + number + ", código actual: " + enteredCode);

            if (enteredCode.Length >= codeLength)
                CheckCode();
        }
    }

    private void CheckCode()
    {
        if (enteredCode == correctCode)
        {
            // 🔊 Sonido de código correcto
            AudioManager.Instance.PlaySound(AudioManager.Instance.codigo_confirmado);
            
            displayText.text = "Correcto";
            Debug.Log("[Numpad] Código ingresado correctamente: " + enteredCode);

            // 🔓 Desbloquear puerta
            if (doorTriggerObject != null)
            {
                DoorTrigger door = doorTriggerObject.GetComponent<DoorTrigger>();
                if (door != null)
                {
                    door.canOpen = true;
                    Debug.Log("[Numpad] Puerta desbloqueada");

                    // ✅ Solo aquí se actualiza el progreso, al ingresar el código correcto
                    GameProgressManager.IncrementarProgreso(hud);
                }
                else
                {
                    Debug.LogWarning("[Numpad] DoorTrigger no encontrado en el objeto asignado");
                }
            }
            else
            {
                Debug.LogWarning("[Numpad] doorTriggerObject no asignado");
            }

            // Cierra el numpad después del delay
            if (interaction != null)
                StartCoroutine(CloseNumpadDelayed());
        }
        else
        {
            // 🔊 Sonido de código incorrecto
            AudioManager.Instance.PlaySound(AudioManager.Instance.codigo_incorrecto);

            displayText.text = "Incorrecto";
            Debug.Log("[Numpad] Código incorrecto: " + enteredCode);
            Invoke(nameof(ClearDisplay), 1.5f);
        }

        enteredCode = "";
    }

    private IEnumerator CloseNumpadDelayed()
    {
        yield return new WaitForSeconds(correctMessageDelay);
        if (interaction != null)
            interaction.NotifyCodeEntered();
    }

    private void ClearDisplay()
    {
        displayText.text = "";
    }
}
