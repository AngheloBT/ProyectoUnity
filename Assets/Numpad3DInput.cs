using UnityEngine;
using UnityEngine.InputSystem;

public class Numpad3DInput : MonoBehaviour
{
    public Camera numpadCamera;             // Cámara del numpad
    public NumpadButtons numpadButtons;     // Script que maneja el display y la puerta

    void Update()
    {
        // Detecta click izquierdo
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = numpadCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.CompareTag("NumpadButton"))
                {
                    // 🔊 Sonido de código correcto
                     AudioManager.Instance.PlaySound(AudioManager.Instance.click_numpad);

                    // Usa el nombre del botón como número
                    numpadButtons.PressNumber(hit.collider.name);
                }
            }
        }
    }
}
