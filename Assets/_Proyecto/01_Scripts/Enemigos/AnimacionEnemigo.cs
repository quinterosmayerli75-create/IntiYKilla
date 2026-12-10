// =====================================================================
// AnimacionEnemigo.cs
// Proyecto: Inti y Killa
// Descripción: Le pone dibujo animado a un enemigo sin tocar su física. Cada
//              enemigo tiene una o dos posturas (por ejemplo, alas arriba y
//              alas abajo) que se alternan. Además mira hacia donde camina y,
//              si está parado, respira.
// Cómo funciona: el SpriteRenderer original queda invisible, pero el script
//              del enemigo lo sigue usando (color de aviso, gris al aturdirse,
//              aparecer y desaparecer). Aquí se copia todo eso a un dibujo
//              hijo, que puede ser más grande que el cuerpo que hace daño.
// Uso: lo agrega el generador de escenas (HerramientasEscenaEnemigos).
// =====================================================================

using UnityEngine;

[DefaultExecutionOrder(100)] // después del enemigo: copia sus cambios de este cuadro
[RequireComponent(typeof(SpriteRenderer))]
public class AnimacionEnemigo : MonoBehaviour
{
    [Header("Posturas")]
    [SerializeField] private Sprite posturaUno;
    [SerializeField] private Sprite posturaDos;
    [SerializeField] private float segundosPosturaUno = 0.15f;
    [SerializeField] private float segundosPosturaDos = 0.15f;
    // Para los que lanzan cosas: la postura dos solo aparece cuando avisan.
    [SerializeField] private bool posturaDosSoloAlAvisar = false;

    [Header("Tamaño")]
    [SerializeField] private float anchoEnElMundo = 1f;
    // Los que pisan el suelo crecen hacia arriba; los que vuelan, desde el centro.
    [SerializeField] private bool apoyadoEnElSuelo = false;

    private SpriteRenderer original;
    private SpriteRenderer copia;
    private EnemigoBase enemigo;
    private ControladorJugador[] jugadores;
    private Color colorInicial;
    private float altoOriginal;
    private float tiempoDePostura = 0f;
    private bool muestraPosturaDos = false;
    private float haciaDonde = 1f;
    private float posicionDeReferencia;

    public void Configurar(Sprite nuevaPosturaUno, Sprite nuevaPosturaDos, float nuevoAncho, bool nuevoApoyado)
    {
        posturaUno = nuevaPosturaUno;
        posturaDos = nuevaPosturaDos;
        anchoEnElMundo = nuevoAncho;
        apoyadoEnElSuelo = nuevoApoyado;
    }

    public void ConfigurarRitmo(float nuevosSegundosUno, float nuevosSegundosDos)
    {
        segundosPosturaUno = nuevosSegundosUno;
        segundosPosturaDos = nuevosSegundosDos;
    }

    public void UsarPosturaDosSoloAlAvisar()
    {
        posturaDosSoloAlAvisar = true;
    }

    private void Awake()
    {
        original = GetComponent<SpriteRenderer>();
        enemigo = GetComponent<EnemigoBase>();
        jugadores = FindObjectsByType<ControladorJugador>();
        colorInicial = original.color;
        altoOriginal = original.bounds.size.y;
        posicionDeReferencia = transform.position.x;

        GameObject objeto = new GameObject("Dibujo animado");
        objeto.transform.SetParent(transform, false);
        copia = objeto.AddComponent<SpriteRenderer>();
        copia.sprite = posturaUno;
        copia.sharedMaterial = original.sharedMaterial;
        copia.sortingLayerID = original.sortingLayerID;
        copia.sortingOrder = original.sortingOrder;

        // La original sigue "encendida" para el enemigo, pero no se dibuja.
        original.forceRenderingOff = true;

        // Se coloca desde el primer cuadro, aunque todavía no haya pasado tiempo.
        AcomodarDibujo(1f);
    }

    private void LateUpdate()
    {
        copia.color = original.color;
        copia.enabled = original.enabled;

        bool estaAturdido = enemigo != null && enemigo.EstaAturdido == true;
        if (estaAturdido == true)
        {
            // Aturdido no aletea ni respira: se nota que está fuera de combate.
            AcomodarDibujo(0.8f);
            return;
        }

        ElegirPostura();
        ElegirHaciaDondeMira();

        float respiracion = 1f;
        if (apoyadoEnElSuelo == true)
        {
            respiracion = 1f + Mathf.Sin(Time.time * 4f) * 0.03f;
        }
        AcomodarDibujo(respiracion);
    }

    private void ElegirPostura()
    {
        if (posturaDos == null)
        {
            return;
        }

        if (posturaDosSoloAlAvisar == true)
        {
            muestraPosturaDos = original.color != colorInicial;
        }
        else
        {
            tiempoDePostura = tiempoDePostura + Time.deltaTime;
            float duracion = segundosPosturaUno;
            if (muestraPosturaDos == true)
            {
                duracion = segundosPosturaDos;
            }
            if (tiempoDePostura >= duracion)
            {
                tiempoDePostura = 0f;
                muestraPosturaDos = !muestraPosturaDos;
            }
        }

        if (muestraPosturaDos == true)
        {
            copia.sprite = posturaDos;
        }
        else
        {
            copia.sprite = posturaUno;
        }
    }

    private void ElegirHaciaDondeMira()
    {
        if (posturaDosSoloAlAvisar == true)
        {
            MirarAlJugadorMasCercano();
            return;
        }

        // Solo cuenta si avanzó de verdad: así el temblor de los avisos no lo
        // hace girar de un lado a otro.
        float avance = transform.position.x - posicionDeReferencia;
        if (Mathf.Abs(avance) > 0.2f)
        {
            haciaDonde = Mathf.Sign(avance);
            posicionDeReferencia = transform.position.x;
        }
    }

    private void MirarAlJugadorMasCercano()
    {
        float menorDistancia = float.MaxValue;
        foreach (ControladorJugador jugador in jugadores)
        {
            if (jugador == null || jugador.EstaVivo == false)
            {
                continue;
            }
            float distancia = Vector2.Distance(jugador.transform.position, transform.position);
            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                haciaDonde = 1f;
                if (jugador.transform.position.x < transform.position.x)
                {
                    haciaDonde = -1f;
                }
            }
        }
    }

    // Calcula el tamaño sin importar cuánto esté estirado el objeto del enemigo.
    private void AcomodarDibujo(float estiramiento)
    {
        Vector3 escalaDelEnemigo = transform.localScale;
        Vector3 tamanoImagen = posturaUno.bounds.size;
        float escala = anchoEnElMundo / tamanoImagen.x;
        float altoEnElMundo = tamanoImagen.y * escala * estiramiento;

        copia.transform.localScale = new Vector3(haciaDonde * escala / escalaDelEnemigo.x, escala * estiramiento / escalaDelEnemigo.y, 1f);

        float altura = 0f;
        if (apoyadoEnElSuelo == true)
        {
            altura = (altoEnElMundo - altoOriginal) / 2f;
        }
        copia.transform.localPosition = new Vector3(0f, altura / escalaDelEnemigo.y, 0f);
    }
}
