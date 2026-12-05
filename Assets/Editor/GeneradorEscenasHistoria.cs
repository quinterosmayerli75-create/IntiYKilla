// =====================================================================
// GeneradorEscenasHistoria.cs
// Proyecto: Inti y Killa
// Descripción: Escenas Intro (antes del menú) y Final (después del Guardián):
//              un paisaje oscurecido y la historia contada en páginas.
//              Es otra parte de GeneradorEscenas.
// =====================================================================

using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class GeneradorEscenas
{
    private static string GenerarIntro()
    {
        string[] paginas = new string[]
        {
            "Inti y Killa son hermanos. Él lleva el fuego del Sol; ella, el agua de la Luna.",
            "Viajaban juntos por Bolivia cuando un eclipse oscureció el cielo... y se perdieron lejos de casa.",
            "Para volver a la Isla del Sol deberán cruzar el salar, las minas, los Yungas, el trópico y Aiquile.",
            "Solo podrán llegar si se ayudan: lo que a uno lo salva, al otro lo puede destruir.",
            "Un consejo antes de empezar: no confíes en nada... ni en tu compañero."
        };
        // Una escena dibujada por página: juntos en el salar, el eclipse los separa,
        // el viaje por los mundos, juntos otra vez y el consejo final.
        IlustracionHistoria.EscenaDeHistoria[] escenas = new IlustracionHistoria.EscenaDeHistoria[]
        {
            Escena(1, -230f, 230f, -30f, 1f, 0f, 0f, false),
            Escena(1, -640f, 640f, -70f, 0.75f, 1f, 0.55f, false),
            Escena(0, -130f, 130f, -40f, 0.9f, 0.3f, 0.12f, true),
            Escena(5, -110f, 110f, -30f, 1.1f, 0.55f, 0.2f, false),
            Escena(6, -300f, 300f, -20f, 1.2f, 1f, 0.38f, false)
        };
        // Se llega a la historia desde "Jugar": al terminarla se eligen los mundos.
        return GenerarPantallaHistoria(DatosJuego.escenaIntro, paginas, escenas, DatosJuego.escenaSeleccionMundo);
    }

    private static string GenerarFinal()
    {
        string[] paginas = new string[]
        {
            "El Guardián del Eclipse fue vencido, y el sol volvió a salir sobre el lago Titicaca.",
            "Después de cruzar toda Bolivia, los dos hermanos por fin llegaron a casa. Ninguno lo habría logrado solo.",
            "Estrellas conseguidas: {estrellas}.",
            "Inti y Killa\nUn juego de Mayerli Quinteros Silva\n\n¡Gracias por jugar!"
        };
        // El sol vuelve, los hermanos llegan a casa y se despiden juntos.
        IlustracionHistoria.EscenaDeHistoria[] escenas = new IlustracionHistoria.EscenaDeHistoria[]
        {
            Escena(6, -330f, 330f, -30f, 1f, 0f, 0.1f, false),
            Escena(6, -110f, 110f, -30f, 1.2f, 0f, 0f, false),
            Escena(1, -180f, 180f, -30f, 1f, 0f, 0f, false),
            Escena(6, -150f, 150f, -30f, 1.1f, 0f, 0f, false)
        };
        return GenerarPantallaHistoria(DatosJuego.escenaFinal, paginas, escenas, DatosJuego.escenaMenuPrincipal);
    }

    private static IlustracionHistoria.EscenaDeHistoria Escena(int fondo, float xInti, float xKilla, float y, float escala, float eclipse, float oscuridad, bool caminan)
    {
        IlustracionHistoria.EscenaDeHistoria escena = new IlustracionHistoria.EscenaDeHistoria();
        escena.fondo = fondo;
        escena.posicionInti = new Vector2(xInti, y);
        escena.posicionKilla = new Vector2(xKilla, y);
        escena.escalaPersonajes = escala;
        escena.eclipse = eclipse;
        escena.oscuridad = oscuridad;
        escena.caminan = caminan;
        return escena;
    }

    // Cuento ilustrado: paisaje del mundo, sol y luna, los dos hermanos grandes
    // y el texto en un recuadro redondeado abajo.
    private static string GenerarPantallaHistoria(string nombreEscena, string[] paginas, IlustracionHistoria.EscenaDeHistoria[] escenas, string escenaSiguiente)
    {
        Scene escena = CrearEscenaVacia();
        HerramientasEscena.CrearCamara(Color.black);
        Transform canvas = HerramientasEscena.CrearCanvas();

        Image fondo = HerramientasInterfaz.CrearImagen(canvas, "Fondo", HerramientasInterfaz.ObtenerImagenFondo(1), Color.white, Vector2.zero, Vector2.zero);
        AspectRatioFitter ajuste = fondo.gameObject.AddComponent<AspectRatioFitter>();
        ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        ajuste.aspectRatio = 16f / 9f;

        // El sol con su corona, y la luna que lo tapa durante el eclipse.
        Vector2 posicionSol = new Vector2(330f, 300f);
        HerramientasInterfaz.CrearImagen(canvas, "Corona", HerramientasEscena.spriteResplandor, new Color(1f, 0.82f, 0.5f, 0.9f), posicionSol, new Vector2(520f, 520f));
        Image sol = HerramientasInterfaz.CrearImagen(canvas, "Sol", HerramientasEscena.spriteDisco, new Color(1f, 0.72f, 0.25f), posicionSol, new Vector2(190f, 190f));
        Image luna = HerramientasInterfaz.CrearImagen(canvas, "Luna", HerramientasEscena.spriteDisco, new Color(0.14f, 0.09f, 0.26f), posicionSol, new Vector2(195f, 195f));

        // Capa que oscurece el paisaje (el eclipse) sin tapar a los personajes.
        Image oscuridad = HerramientasInterfaz.CrearImagen(canvas, "Oscuridad", null, new Color(0f, 0f, 0f, 0f), Vector2.zero, new Vector2(1920f, 1080f));

        // Inti y Killa, grandes, cada uno con el brillo de su elemento.
        RectTransform inti = CrearPersonajeDeCuento(canvas, "Inti", HerramientasEscena.imagenInti, new Color(1f, 0.55f, 0.2f, 0.75f));
        RectTransform killa = CrearPersonajeDeCuento(canvas, "Killa", HerramientasEscena.imagenKilla, new Color(0.55f, 0.4f, 1f, 0.75f));

        // Recuadro del texto, redondeado y con borde dorado.
        Image borde = HerramientasInterfaz.CrearImagen(canvas, "Borde del texto", GeneradorArteMenus.ObtenerRedondeado(), new Color(1f, 0.78f, 0.45f, 0.95f), new Vector2(0f, -360f), new Vector2(1520f, 270f));
        Image panel = HerramientasInterfaz.CrearImagen(canvas, "Panel", GeneradorArteMenus.ObtenerRedondeado(), new Color(0.16f, 0.09f, 0.24f, 0.93f), new Vector2(0f, -360f), new Vector2(1500f, 250f));
        Text textoPagina = HerramientasEscena.CrearTexto(panel.transform, "Texto", "", 44, Vector2.zero, new Vector2(1400f, 220f), new Color(1f, 0.96f, 0.88f));
        textoPagina.horizontalOverflow = HorizontalWrapMode.Wrap;
        textoPagina.raycastTarget = false;

        Text textoAyuda = HerramientasEscena.CrearTexto(canvas, "Ayuda", "", 26, new Vector2(0f, -510f), new Vector2(1600f, 40f), new Color(1f, 1f, 1f, 0.85f));
        textoAyuda.raycastTarget = false;

        Sprite[] fondos = new Sprite[6];
        for (int numeroMundo = 1; numeroMundo <= 6; numeroMundo++)
        {
            fondos[numeroMundo - 1] = HerramientasInterfaz.ObtenerImagenFondo(numeroMundo);
        }

        GameObject objeto = new GameObject("Historia");
        IlustracionHistoria ilustracion = objeto.AddComponent<IlustracionHistoria>();
        ilustracion.Configurar(fondo, oscuridad, sol.rectTransform, luna.rectTransform, inti, killa, fondos, escenas);
        PantallaHistoria historia = objeto.AddComponent<PantallaHistoria>();
        historia.Configurar(textoPagina, textoAyuda, paginas, escenaSiguiente);
        historia.ConfigurarIlustracion(ilustracion);

        string ruta = RutaEscena(nombreEscena);
        EditorSceneManager.SaveScene(escena, ruta);
        return ruta;
    }

    // Un personaje dibujado en la interfaz, con un brillo suave detrás.
    private static RectTransform CrearPersonajeDeCuento(Transform canvas, string nombre, Sprite imagen, Color colorBrillo)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform));
        objeto.transform.SetParent(canvas, false);
        RectTransform rectangulo = objeto.GetComponent<RectTransform>();
        rectangulo.sizeDelta = new Vector2(250f, 360f);

        Image brillo = HerramientasInterfaz.CrearImagen(objeto.transform, "Brillo", HerramientasEscena.spriteResplandor, colorBrillo, Vector2.zero, new Vector2(420f, 420f));
        brillo.rectTransform.anchorMin = Vector2.zero;
        brillo.rectTransform.anchorMax = Vector2.one;
        brillo.rectTransform.sizeDelta = new Vector2(170f, 60f);

        Image dibujo = HerramientasInterfaz.CrearImagen(objeto.transform, "Dibujo", imagen, Color.white, Vector2.zero, Vector2.zero);
        dibujo.preserveAspect = true;
        dibujo.rectTransform.anchorMin = Vector2.zero;
        dibujo.rectTransform.anchorMax = Vector2.one;
        dibujo.rectTransform.sizeDelta = Vector2.zero;
        return rectangulo;
    }
}
