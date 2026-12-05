// =====================================================================
// HerramientasEscenaEstilo.cs
// Proyecto: Inti y Killa
// Descripción: Pone el EstiloVisual en cada escena que se genera, con las
//              dos tipografías descargadas de Google Fonts (licencia OFL,
//              en Assets/_Proyecto/UI/Fuentes) y las imágenes del juego.
// =====================================================================

using UnityEditor;
using UnityEngine;

public static partial class HerramientasEscena
{
    public const string rutaFuenteTitulo = "Assets/_Proyecto/UI/Fuentes/LilitaOne-Regular.ttf";
    public const string rutaFuenteTexto = "Assets/_Proyecto/UI/Fuentes/VarelaRound-Regular.ttf";

    public static Font CargarFuenteTitulo()
    {
        return AssetDatabase.LoadAssetAtPath<Font>(rutaFuenteTitulo);
    }

    public static Font CargarFuenteTexto()
    {
        return AssetDatabase.LoadAssetAtPath<Font>(rutaFuenteTexto);
    }

    public static EstiloVisual CrearEstiloVisual()
    {
        GameObject objeto = new GameObject("EstiloVisual");
        EstiloVisual estilo = objeto.AddComponent<EstiloVisual>();
        estilo.Configurar(CargarFuenteTitulo(), CargarFuenteTexto(), imagenInti, imagenKilla, imagenGema);
        return estilo;
    }

    // Globos de diálogo que explican lo nuevo del nivel (ver TutorialDelNivel).
    public static TutorialDelNivel CrearTutorial(string[] quienes, string[] textos)
    {
        GameObject objeto = new GameObject("Tutorial del nivel");
        objeto.AddComponent<GloboDeDialogo>();
        TutorialDelNivel tutorial = objeto.AddComponent<TutorialDelNivel>();
        tutorial.Configurar(quienes, textos);
        return tutorial;
    }
}
