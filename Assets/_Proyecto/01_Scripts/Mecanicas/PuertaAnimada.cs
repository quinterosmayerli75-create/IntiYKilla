// =====================================================================
// PuertaAnimada.cs
// Proyecto: Inti y Killa
// Descripción: Abre la puerta de salida cuando llega su dueño y lo hace entrar:
//              1. Llega el personaje con el elemento de la puerta: la hoja gira
//                 sobre su bisagra y se ve el interior iluminado.
//              2. Si se queda quieto, entra y espera ahí a su compañero. Si se
//                 mueve, vuelve a salir: todavía puede ir a ayudar.
//              3. Cuando los dos llegaron (nivel ganado), caminan hacia el
//                 fondo, desaparecen y la puerta se cierra detrás.
//              Es solo visual: quién gana lo siguen decidiendo PuertaSalida y
//              GestorNivel.
// Uso: en el mismo objeto que PuertaSalida. Las imágenes _Hoja y _Interior se
//      crean con Herramientas/separar_puertas.js.
// =====================================================================

using UnityEngine;

[RequireComponent(typeof(PuertaSalida))]
[RequireComponent(typeof(SpriteRenderer))]
public class PuertaAnimada : MonoBehaviour
{
    [Header("Piezas (con el mismo lienzo que la puerta)")]
    [SerializeField] private Sprite imagenHoja;
    [SerializeField] private Sprite imagenInterior;
    // Medidas en unidades de la imagen, desde su centro.
    [SerializeField] private float bisagraX;
    [SerializeField] private Vector2 umbral;

    [Header("Movimiento")]
    [SerializeField] private float segundosEnAbrir = 0.35f;
    // Ancho de la hoja cuando está abierta del todo (se la ve casi de canto).
    [SerializeField] private float anchoDeHojaAbierta = 0.16f;

    private PuertaSalida puerta;
    private SpriteRenderer marco;
    private SpriteRenderer hoja;
    private SpriteRenderer interior;
    private float apertura = 0f;

    public float Apertura
    {
        get { return apertura; }
    }

    public void Configurar(Sprite nuevaHoja, Sprite nuevoInterior, float nuevaBisagraX, Vector2 nuevoUmbral)
    {
        imagenHoja = nuevaHoja;
        imagenInterior = nuevoInterior;
        bisagraX = nuevaBisagraX;
        umbral = nuevoUmbral;
    }

    private void Awake()
    {
        puerta = GetComponent<PuertaSalida>();
        marco = GetComponent<SpriteRenderer>();

        // El interior tapa la hoja pintada en la imagen, y la hoja suelta va
        // encima: cerrada se ve igual que la imagen original.
        interior = CrearPieza("Interior", imagenInterior, marco.sortingOrder + 1);
        hoja = CrearPieza("Hoja", imagenHoja, marco.sortingOrder + 2);
        AcomodarHoja();
    }

    private SpriteRenderer CrearPieza(string nombre, Sprite imagen, int orden)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);
        SpriteRenderer pieza = objeto.AddComponent<SpriteRenderer>();
        pieza.sprite = imagen;
        pieza.sharedMaterial = marco.sharedMaterial;
        pieza.sortingLayerID = marco.sortingLayerID;
        pieza.sortingOrder = orden;
        return pieza;
    }

    private void Update()
    {
        ControladorJugador ocupante = puerta.Ocupante;
        bool nivelGanado = GestorNivel.Instancia != null && GestorNivel.Instancia.NivelTerminado == true;
        bool debeAbrirse = ocupante != null;

        if (ocupante != null)
        {
            AnimacionPersonaje animacion = ocupante.GetComponent<AnimacionPersonaje>();
            if (animacion != null)
            {
                // Primero se abre la puerta; recién entonces puede pasar.
                if (apertura > 0.6f || animacion.YaCruzoLaPuerta == true)
                {
                    Vector3 lugar = transform.TransformPoint(new Vector3(umbral.x, umbral.y, 0f));
                    animacion.EntrarEnPuerta(lugar, nivelGanado);
                }
                if (animacion.YaCruzoLaPuerta == true)
                {
                    debeAbrirse = false;
                }
            }
        }

        float meta = 0f;
        if (debeAbrirse == true)
        {
            meta = 1f;
        }
        apertura = Mathf.MoveTowards(apertura, meta, Time.deltaTime / segundosEnAbrir);
        AcomodarHoja();
    }

    // Achicar el ancho sin mover el lado de la bisagra parece un giro en 3D.
    private void AcomodarHoja()
    {
        float giro = Mathf.SmoothStep(0f, 1f, apertura);
        float ancho = Mathf.Lerp(1f, anchoDeHojaAbierta, giro);
        hoja.transform.localScale = new Vector3(ancho, 1f, 1f);
        hoja.transform.localPosition = new Vector3(bisagraX * (1f - ancho), 0f, 0f);

        // De canto recibe menos luz.
        float brillo = Mathf.Lerp(1f, 0.6f, giro);
        Color color = marco.color;
        hoja.color = new Color(color.r * brillo, color.g * brillo, color.b * brillo, color.a);
        interior.color = color;
        hoja.enabled = marco.enabled;
        interior.enabled = marco.enabled;
    }
}
