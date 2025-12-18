using UnityEngine;

public static class GameProgressManager
{
    private static int retosCompletados = 0;
    private const int totalRetos = 5;

    public static int RetosCompletados => retosCompletados;
    public static int TotalRetos => totalRetos;

    public static void IncrementarProgreso(HUDController hud)
    {
        retosCompletados = Mathf.Min(retosCompletados + 1, totalRetos);

        if (hud != null)
        {
            hud.SetProgreso(retosCompletados, totalRetos);
            hud.MostrarDialogo($"Reto {retosCompletados}/{totalRetos} completado.", 3f);
        }

        Debug.Log($"[Progreso] Reto {retosCompletados}/{totalRetos} completado.");
    }

    public static void ReiniciarProgreso()
    {
        retosCompletados = 0;
    }
}
