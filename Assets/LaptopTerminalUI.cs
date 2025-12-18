using UnityEngine;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class LaptopTerminalUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text consoleLog;           // Consola multi-line
    public TMP_InputField inputField;     // Input del jugador
    public Button submitButton;           // Botón opcional
    public TMP_Text hintsText;            // Hint opcional
    public ScrollRect scrollRect;         // Scroll de la consola

    [Header("Command processor")]
    public TerminalCommandProcessor processor;

    [Header("Behavior")]
    public bool autoFocusInput = true;
    public int maxLines = 50;             // Máximo de líneas en consola

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitClicked);

        if (inputField != null)
        {
            inputField.onSubmit.RemoveAllListeners();
            inputField.onSubmit.AddListener(OnInputSubmit);
        }

        UpdateHints();
    }

    private void OnDisable()
    {
        if (submitButton != null)
            submitButton.onClick.RemoveListener(OnSubmitClicked);

        if (inputField != null)
            inputField.onSubmit.RemoveAllListeners();
    }

    private void UpdateHints()
    {
        if (processor == null || hintsText == null) return;
        hintsText.text = "Sugerencia: escribe 'help' para ver comandos.";
    }

    public void OnSubmitClicked() => ProcessInput(inputField.text);
    public void OnInputSubmit(string text) => ProcessInput(text);

    private void ProcessInput(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            inputField.text = "";
            inputField.ActivateInputField();
            return;
        }

        string cmd = raw.Trim();
        AppendToLog("> " + cmd);

        if (processor != null)
            processor.ProcessCommand(cmd, AppendToLog);

        inputField.text = "";
        inputField.ActivateInputField();
    }

    public void AppendToLog(string text)
    {
        if (consoleLog == null) return;

        // Limitar líneas
        string[] lines = consoleLog.text.Split('\n');
        if (lines.Length >= maxLines)
        {
            consoleLog.text = string.Join("\n", lines, lines.Length - maxLines + 1, maxLines - 1);
        }

        consoleLog.text += text + "\n";

        // Scroll automático
        if (scrollRect != null)
            Canvas.ForceUpdateCanvases(); // fuerza actualización
            scrollRect.verticalNormalizedPosition = 0f; // abajo siempre
    }

    // ----------------------------
    // Abrir / cerrar terminal
    // ----------------------------
    public void OpenTerminal()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (inputField != null && autoFocusInput)
            inputField.ActivateInputField();
    }

    public void CloseTerminal()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
