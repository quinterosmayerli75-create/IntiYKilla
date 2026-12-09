// =====================================================================
// EstiloVisual.cs
// Proyecto: Inti y Killa
// Descripción: Guarda el "estilo" de la interfaz para que todas las
//              pantallas se vean iguales: las dos tipografías del juego
//              (Lilita One para títulos y Varela Round para textos), las
//              caritas de Inti y Killa, la gema y un corazón dibujado.
//              También tiene ayudas para dibujar paneles redondeados y
//              textos con borde en las pantallas hechas con OnGUI.
// Uso: el generador pone uno en cada escena; solo el primero sobrevive
//      entre escenas (igual que el GestorSonido).
// =====================================================================

using UnityEngine;

public class EstiloVisual : MonoBehaviour
{
    [SerializeField] private Font fuenteTitulo;
    [SerializeField] private Font fuenteTexto;
    [SerializeField] private Sprite caraInti;
    [SerializeField] private Sprite caraKilla;
    [SerializeField] private Sprite gema;

    private static EstiloVisual instancia;
    private static Texture2D texturaCorazon;

    // Colores de la paleta del juego (los mismos del menú: atardecer andino).
    public static readonly Color colorPanel = new Color(0.16f, 0.09f, 0.24f, 0.82f);
    public static readonly Color colorBordePanel = new Color(1f, 0.78f, 0.45f, 0.9f);
    public static readonly Color colorTextoClaro = new Color(1f, 0.96f, 0.88f);
    public static readonly Color colorDorado = new Color(1f, 0.82f, 0.36f);
    public static readonly Color colorInti = new Color(1f, 0.55f, 0.18f);
    public static readonly Color colorKilla = new Color(0.35f, 0.72f, 1f);

    public void Configurar(Font nuevaFuenteTitulo, Font nuevaFuenteTexto, Sprite nuevaCaraInti, Sprite nuevaCaraKilla, Sprite nuevaGema)
    {
        fuenteTitulo = nuevaFuenteTitulo;
        fuenteTexto = nuevaFuenteTexto;
        caraInti = nuevaCaraInti;
        caraKilla = nuevaCaraKilla;
        gema = nuevaGema;
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    // ----- Datos que usan las pantallas -----

    public static Font FuenteTitulo
    {
        get
        {
            if (instancia == null)
            {
                return null;
            }
            return instancia.fuenteTitulo;
        }
    }

    public static Font FuenteTexto
    {
        get
        {
            if (instancia == null)
            {
                return null;
            }
            return instancia.fuenteTexto;
        }
    }

    public static Sprite CaraDe(string nombreJugador)
    {
        if (instancia == null)
        {
            return null;
        }
        if (nombreJugador == "Killa")
        {
            return instancia.caraKilla;
        }
        return instancia.caraInti;
    }

    public static Sprite Gema
    {
        get
        {
            if (instancia == null)
            {
                return null;
            }
            return instancia.gema;
        }
    }

    // ----- Ayudas para dibujar con OnGUI -----

    // Pone la tipografía de textos en todos los estilos de OnGUI de esta pantalla.
    public static void AplicarFuenteAlSkin()
    {
        if (FuenteTexto != null)
        {
            GUI.skin.font = FuenteTexto;
        }
    }

    public static GUIStyle CrearEstilo(bool esTitulo, int tamano, Color color, TextAnchor alineacion)
    {
        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.font = esTitulo ? FuenteTitulo : FuenteTexto;
        estilo.fontSize = tamano;
        estilo.normal.textColor = color;
        estilo.alignment = alineacion;
        estilo.wordWrap = false;
        estilo.richText = false;
        return estilo;
    }

    // Panel con esquinas redondeadas y un borde fino.
    public static void DibujarPanel(Rect zona, Color relleno, Color borde, float radio)
    {
        // Respeta la transparencia general (GUI.color), por ejemplo cuando el
        // panel se aclara para no tapar una puerta.
        relleno = relleno * GUI.color;
        borde = borde * GUI.color;
        GUI.DrawTexture(zona, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, relleno, 0f, radio);
        if (borde.a > 0f)
        {
            GUI.DrawTexture(zona, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, borde, 3f, radio);
        }
    }

    // Texto con un borde oscuro alrededor: se lee sobre cualquier fondo.
    public static void DibujarTextoConBorde(Rect zona, string texto, GUIStyle estilo, Color colorBorde)
    {
        Color colorOriginal = estilo.normal.textColor;
        estilo.normal.textColor = colorBorde;
        float grosor = Mathf.Max(2f, estilo.fontSize / 16f);
        for (int indice = 0; indice < 8; indice++)
        {
            float angulo = indice * Mathf.PI / 4f;
            Rect desplazada = new Rect(zona.x + Mathf.Cos(angulo) * grosor, zona.y + Mathf.Sin(angulo) * grosor, zona.width, zona.height);
            GUI.Label(desplazada, texto, estilo);
        }
        estilo.normal.textColor = colorOriginal;
        GUI.Label(zona, texto, estilo);
    }

    public static void DibujarSprite(Rect zona, Sprite sprite, Color tinte)
    {
        if (sprite == null)
        {
            return;
        }
        Texture2D textura = sprite.texture;
        Rect recorte = sprite.textureRect;
        Rect coordenadas = new Rect(recorte.x / textura.width, recorte.y / textura.height, recorte.width / textura.width, recorte.height / textura.height);
        Color anterior = GUI.color;
        GUI.color = tinte * anterior;
        GUI.DrawTextureWithTexCoords(zona, textura, coordenadas, true);
        GUI.color = anterior;
    }

    // Corazón dibujado por código (lleno o vacío).
    public static void DibujarCorazon(Rect zona, bool lleno)
    {
        if (texturaCorazon == null)
        {
            texturaCorazon = CrearTexturaCorazon(64);
        }
        Color anterior = GUI.color;
        if (lleno == true)
        {
            GUI.color = new Color(1f, 0.3f, 0.38f) * anterior;
        }
        else
        {
            GUI.color = new Color(0.35f, 0.25f, 0.4f, 0.9f) * anterior;
        }
        GUI.DrawTexture(zona, texturaCorazon, ScaleMode.ScaleToFit, true);
        GUI.color = anterior;
    }

    // Un corazón es la unión de dos círculos y un triángulo: se pinta cada píxel
    // que cae dentro de alguna de esas tres figuras.
    private static Texture2D CrearTexturaCorazon(int tamano)
    {
        Texture2D textura = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Bilinear;
        Color[] pixeles = new Color[tamano * tamano];
        for (int y = 0; y < tamano; y++)
        {
            for (int x = 0; x < tamano; x++)
            {
                float px = (x + 0.5f) / tamano;
                float py = (y + 0.5f) / tamano;
                bool circuloIzquierdo = (px - 0.3f) * (px - 0.3f) + (py - 0.66f) * (py - 0.66f) < 0.0576f;
                bool circuloDerecho = (px - 0.7f) * (px - 0.7f) + (py - 0.66f) * (py - 0.66f) < 0.0576f;
                bool triangulo = py < 0.68f && py > 0.08f + Mathf.Abs(px - 0.5f) * 1.22f;
                bool dentro = circuloIzquierdo || circuloDerecho || triangulo;
                pixeles[y * tamano + x] = dentro ? Color.white : new Color(1f, 1f, 1f, 0f);
            }
        }
        textura.SetPixels(pixeles);
        textura.Apply();
        return textura;
    }
}
