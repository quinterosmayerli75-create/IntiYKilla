// =====================================================================
// ConstructorDelJuego.cs
// Proyecto: Inti y Killa
// Descripción: Arma el juego para Windows (un .exe que se abre sin Unity).
//              Usa las escenas de Build Settings, en el orden del juego.
//              Se usa desde el menú "Inti y Killa > Crear .exe para Windows"
//              o desde la línea de comandos (método ConstruirWindows).
// Resultado: Build/Windows/IntiYKilla.exe (la carpeta Build no se sube a Git).
// =====================================================================

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ConstructorDelJuego
{
    private const string carpetaSalida = "Build/Windows";
    private const string nombreEjecutable = "IntiYKilla.exe";

    [MenuItem("Inti y Killa/Crear .exe para Windows", false, 5)]
    public static void ConstruirWindows()
    {
        // Datos que se ven en Windows (nombre de la ventana y del juego).
        PlayerSettings.productName = "Inti y Killa";
        PlayerSettings.companyName = "Mayerli Quinteros Silva";
        // Ventana grande que se puede agrandar; F11 no hace falta: Alt+Enter alterna.
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;

        List<string> escenas = new List<string>();
        foreach (EditorBuildSettingsScene escena in EditorBuildSettings.scenes)
        {
            if (escena.enabled == true)
            {
                escenas.Add(escena.path);
            }
        }

        BuildPlayerOptions opciones = new BuildPlayerOptions();
        opciones.scenes = escenas.ToArray();
        opciones.locationPathName = carpetaSalida + "/" + nombreEjecutable;
        opciones.target = BuildTarget.StandaloneWindows64;
        opciones.options = BuildOptions.None;

        BuildReport reporte = BuildPipeline.BuildPlayer(opciones);
        BuildSummary resumen = reporte.summary;
        if (resumen.result == BuildResult.Succeeded)
        {
            Debug.Log("Inti y Killa: .exe creado en " + opciones.locationPathName + " (" + (resumen.totalSize / (1024 * 1024)) + " MB, " + escenas.Count + " escenas).");
        }
        else
        {
            Debug.LogError("Inti y Killa: no se pudo crear el .exe (" + resumen.result + ", " + resumen.totalErrors + " errores).");
            if (Application.isBatchMode == true)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
