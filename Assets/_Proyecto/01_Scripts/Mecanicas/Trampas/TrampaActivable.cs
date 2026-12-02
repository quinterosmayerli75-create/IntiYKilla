// =====================================================================
// TrampaActivable.cs
// Proyecto: Inti y Killa
// Descripción: Trampa que puede dispararse sola o por orden de otra pieza
//              (GemaTrampa, BotonEnganoso). Cada trampa concreta decide qué
//              hace en AlActivarse.
// =====================================================================

using UnityEngine;

public abstract class TrampaActivable : TrampaBase
{
    [Header("Disparo")]
    // Desactivado: la trampa espera a que otra pieza la active.
    [SerializeField] private bool seActivaSola = true;

    private bool yaActivada = false;

    protected bool SeActivaSola
    {
        get { return seActivaSola; }
    }

    protected bool YaActivada
    {
        get { return yaActivada; }
    }

    public void ConfigurarDisparo(bool nuevoSeActivaSola)
    {
        seActivaSola = nuevoSeActivaSola;
    }

    public void Activar(ControladorJugador causante)
    {
        if (yaActivada == true)
        {
            return;
        }

        yaActivada = true;
        GestorSonido.Reproducir(SonidoDeActivacion);
        AlActivarse(causante);
    }

    // Las trampas que vuelven a su lugar llaman a esto para poder dispararse otra vez.
    protected void Rearmar()
    {
        yaActivada = false;
    }

    // Sonido al dispararse. Por defecto, el "wah wah" de la trampa que se ríe;
    // las trampas que caen o tiemblan lo cambian por uno más adecuado.
    protected virtual Sonido SonidoDeActivacion
    {
        get { return Sonido.Trampa; }
    }

    protected abstract void AlActivarse(ControladorJugador causante);
}
