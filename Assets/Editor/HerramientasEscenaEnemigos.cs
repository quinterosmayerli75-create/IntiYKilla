// =====================================================================
// HerramientasEscenaEnemigos.cs
// Proyecto: Inti y Killa
// Descripción: Pone los dibujos de 03_Sprites/Enemigos a los enemigos. Las
//              imágenes se crean con Herramientas/dibujar_enemigos.js. Si una
//              falta, el enemigo se queda con su forma de color de respaldo.
// =====================================================================

using UnityEngine;

public static partial class HerramientasEscena
{
    private const string carpetaSpritesEnemigos = "Assets/_Proyecto/03_Sprites/Enemigos";

    // Devuelve la animación para poder ajustar su ritmo, o null si falta la imagen.
    private static AnimacionEnemigo PonerDibujoDeEnemigo(GameObject enemigo, string nombreImagen, float anchoEnElMundo, bool apoyadoEnElSuelo)
    {
        Sprite posturaUno = CargarImagenArte(carpetaSpritesEnemigos, nombreImagen + "_1");
        if (posturaUno == null)
        {
            return null;
        }

        // No todos tienen segunda postura (una roca no se mueve sola).
        Sprite posturaDos = null;
        if (System.IO.File.Exists(carpetaSpritesEnemigos + "/" + nombreImagen + "_2.png") == true)
        {
            posturaDos = CargarImagenArte(carpetaSpritesEnemigos, nombreImagen + "_2");
        }

        // Blanco = la imagen con sus colores propios. El enemigo después lo cambia
        // para avisar (rojo) o cuando está aturdido (gris).
        enemigo.GetComponent<SpriteRenderer>().color = Color.white;

        AnimacionEnemigo animacion = enemigo.AddComponent<AnimacionEnemigo>();
        animacion.Configurar(posturaUno, posturaDos, anchoEnElMundo, apoyadoEnElSuelo);
        return animacion;
    }

    private static void PonerRitmo(AnimacionEnemigo animacion, float segundosUno, float segundosDos)
    {
        if (animacion != null)
        {
            animacion.ConfigurarRitmo(segundosUno, segundosDos);
        }
    }

    // Los que lanzan cosas cambian de postura solo cuando van a lanzar.
    private static void CambiarPosturaAlAvisar(AnimacionEnemigo animacion)
    {
        if (animacion != null)
        {
            animacion.UsarPosturaDosSoloAlAvisar();
        }
    }
}
