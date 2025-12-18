using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject pausePanel;
    public GameObject levelCompletePanel;

    [Header("HUD y jugador")]
    public GameObject hudCanvas;
    public GameObject player;

    [Header("Botones Menú Inicio")]
    public Button startButton;

    [Header("Botones Menú Pausa")]
    public Button resumeButton;
    public Button restartPauseButton;

    [Header("Botones Menú Final")]
    public Button restartFinalButton;
    public Button exitToStartButton;

    [HideInInspector]
    public bool inLaptop = false; // Bloquea pausa si estamos en la laptop

    private bool gamePaused = false;

    private void Start()
    {
        // Agregar listeners de los botones
        startButton.onClick.AddListener(PlayGame);

        resumeButton.onClick.AddListener(ResumeGame);
        restartPauseButton.onClick.AddListener(RestartGame);

        restartFinalButton.onClick.AddListener(RestartGame);
        exitToStartButton.onClick.AddListener(ReturnToStartMenu);

        // Mostrar solo menú inicio
        startPanel.SetActive(true);
        pausePanel.SetActive(false);
        levelCompletePanel.SetActive(false);

        hudCanvas.SetActive(false);
        player.SetActive(false);

        gamePaused = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (inLaptop) return; // No abrir pausa si estamos en la laptop

            // Solo toggle de pausa si estamos en el juego y no en menú inicio o final
            if (!startPanel.activeSelf && !levelCompletePanel.activeSelf)
            {
                if (gamePaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }
    }

    // =========================== MENÚ INICIO ===========================
    public void PlayGame()
    {
        startPanel.SetActive(false);
        hudCanvas.SetActive(true);
        player.SetActive(true);

        gamePaused = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // =========================== PAUSA ===========================
    public void PauseGame()
    {
        pausePanel.SetActive(true);
        hudCanvas.SetActive(false);
        player.SetActive(false);

        gamePaused = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        hudCanvas.SetActive(true);
        player.SetActive(true);

        gamePaused = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // =========================== NIVEL COMPLETO ===========================
    public void ShowLevelComplete()
    {
        levelCompletePanel.SetActive(true);
        hudCanvas.SetActive(false);
        player.SetActive(false);

        gamePaused = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void ReturnToStartMenu()
    {
        // Reiniciar escena y volver al menú de inicio
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // =========================== UTIL ===========================
    public void EnterLaptop() => inLaptop = true;
    public void ExitLaptop() => inLaptop = false;
}
