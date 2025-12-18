using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshProUGUI objetivoText;
    public TextMeshProUGUI progresoText;
    public TextMeshProUGUI interaccionText;
    public TextMeshProUGUI dialogoText;

    [Header("Paneles de UI")]
    public GameObject panelInteraccion;  // Panel contenedor de Interacción
    public GameObject panelDialogo;      // Panel contenedor de Diálogo
    public GameObject panelObjetivo;     // Panel contenedor de Objetivo (este es el que falta para ocultarlo)

    private void Start()
    {
        // Asegúrate de que los paneles estén ocultos al iniciar la escena
        panelInteraccion.SetActive(false);
        panelDialogo.SetActive(false);
        interaccionText.gameObject.SetActive(false);
        dialogoText.gameObject.SetActive(false);
        panelObjetivo.SetActive(true);  // Asegúrate de que el panel objetivo está visible por defecto
    }

    // --- Métodos de actualización ---
    public void SetObjetivo(string texto)
    {
        if (objetivoText != null)
            objetivoText.text = texto;
    }

    public void SetProgreso(int actual, int total)
    {
        if (progresoText != null)
            progresoText.text = $"Progreso: {actual}/{total}";
    }

    public void MostrarInteraccion(string texto, bool mostrar)
    {
        if (interaccionText != null)
            interaccionText.text = texto;

        if (panelInteraccion != null)
            panelInteraccion.SetActive(mostrar);

        if (interaccionText != null)
            interaccionText.gameObject.SetActive(mostrar);
    }

    public void MostrarDialogo(string texto, float duracion = 3f)
    {
        StopAllCoroutines();  // Detener coroutines anteriores
        if (dialogoText != null)
            dialogoText.text = texto;

        if (panelDialogo != null)
            panelDialogo.SetActive(true);

        if (dialogoText != null)
            dialogoText.gameObject.SetActive(true);

        StartCoroutine(EsconderDialogo(duracion));
    }

    private System.Collections.IEnumerator EsconderDialogo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);

        if (dialogoText != null)
            dialogoText.gameObject.SetActive(false);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);
    }

    // --- Nuevo método para ocultar/mostrar el objetivo ---
    public void MostrarObjetivo(bool mostrar)
    {
        if (panelObjetivo != null)
            panelObjetivo.SetActive(mostrar); // Desactiva o activa el panel completo

        if (objetivoText != null)
            objetivoText.gameObject.SetActive(mostrar); // Desactiva o activa el texto del objetivo
    }
}
