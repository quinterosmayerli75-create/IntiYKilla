// =====================================================================
// AnimacionPersonaje.cs
// Proyecto: Inti y Killa
// Descripción: Le da vida al dibujo de Inti y de Killa. El dibujo está
//              separado en cuerpo y piernas: las piernas giran desde la
//              cadera (escondida bajo la falda) y el cuerpo se deforma
//              (técnica de "estirar y aplastar" de los dibujos animados):
//              - Quieto:   respira.
//              - Caminar:  mueve las piernas, se inclina y levanta polvo.
//              - Saltar:   se estira hacia arriba; al caer se afina.
//              - Aterrizar: se aplasta y rebota, con una nubecita de polvo.
//              - Golpe:    tiembla.   - Liana: se balancea.
//              - Puerta:   entra, espera adentro y al ganar camina al fondo.
//              - Ganar:    salta de alegría (si no hay puerta animada).
//              Todo se apoya en los PIES, para que nunca se despegue del piso.
// Cómo funciona: la imagen original queda invisible (pero el controlador le
//              sigue cambiando color, giro y parpadeo) y se dibuja una copia
//              hija que es la que se anima. Así la física no cambia nada.
// =====================================================================

using UnityEngine;

[DefaultExecutionOrder(100)] // después del controlador: copia sus cambios de este cuadro
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(ControladorJugador))]
public class AnimacionPersonaje : MonoBehaviour
{
    [SerializeField] private float velocidadDePasos = 13f;
    [SerializeField] private float suavizado = 16f;

    [Header("Piezas del dibujo (todas con el mismo lienzo)")]
    [SerializeField] private Sprite piezaCuerpo;
    [SerializeField] private Sprite piezaPierna;
    // Punto desde donde gira la pierna, en unidades de la imagen.
    [SerializeField] private Vector2 cadera;
    // Cuánto se corre la pierna de atrás para que se vean las dos.
    [SerializeField] private Vector2 separacionPiernaDeAtras = new Vector2(0.26f, 0.05f);

    private ControladorJugador controlador;
    private Rigidbody2D cuerpo;
    private SpriteRenderer original;
    private SpriteRenderer copia;
    private Transform dibujo;
    private SpriteRenderer piernaDeAdelante;
    private SpriteRenderer piernaDeAtras;
    private float giroAdelante = 0f;
    private float giroAtras = 0f;
    private float colgarActual = 0f;

    // Punto de apoyo (los pies), medido en la imagen.
    private Vector3 pies;
    private float altoImagen;

    private float anchoActual = 1f;
    private float altoActual = 1f;
    private float anguloActual = 0f;
    private float fasePaso = 0f;
    private float tiempoAterrizando = 0f;
    private bool estabaEnSuelo = true;
    private float velocidadDeCaida = 0f;

    // Entrada en la puerta: 0 = afuera, 1 = parado en el umbral, 2 = ya cruzó.
    private const float segundosHastaElUmbral = 0.4f;
    private const float segundosHastaElFondo = 0.7f;
    private float entrada = 0f;
    private Vector3 lugarDeLaPuerta;
    private bool puertaDisponible = false;
    private bool debeCruzar = false;
    private AuraElemento aura;

    public bool YaCruzoLaPuerta
    {
        get { return entrada >= 2f; }
    }

    // PuertaAnimada lo llama en cada cuadro mientras la puerta está abierta para él.
    // Si deja de llamarlo (se alejó o cambió de elemento), vuelve a salir solo.
    public void EntrarEnPuerta(Vector3 lugar, bool cruzar)
    {
        lugarDeLaPuerta = lugar;
        puertaDisponible = true;
        debeCruzar = cruzar;
    }

    private static Sprite spritePolvo;

    // Lo llama el generador de escenas con las piezas ya recortadas.
    public void ConfigurarPiezas(Sprite nuevoCuerpo, Sprite nuevaPierna, Vector2 nuevaCadera)
    {
        piezaCuerpo = nuevoCuerpo;
        piezaPierna = nuevaPierna;
        cadera = nuevaCadera;
    }

