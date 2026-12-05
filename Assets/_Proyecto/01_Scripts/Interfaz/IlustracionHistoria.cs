// =====================================================================
// IlustracionHistoria.cs
// Proyecto: Inti y Killa
// Descripción: Convierte la historia en un cuento ilustrado. Cada página
//              tiene su "escena": qué paisaje se ve, dónde están Inti y Killa
//              y cuánto tapa la luna al sol. Al cambiar de página, todo se
//              mueve suave hacia la nueva escena; los personajes respiran o
//              caminan, y en el viaje los paisajes de los mundos van pasando.
// Uso: lo crea el generador de la Intro y del Final; PantallaHistoria le
//      avisa cuando cambia de página.
// =====================================================================

using UnityEngine;
using UnityEngine.UI;

public class IlustracionHistoria : MonoBehaviour
{
    // Cómo se ve una página. fondo: 1 a 6 = un mundo; 0 = pasan los mundos 1 a 5.
    [System.Serializable]
    public class EscenaDeHistoria
    {
        public int fondo = 1;
        public Vector2 posicionInti = new Vector2(-260f, -20f);
        public Vector2 posicionKilla = new Vector2(260f, -20f);
        public float escalaPersonajes = 1f;
        public float eclipse = 0f;
        public float oscuridad = 0f;
        public bool caminan = false;
    }

    [SerializeField] private Image fondo;
    [SerializeField] private Image oscuridad;
    [SerializeField] private RectTransform sol;
    [SerializeField] private RectTransform luna;
    [SerializeField] private RectTransform inti;
    [SerializeField] private RectTransform killa;
    [SerializeField] private Sprite[] fondosMundos;
    [SerializeField] private EscenaDeHistoria[] escenas;
    [SerializeField] private float velocidadCambio = 2.5f;

    private const float segundosPorPaisaje = 1.6f;

    private EscenaDeHistoria actual;
    private Vector2 posicionInti;
    private Vector2 posicionKilla;
    private float escala = 1f;
    private float eclipse = 0f;
    private float oscuro = 0f;
    private Vector2 tamanoInti;
    private Vector2 tamanoKilla;
    private Vector2 posicionSol;
    private float tiempoPaisaje = 0f;
    private int paisajeDelViaje = 1;

    public void Configurar(Image nuevoFondo, Image nuevaOscuridad, RectTransform nuevoSol, RectTransform nuevaLuna, RectTransform nuevoInti, RectTransform nuevaKilla, Sprite[] nuevosFondos, EscenaDeHistoria[] nuevasEscenas)
    {
        fondo = nuevoFondo;
        oscuridad = nuevaOscuridad;
        sol = nuevoSol;
        luna = nuevaLuna;
        inti = nuevoInti;
        killa = nuevaKilla;
        fondosMundos = nuevosFondos;
        escenas = nuevasEscenas;
    }

    private void Awake()
    {
        tamanoInti = inti.sizeDelta;
        tamanoKilla = killa.sizeDelta;
        posicionSol = sol.anchoredPosition;
        if (escenas != null && escenas.Length > 0)
        {
            // La primera escena empieza ya armada (sin deslizarse desde otro lado).
            actual = escenas[0];
            posicionInti = actual.posicionInti;
            posicionKilla = actual.posicionKilla;
            escala = actual.escalaPersonajes;
            eclipse = actual.eclipse;
            oscuro = actual.oscuridad;
            PonerFondo(actual.fondo);
        }
    }

    // Lo llama PantallaHistoria al mostrar cada página.
    public void MostrarEscena(int numeroPagina)
    {
        if (escenas == null || escenas.Length == 0)
        {
            return;
        }
        int indice = Mathf.Clamp(numeroPagina, 0, escenas.Length - 1);
        actual = escenas[indice];
        if (actual.fondo > 0)
        {
            PonerFondo(actual.fondo);
        }
        else
        {
            paisajeDelViaje = 1;
            tiempoPaisaje = 0f;
            PonerFondo(paisajeDelViaje);
        }
    }

    private void PonerFondo(int numeroMundo)
    {
        if (fondosMundos == null || numeroMundo < 1 || numeroMundo > fondosMundos.Length)
        {
            return;
        }
        fondo.sprite = fondosMundos[numeroMundo - 1];
    }

    private void Update()
    {
        if (actual == null)
        {
            return;
        }
        float paso = Mathf.Clamp01(velocidadCambio * Time.unscaledDeltaTime);
        posicionInti = Vector2.Lerp(posicionInti, actual.posicionInti, paso);
        posicionKilla = Vector2.Lerp(posicionKilla, actual.posicionKilla, paso);
        escala = Mathf.Lerp(escala, actual.escalaPersonajes, paso);
        eclipse = Mathf.Lerp(eclipse, actual.eclipse, paso);
        oscuro = Mathf.Lerp(oscuro, actual.oscuridad, paso);

        // Respiran quietos o dan pasitos si están de viaje.
        float t = Time.unscaledTime;
        float alturaPaso = 4f;
        float velocidadPaso = 2f;
        if (actual.caminan == true)
        {
            alturaPaso = 14f;
            velocidadPaso = 7f;
        }
        inti.anchoredPosition = posicionInti + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * velocidadPaso)) * alturaPaso);
        killa.anchoredPosition = posicionKilla + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * velocidadPaso + 1.3f)) * alturaPaso);
        inti.sizeDelta = tamanoInti * escala;
        killa.sizeDelta = tamanoKilla * escala;

        // La luna llega desde la derecha y tapa al sol según cuánto eclipse haya.
        luna.anchoredPosition = posicionSol + new Vector2((1f - eclipse) * 420f, (1f - eclipse) * 60f);
        oscuridad.color = new Color(0.03f, 0.02f, 0.08f, oscuro);

        // En el viaje, los paisajes de los mundos van pasando.
        if (actual.fondo == 0)
        {
            tiempoPaisaje = tiempoPaisaje + Time.unscaledDeltaTime;
            if (tiempoPaisaje >= segundosPorPaisaje)
            {
                tiempoPaisaje = 0f;
                paisajeDelViaje = paisajeDelViaje + 1;
                if (paisajeDelViaje > 5)
                {
                    paisajeDelViaje = 1;
                }
                PonerFondo(paisajeDelViaje);
            }
        }
    }
}
