using System;
using UnityEngine;

[Serializable]
public class RequiredCommand
{
    public string command;
    [TextArea(1, 3)]
    public string successMessage;
}

public class TerminalCommandProcessor : MonoBehaviour
{
    [Header("Secuencia de comandos")]
    public RequiredCommand[] requiredSequence = new RequiredCommand[]
    {
        new RequiredCommand { command = "scan", successMessage = "Scan completo: subsistemas OK." },
        new RequiredCommand { command = "decrypt", successMessage = "Acertijo completado. Listo para desbloquear." },
        new RequiredCommand { command = "unlock", successMessage = "Puertos remotos desbloqueados." },
        new RequiredCommand { command = "run", successMessage = "Secuencia de salida iniciada." }
    };

    [Header("Mensajes alternativos")]
    public string unknownCommandMsg = "Comando desconocido. Intente 'help'.";
    public string alreadyCompletedMsg = "Secuencia ya completada.";

    [Header("Referencias")]
    public LaptopDoorController doorTrigger;
    public HUDController hud; // ✅ Referencia directa al HUD

    // Flags de progreso interno de la terminal
    private bool scanDone = false;
    private bool decryptDone = false;
    private bool unlockDone = false;
    private bool runDone = false;

    // Mini puzzle
    private bool puzzleStarted = false;
    private bool puzzleCompleted = false;
    private int correctAnswer;

    public void ProcessCommand(string rawCommand, Action<string> callbackAppender)
    {
        if (callbackAppender == null) callbackAppender = s => Debug.Log(s);
        string cmd = rawCommand.Trim().ToLowerInvariant();

        // --- Comando help ---
        if (cmd == "help")
        {
            callbackAppender("Comandos disponibles: help, scan, decrypt, unlock, run, status");
            return;
        }

        // --- Comando status ---
        if (cmd == "status")
        {
            callbackAppender($"Estado de la secuencia: scan[{scanDone}], decrypt[{decryptDone}], unlock[{unlockDone}], run[{runDone}]");
            if (puzzleStarted && !puzzleCompleted)
                callbackAppender("Hint: resuelve el acertijo numérico de 'decrypt'.");
            return;
        }

        // --- Si ya se completó todo ---
        if (scanDone && decryptDone && unlockDone && runDone)
        {
            callbackAppender(alreadyCompletedMsg);
            return;
        }

        // --- Resolver puzzle ---
        if (puzzleStarted && !puzzleCompleted && int.TryParse(cmd, out int answer))
        {
            if (answer == correctAnswer)
            {
                puzzleCompleted = true;
                decryptDone = true;
                callbackAppender("¡Acertaste el código!");

                var decryptCmd = Array.Find(requiredSequence, c => c.command == "decrypt");
                if (decryptCmd != null)
                    callbackAppender(decryptCmd.successMessage);

                ShowNextStep(callbackAppender);
            }
            else
            {
                callbackAppender("Código incorrecto, intenta de nuevo.");
            }
            return;
        }

        // --- Procesar comandos principales ---
        switch (cmd)
        {
            case "scan":
                if (!scanDone)
                {
                    scanDone = true;
                    var scanCmd = Array.Find(requiredSequence, c => c.command == "scan");
                    if (scanCmd != null)
                        callbackAppender(scanCmd.successMessage);
                    ShowNextStep(callbackAppender);
                }
                else callbackAppender("'scan' ya completado.");
                break;

            case "decrypt":
                if (!scanDone)
                {
                    callbackAppender("Primero ejecuta 'scan'.");
                    return;
                }
                if (!puzzleStarted)
                {
                    puzzleStarted = true;
                    GeneratePuzzle(callbackAppender);
                    return;
                }
                if (!puzzleCompleted)
                {
                    callbackAppender("Aún no has resuelto el acertijo. Ingresa el número correcto.");
                    return;
                }
                if (!decryptDone)
                {
                    decryptDone = true;
                    var decryptCmd = Array.Find(requiredSequence, c => c.command == "decrypt");
                    if (decryptCmd != null)
                        callbackAppender(decryptCmd.successMessage);
                    ShowNextStep(callbackAppender);
                }
                else callbackAppender("'decrypt' ya completado.");
                break;

            case "unlock":
                if (!decryptDone)
                {
                    callbackAppender("Debes completar 'decrypt' antes de desbloquear.");
                    return;
                }
                if (!unlockDone)
                {
                    unlockDone = true;
                    var unlockCmd = Array.Find(requiredSequence, c => c.command == "unlock");
                    if (unlockCmd != null)
                        callbackAppender(unlockCmd.successMessage);
                    ShowNextStep(callbackAppender);
                }
                else callbackAppender("'unlock' ya completado.");
                break;

            case "run":
                if (!unlockDone)
                {
                    callbackAppender("Debes ejecutar 'unlock' antes de 'run'.");
                    return;
                }

                if (!runDone)
                {
                    runDone = true;
                    var runCmd = Array.Find(requiredSequence, c => c.command == "run");
                    if (runCmd != null)
                        callbackAppender(runCmd.successMessage);

                    TriggerDoorOpen(callbackAppender);

                    // 🟩 Actualizar progreso global del HUD
                    GameProgressManager.IncrementarProgreso(hud);

                    // 🟦 Cambiar objetivo principal al completar el último reto
                    if (hud != null)
                    {
                        hud.SetObjetivo(">Objetivo actualizado: la salida está desbloqueada.");
                    }
                }
                else callbackAppender("'run' ya completado.");
                break;

            default:
                callbackAppender(unknownCommandMsg);
                break;
        }
    }

    private void ShowNextStep(Action<string> callbackAppender)
    {
        if (scanDone && decryptDone && unlockDone && runDone)
            return;

        if (!scanDone)
            callbackAppender("Siguiente paso: 'scan'.");
        else if (!decryptDone)
            callbackAppender("Siguiente paso: 'decrypt'.");
        else if (!unlockDone)
            callbackAppender("Siguiente paso: 'unlock'.");
        else if (!runDone)
            callbackAppender("Siguiente paso: 'run'.");
    }

    private void GeneratePuzzle(Action<string> callbackAppender)
    {
        System.Random rnd = new System.Random();
        int a = rnd.Next(1, 10);
        int b = rnd.Next(1, 10);
        int c = rnd.Next(1, 10);
        correctAnswer = a + b + c;

        callbackAppender("Acertijo numérico iniciado:");
        callbackAppender($"Suma los siguientes números: {a}, {b}, {c}");
        callbackAppender("Escribe la suma correcta como comando.");
    }

    private void TriggerDoorOpen(Action<string> callbackAppender)
    {
        if (doorTrigger != null)
        {
            doorTrigger.canOpen = true;
            callbackAppender("Puerta desbloqueada por la terminal. Presiona Esc para salir.");
        }
        else
        {
            callbackAppender("Secuencia completada (puerta no asignada).");
        }
    }
}