    private void Awake()
    {
        controlador = GetComponent<ControladorJugador>();
        cuerpo = GetComponent<Rigidbody2D>();
        original = GetComponent<SpriteRenderer>();
        aura = GetComponent<AuraElemento>();

        GameObject objeto = new GameObject("Dibujo animado");
        dibujo = objeto.transform;
        dibujo.SetParent(transform, false);
        copia = objeto.AddComponent<SpriteRenderer>();
        copia.sprite = original.sprite;
        copia.sharedMaterial = original.sharedMaterial;
        copia.sortingLayerID = original.sortingLayerID;
        copia.sortingOrder = original.sortingOrder;

        // Con las piezas recortadas, las piernas van detrás del cuerpo. Sin ellas
        // se anima la imagen entera.
        if (piezaCuerpo != null && piezaPierna != null)
        {
            copia.sprite = piezaCuerpo;
            copia.sortingOrder = original.sortingOrder + 2;
            piernaDeAdelante = CrearPierna("Pierna de adelante", original.sortingOrder + 1);
            piernaDeAtras = CrearPierna("Pierna de atrás", original.sortingOrder);
        }

        // La original sigue "encendida" para el controlador, pero no se dibuja.
        original.forceRenderingOff = true;

        Bounds limites = original.sprite.bounds;
        pies = new Vector3(limites.center.x, limites.min.y, 0f);
        altoImagen = limites.size.y;
    }

