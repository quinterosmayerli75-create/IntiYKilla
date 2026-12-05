// =====================================================================
// GloboDeDialogo.cs
// Proyecto: Inti y Killa
// Descripción: Dibuja un globo de historieta sobre la cabeza de Inti o de
//              Killa, con su nombre y lo que dicen. Lo usa el tutorial de
//              cada nivel para explicar las mecánicas nuevas.
// Uso: lo crea TutorialDelNivel en el mismo objeto.
// =====================================================================

using UnityEngine;

public class GloboDeDialogo : MonoBehaviour
{
    private const float altoReferencia = 1080f;
    private const float anchoGlobo = 440f;

    private ControladorJugador quienHabla;
    private string texto = "";
    private float tiempoRestante = 0f;
    private float tiempoTotal = 1f;

    public void Mostrar(ControladorJugador nuevoQuienHabla, string nuevoTexto, float segundos)
    {
        quienHabla = nuevoQuienHabla;
        texto = nuevoTexto;
        tiempoRestante = segundos;
        tiempoTotal = segundos;
    }

    public void Ocultar()
    {
        tiempoRestante = 0f;
    }

    public bool EstaMostrando
    {
        get { return tiempoRestante > 0f; }
    }

    private void Update()
    {
        if (tiempoRestante > 0f)
        {
            tiempoRestante = tiempoRestante - Time.deltaTime;
        }
    }

    private void OnGUI()
    {
        if (tiempoRestante <= 0f || quienHabla == null || Camera.main == null)
        {
            return;
        }

        float escala = Screen.height / altoReferencia;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(escala, escala, 1f));
        float anchoVirtual = Screen.width / escala;

        // Punto sobre la cabeza del personaje, pasado a coordenadas de la pantalla.
        Bounds cuerpo = quienHabla.LimitesCuerpo;
        Vector3 cabeza = new Vector3(cuerpo.center.x, cuerpo.max.y + 0.25f, 0f);
        Vector3 enPantalla = Camera.main.WorldToScreenPoint(cabeza);
        float puntaX = enPantalla.x / escala;
        float puntaY = altoReferencia - enPantalla.y / escala;

        Color colorDelPersonaje = EstiloVisual.colorInti;
        if (quienHabla.NombreJugador == "Killa")
        {
            colorDelPersonaje = EstiloVisual.colorKilla;
        }

        GUIStyle estiloNombre = EstiloVisual.CrearEstilo(true, 26, colorDelPersonaje, TextAnchor.UpperLeft);
        GUIStyle estiloTexto = EstiloVisual.CrearEstilo(false, 24, new Color(0.18f, 0.1f, 0.22f), TextAnchor.UpperLeft);
        estiloTexto.wordWrap = true;
        float altoTexto = estiloTexto.CalcHeight(new GUIContent(texto), anchoGlobo - 36f);
        float altoGlobo = altoTexto + 86f;

        // El globo aparece y desaparece suave, y se queda dentro de la pantalla.
        float aparicion = Mathf.Clamp01(Mathf.Min(tiempoTotal - tiempoRestante, tiempoRestante) / 0.25f);
        float x = Mathf.Clamp(puntaX - anchoGlobo / 2f, 16f, anchoVirtual - anchoGlobo - 16f);
        float y = Mathf.Clamp(puntaY - altoGlobo - 26f, 16f, altoReferencia - altoGlobo - 60f);
        Rect globo = new Rect(x, y, anchoGlobo, altoGlobo);

        Color anterior = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, aparicion);
        // Piquito que apunta a la cabeza (un cuadrado girado 45 grados).
        Matrix4x4 matrizGuardada = GUI.matrix;
        Vector2 pivote = new Vector2(Mathf.Clamp(puntaX, x + 30f, x + anchoGlobo - 30f), globo.yMax);
        GUIUtility.RotateAroundPivot(45f, pivote * escala);
        GUI.DrawTexture(new Rect(pivote.x - 14f, pivote.y - 14f, 28f, 28f), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.98f, 0.93f, aparicion), 0f, 4f);
        GUI.matrix = matrizGuardada;

        EstiloVisual.DibujarPanel(globo, new Color(1f, 0.98f, 0.93f, aparicion), new Color(colorDelPersonaje.r, colorDelPersonaje.g, colorDelPersonaje.b, aparicion), 18f);
        GUI.Label(new Rect(globo.x + 18f, globo.y + 10f, anchoGlobo - 36f, 32f), quienHabla.NombreJugador, estiloNombre);
        GUI.Label(new Rect(globo.x + 18f, globo.y + 42f, anchoGlobo - 36f, altoTexto + 4f), texto, estiloTexto);
        GUIStyle estiloAyuda = EstiloVisual.CrearEstilo(false, 18, new Color(0.45f, 0.35f, 0.5f), TextAnchor.MiddleRight);
        GUI.Label(new Rect(globo.x + 18f, globo.yMax - 30f, anchoGlobo - 36f, 24f), "Enter: seguir     H: repetir", estiloAyuda);
        GUI.color = anterior;
    }
}
