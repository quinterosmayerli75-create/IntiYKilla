// =====================================================================
// HerramientasEscenaSonido.cs
// Proyecto: Inti y Killa
// Descripción: Pone el GestorSonido en cada escena que se genera, con los
//              efectos, las 5 notas del charango y la música de cada mundo.
//              Los archivos .wav los crea Herramientas/generar_sonidos.js.
// =====================================================================

using UnityEditor;
using UnityEngine;

public static partial class HerramientasEscena
{
    private const string carpetaEfectos = "Assets/_Proyecto/Audio/Efectos/";
    private const string carpetaMusica = "Assets/_Proyecto/Audio/Musica/";

    private static AudioClip CargarSonido(string ruta)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        if (clip == null)
        {
            Debug.LogWarning("Inti y Killa: falta el sonido " + ruta + " (correr Herramientas/generar_sonidos.js).");
        }
        return clip;
    }

    public static GestorSonido CrearGestorSonido()
    {
        // Los efectos van en el mismo orden que la lista "Sonido".
        string[] nombresEfectos = System.Enum.GetNames(typeof(Sonido));
        AudioClip[] efectos = new AudioClip[nombresEfectos.Length];
        for (int indice = 0; indice < nombresEfectos.Length; indice++)
        {
            efectos[indice] = CargarSonido(carpetaEfectos + nombresEfectos[indice] + ".wav");
        }

        AudioClip[] notas = new AudioClip[5];
        for (int indice = 0; indice < notas.Length; indice++)
        {
            notas[indice] = CargarSonido(carpetaEfectos + "Nota" + indice + ".wav");
        }

        AudioClip[] musicaMundos = new AudioClip[6];
        for (int indice = 0; indice < musicaMundos.Length; indice++)
        {
            musicaMundos[indice] = CargarSonido(carpetaMusica + "MusicaMundo" + (indice + 1) + ".wav");
        }
        AudioClip musicaMenu = CargarSonido(carpetaMusica + "MusicaMenu.wav");

        GameObject objeto = new GameObject("GestorSonido");
        GestorSonido gestor = objeto.AddComponent<GestorSonido>();
        gestor.Configurar(efectos, notas, musicaMenu, musicaMundos);
        return gestor;
    }
}