    private SpriteRenderer CrearPierna(string nombre, int orden)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(dibujo, false);
        SpriteRenderer pierna = objeto.AddComponent<SpriteRenderer>();
        pierna.sprite = piezaPierna;
        pierna.sharedMaterial = original.sharedMaterial;
        pierna.sortingLayerID = original.sortingLayerID;
        pierna.sortingOrder = orden;
        return pierna;
    }

    private void LateUpdate()
    {
        bool estaEntrando = ActualizarEntrada();
        // Al irse hacia el fondo se oscurece y se borra.
        float visible = Mathf.Clamp01((2f - entrada) / 0.7f);
        colorActual = original.color;
        colorActual = new Color(colorActual.r * visible, colorActual.g * visible, colorActual.b * visible, colorActual.a * visible);
        copia.color = colorActual;
        copia.enabled = original.enabled;

        float anchoMeta = 1f;
        float altoMeta = 1f;
        float anguloMeta = 0f;
        float altura = 0f;
        float temblor = 0f;
        // Giro de cada pierna: positivo hacia adelante, negativo hacia atrás.
        float metaAdelante = 0f;
        float metaAtras = 0f;
        // Cuánto asoman las piernas bajo la falda (en el aire cuelgan más).
        float metaColgar = 0f;

        Vector2 velocidad = cuerpo.linearVelocity;
        bool enSuelo = controlador.EstaEnElSuelo();
        bool camina = enSuelo == true && Mathf.Abs(velocidad.x) > 0.6f;
        // -1 si mira a la izquierda: las inclinaciones van hacia adelante.
        float haciaDonde = 1f;
        if (original.flipX == true)
        {
            haciaDonde = -1f;
        }

        DetectarAterrizaje(enSuelo, velocidad.y);

        if (controlador.EstaVivo == false)
        {
            // Vencido: se desinfla sobre sus pies.
            altoMeta = 0.72f;
            anchoMeta = 1.18f;
        }
        else if (estaEntrando == true)
        {
            // Da pasitos en el lugar mientras el dibujo avanza hacia la puerta.
            fasePaso = fasePaso + Time.deltaTime * velocidadDePasos;
            float pasito = Mathf.Sin(fasePaso);
            altura = Mathf.Abs(pasito) * 0.035f * altoImagen;
            metaAdelante = pasito * 30f;
            metaAtras = -pasito * 30f;
        }
        else if (GestorNivel.Instancia != null && GestorNivel.Instancia.NivelTerminado == true && entrada <= 0f)
        {
            // ¡Ganaron! Brinca de alegría.
            float brinco = Mathf.Abs(Mathf.Sin(Time.time * 6f));
            altura = brinco * 0.35f * altoImagen;
            altoMeta = 0.92f + brinco * 0.16f;
            anchoMeta = 2f - altoMeta;
            anguloMeta = Mathf.Sin(Time.time * 6f) * 8f;
            metaAdelante = -25f * brinco;
            metaAtras = 25f * brinco;
        }
        else if (controlador.EstaEnLiana == true)
        {
            // Colgado: se estira y se balancea.
            altoMeta = 1.08f;
            anchoMeta = 0.94f;
            anguloMeta = Mathf.Sin(Time.time * 3f) * 10f;
            metaAdelante = Mathf.Sin(Time.time * 3f - 0.8f) * 18f;
            metaAtras = Mathf.Sin(Time.time * 3f - 1.3f) * 18f;
            metaColgar = 0.16f;
        }
        else if (camina == true)
        {
            fasePaso = fasePaso + Time.deltaTime * velocidadDePasos * Mathf.Clamp(Mathf.Abs(velocidad.x) / 6f, 0.5f, 1.2f);
            float paso = Mathf.Sin(fasePaso);
            altura = Mathf.Abs(paso) * 0.035f * altoImagen;
            altoMeta = 1f - Mathf.Abs(Mathf.Cos(fasePaso)) * 0.06f;
            anchoMeta = 1f + Mathf.Abs(Mathf.Cos(fasePaso)) * 0.05f;
            anguloMeta = -6f * haciaDonde + paso * 2f;
            // Las piernas se alternan: cuando una va adelante, la otra va atrás.
            metaAdelante = paso * 38f;
            metaAtras = -paso * 38f;
            metaColgar = Mathf.Abs(paso) * 0.1f;
            LevantarPolvoAlCaminar(paso);
        }
        else if (enSuelo == false)
        {
            if (velocidad.y > 1f)
            {
                altoMeta = 1.16f;
                anchoMeta = 0.88f;
                anguloMeta = -4f * haciaDonde;
                metaAdelante = -24f;
                metaAtras = 20f;
                metaColgar = 0.16f;
            }
            else
            {
                altoMeta = 1.08f;
                anchoMeta = 0.94f;
                anguloMeta = 4f * haciaDonde;
                metaAdelante = 16f;
                metaAtras = -14f;
                metaColgar = 0.16f;
            }
        }
        else
        {
            // Quieto: respira.
            float respiro = Mathf.Sin(Time.time * 2.6f);
            altoMeta = 1f + respiro * 0.025f;
            anchoMeta = 1f - respiro * 0.018f;
        }

        // Aplastón al aterrizar: rápido y con un pequeño rebote.
        if (tiempoAterrizando > 0f)
        {
            tiempoAterrizando = tiempoAterrizando - Time.deltaTime;
            float fuerza = Mathf.Clamp01(tiempoAterrizando / 0.16f);
            float profundidad = Mathf.Lerp(0.12f, 0.26f, Mathf.InverseLerp(6f, 18f, velocidadDeCaida));
            altoMeta = altoMeta * (1f - profundidad * fuerza);
            anchoMeta = anchoMeta * (1f + profundidad * 0.8f * fuerza);
        }

        // Recién golpeado: tiembla.
        if (controlador.EstaVivo == true && controlador.EstaInvulnerable == true)
        {
            temblor = Mathf.Sin(Time.time * 70f) * 0.03f * altoImagen;
        }

        float mezcla = 1f - Mathf.Exp(-suavizado * Time.deltaTime);
        anchoActual = Mathf.Lerp(anchoActual, anchoMeta, mezcla);
        altoActual = Mathf.Lerp(altoActual, altoMeta, mezcla);
        anguloActual = Mathf.LerpAngle(anguloActual, anguloMeta, mezcla);

        // Las piernas responden más rápido que el cuerpo: si no, se verían flojas.
        float mezclaPiernas = 1f - Mathf.Exp(-30f * Time.deltaTime);
        giroAdelante = Mathf.Lerp(giroAdelante, metaAdelante, mezclaPiernas);
        giroAtras = Mathf.Lerp(giroAtras, metaAtras, mezclaPiernas);

        AplicarSobreLosPies(altura, temblor, haciaDonde);
        colgarActual = Mathf.Lerp(colgarActual, metaColgar, mezclaPiernas);
        Vector2 colgar = new Vector2(0f, -colgarActual);
        MoverPierna(piernaDeAdelante, giroAdelante, colgar, 1f);
        MoverPierna(piernaDeAtras, giroAtras, separacionPiernaDeAtras + colgar, 0.78f);
    }

    // Gira la pierna alrededor de la cadera y copia el color del personaje.
    private void MoverPierna(SpriteRenderer pierna, float giro, Vector2 separacion, float brillo)
    {
        if (pierna == null)
        {
            return;
        }
        Quaternion rotacion = Quaternion.Euler(0f, 0f, giro);
        Vector3 puntoDeGiro = new Vector3(cadera.x, cadera.y, 0f);
        pierna.transform.localRotation = rotacion;
        pierna.transform.localPosition = puntoDeGiro - rotacion * puntoDeGiro + new Vector3(separacion.x, separacion.y, 0f);
        Color color = colorActual;
        pierna.color = new Color(color.r * brillo, color.g * brillo, color.b * brillo, color.a);
        pierna.enabled = original.enabled;
    }

    // Escala y gira la copia dejando los pies en su lugar.
    // Para mirar a la izquierda se invierte el ancho: así se voltean todas las piezas.
    private void AplicarSobreLosPies(float altura, float temblor, float haciaDonde)
    {
        Vector3 escala = new Vector3(anchoActual * haciaDonde, altoActual, 1f);
        Quaternion giro = Quaternion.Euler(0f, 0f, anguloActual);
        Vector3 piesMovidos = giro * Vector3.Scale(pies, escala);
        dibujo.localScale = escala;
        dibujo.localRotation = giro;
        Vector3 posicion = pies - piesMovidos + new Vector3(temblor, altura, 0f);

        // En la puerta: se achica (está más lejos) y sus pies van al umbral.
        if (entrada > 0f)
        {
            float tamano = Mathf.Lerp(1f, 0.82f, Mathf.Clamp01(entrada));
            tamano = Mathf.Lerp(tamano, 0.6f, Mathf.Clamp01(entrada - 1f));
            dibujo.localScale = escala * tamano;
            Vector3 piesAfuera = transform.TransformPoint(pies);
            Vector3 recorrido = transform.InverseTransformVector(lugarDeLaPuerta - piesAfuera);
            recorrido.z = 0f;
            posicion = pies - piesMovidos * tamano + new Vector3(temblor, altura * tamano, 0f);
            posicion = posicion + recorrido * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(entrada));
        }
        dibujo.localPosition = posicion;
    }

    private void DetectarAterrizaje(bool enSuelo, float velocidadVertical)
    {
        if (enSuelo == false)
        {
            velocidadDeCaida = Mathf.Max(0f, -velocidadVertical);
        }
        else if (estabaEnSuelo == false && velocidadDeCaida > 4f)
        {
            tiempoAterrizando = 0.16f;
            LanzarPolvo(5, 1.6f);
        }
        estabaEnSuelo = enSuelo;
    }

    private Color colorActual = Color.white;

    // Avanza o retrocede la entrada. Devuelve true mientras está en camino.
    private bool ActualizarEntrada()
    {
        float meta = 0f;
        if (puertaDisponible == true && controlador.EstaVivo == true)
        {
            bool estaQuieto = controlador.EstaEnElSuelo() == true && Mathf.Abs(cuerpo.linearVelocity.x) < 0.6f;
            if (debeCruzar == true)
            {
                meta = 2f;
            }
            else if (estaQuieto == true)
            {
                meta = 1f;
            }
        }
        puertaDisponible = false;

        // Una vez que cruzó ya no vuelve: el nivel terminó.
        if (entrada >= 2f)
        {
            return false;
        }

        float duracion = segundosHastaElUmbral;
        if (entrada >= 1f && meta > 1f)
        {
            duracion = segundosHastaElFondo;
        }
        float anterior = entrada;
        entrada = Mathf.MoveTowards(entrada, meta, Time.deltaTime / duracion);

        if (aura != null)
        {
            aura.CambiarIntensidad(1f - 0.7f * Mathf.Clamp01(entrada));
        }

        // El resplandor no debe quedar flotando frente a la puerta cerrada.
        if (entrada > 1.4f && aura != null && aura.enabled == true)
        {
            aura.Ocultar();
        }
        return entrada > anterior;
    }

    private bool yaLevantoPolvoEnEstePaso = false;

    // Un poquito de polvo cada vez que un pie toca el piso.
    private void LevantarPolvoAlCaminar(float paso)
    {
        bool pisando = Mathf.Abs(paso) < 0.25f;
        if (pisando == true && yaLevantoPolvoEnEstePaso == false)
        {
            yaLevantoPolvoEnEstePaso = true;
            LanzarPolvo(1, 0.7f);
        }
        else if (pisando == false)
        {
            yaLevantoPolvoEnEstePaso = false;
        }
    }

    private void LanzarPolvo(int cantidad, float fuerza)
    {
        if (spritePolvo == null)
        {
            spritePolvo = CrearSpritePolvo();
        }
        Bounds cuerpoDelPersonaje = controlador.LimitesCuerpo;
        for (int indice = 0; indice < cantidad; indice++)
        {
            GameObject objeto = new GameObject("Polvo");
            float lado = Random.Range(-0.3f, 0.3f);
            objeto.transform.position = new Vector3(cuerpoDelPersonaje.center.x + lado, cuerpoDelPersonaje.min.y + 0.05f, 0f);
            SpriteRenderer dibujoPolvo = objeto.AddComponent<SpriteRenderer>();
            dibujoPolvo.sprite = spritePolvo;
            dibujoPolvo.sortingOrder = original.sortingOrder - 1;
            PolvoDelPiso polvo = objeto.AddComponent<PolvoDelPiso>();
            polvo.Iniciar(new Vector2(Mathf.Sign(lado) * Random.Range(0.4f, 1f) * fuerza, Random.Range(0.3f, 0.8f) * fuerza));
        }
    }

    // Círculo blanco suave, dibujado por código una sola vez.
    private static Sprite CrearSpritePolvo()
    {
        int tamano = 32;
        Texture2D textura = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        for (int y = 0; y < tamano; y++)
        {
            for (int x = 0; x < tamano; x++)
            {
                float distancia = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(tamano / 2f, tamano / 2f)) / (tamano / 2f);
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - distancia)));
            }
        }
        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, tamano, tamano), new Vector2(0.5f, 0.5f), tamano);
    }
}
