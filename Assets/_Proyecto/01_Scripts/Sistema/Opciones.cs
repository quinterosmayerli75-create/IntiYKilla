// =====================================================================
// Opciones.cs
// Proyecto: Inti y Killa
// Descripción: Opciones del jugador guardadas con PlayerPrefs: volumen general,
//              volumen de la música, volumen de los efectos y pantalla
//              completa. Se aplican solas al abrir el juego.
// =====================================================================

using UnityEngine;

public static class Opciones
{
    private const string claveVolumen = "IntiYKilla_Volumen";
    private const string clavePantallaCompleta = "IntiYKilla_PantallaCompleta";
    private const string claveVolumenMusica = "IntiYKilla_VolumenMusica";
    private const string claveVolumenEfectos = "IntiYKilla_VolumenEfectos";

    // Se guardan en memoria para no leer PlayerPrefs en cada cuadro.
    private static float volumenMusicaGuardado = -1f;
    private static float volumenEfectosGuardado = -1f;

    public static float VolumenMusica
    {
        get
        {
            if (volumenMusicaGuardado < 0f)
            {
                volumenMusicaGuardado = PlayerPrefs.GetFloat(claveVolumenMusica, 0.6f);
            }
            return volumenMusicaGuardado;
        }
        set
        {
            volumenMusicaGuardado = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(claveVolumenMusica, volumenMusicaGuardado);
        }
    }

    public static float VolumenEfectos
    {
        get
        {
            if (volumenEfectosGuardado < 0f)
            {
                volumenEfectosGuardado = PlayerPrefs.GetFloat(claveVolumenEfectos, 0.9f);
            }
            return volumenEfectosGuardado;
        }
        set
        {
            volumenEfectosGuardado = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(claveVolumenEfectos, volumenEfectosGuardado);
        }
    }

    public static float Volumen
    {
        get { return PlayerPrefs.GetFloat(claveVolumen, 0.8f); }
        set
        {
            float volumenValido = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(claveVolumen, volumenValido);
            AudioListener.volume = volumenValido;
        }
    }

    public static bool PantallaCompleta
    {
        get { return PlayerPrefs.GetInt(clavePantallaCompleta, 0) == 1; }
        set
        {
            int valor = 0;
            if (value == true)
            {
                valor = 1;
            }
            PlayerPrefs.SetInt(clavePantallaCompleta, valor);
            Screen.fullScreen = value;
        }
    }

    public static void Guardar()
    {
        PlayerPrefs.Save();
    }

    // Unity llama a este método solo, una vez, al empezar el juego.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AplicarAlIniciar()
    {
        AudioListener.volume = Volumen;
    }
}
