// =====================================================================
// ControladorJugador.cs
// Proyecto: Inti y Killa
// Descripción: Mueve a un personaje (Inti o Killa) con el teclado usando
//              el Input System nuevo. El MISMO script sirve para los dos
//              jugadores: solo cambian las teclas y el elemento en el
//              Inspector.
// Mecánicas: caminar, saltar, coyote time, buffer de salto, tecla de
//            habilidad (palancas), cambio de elemento (eclipse), morir.
// =====================================================================

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class ControladorJugador : MonoBehaviour
{
    [Header("Identidad del personaje")]
    [SerializeField] private string nombreJugador = "Inti";
    [SerializeField] private TipoElemento elemento = TipoElemento.Fuego;

    [Header("Teclas (Jugador 1 = WASD, Jugador 2 = flechas)")]
    [SerializeField] private Key teclaIzquierda = Key.A;
    [SerializeField] private Key teclaDerecha = Key.D;
    [SerializeField] private Key teclaSaltar = Key.W;
    [SerializeField] private Key teclaHabilidad = Key.S;

    [Header("Movimiento")]
    [SerializeField] private float velocidadMovimiento = 6f;
    [SerializeField] private float fuerzaSalto = 15f;

    [Header("Ayudas de salto (hacen que el control se sienta justo)")]
    // Coyote time: un instante extra para saltar después de salir del borde,
    // como el coyote de los dibujos que corre en el aire antes de caer.
    [SerializeField] private float tiempoCoyote = 0.1f;
    // Buffer: si presionas saltar un poquito antes de tocar el suelo, igual salta.
    [SerializeField] private float tiempoBufferSalto = 0.1f;

    [Header("Caída al vacío")]
    [SerializeField] private float alturaLimiteCaida = -12f;

    [Header("Dibujo")]
    // Activado: el personaje tiene su propia imagen y se ve con sus colores
    // reales. Solo se tiñe un poco cuando el eclipse le cambia el elemento.
    // Desactivado: es la forma de respaldo y se pinta entero del color del elemento.
    [SerializeField] private bool usarColoresDeLaImagen = false;
    // Qué tanto se tiñe la imagen después de un eclipse (0 = nada, 1 = todo).
    [SerializeField] private float intensidadTinteEclipse = 0.5f;

    [Header("Lianas")]
    // Parte del salto normal con que sale impulsado al soltarse.
    [SerializeField] private float fuerzaAlSoltarLiana = 0.85f;
    [SerializeField] private float segundosSinAgarrarLiana = 0.5f;

    private Liana lianaActual = null;
    private float distanciaEnLiana = 0f;
    private float esperaParaAgarrarLiana = 0f;

    public bool EstaEnLiana
    {
        get { return lianaActual != null; }
    }

    // Referencias a los componentes del mismo objeto.
    private Rigidbody2D cuerpoFisico;
    private BoxCollider2D colisionador;
    private SpriteRenderer dibujo;

    // Estado interno del personaje.
    private float direccionHorizontal = 0f;
    private float empujeExterno = 0f;
    private float contadorCoyote = 0f;
    private float contadorBufferSalto = 0f;
    private bool estaVivo = true;
    private bool puedeMoverse = true;

    // Salud: cada personaje aguanta DOS toques. El primero le quita un corazón,
    // lo hace saltar hacia arriba y lo deja parpadeando (sin recibir daño) un
    // momento, para que pueda salir del peligro. El segundo toque lo vence.
    private const int corazonesMaximos = 2;
    private const float segundosInvulnerable = 1.6f;
    private const float fuerzaDelGolpe = 11f;
    private int corazones = corazonesMaximos;
    private float invulnerableHasta = -10f;

    // Lo activa la ZonaControlesInvertidos: izquierda y derecha al revés.
    private bool controlesInvertidos = false;

    // Última trampa que engañó a este personaje, para el mensaje de muerte.
    private const float tiempoQueRecuerdaLaTrampa = 3f;
    private string mensajeDeTrampa = "";
    private float momentoDeLaTrampa = 0f;

    // Elemento con el que empezó el nivel; sirve para saber si el eclipse
    // le cambió los poderes (y así teñir la imagen como aviso).
    private TipoElemento elementoInicial = TipoElemento.Fuego;

    // Propiedades de solo lectura para que otros scripts consulten datos.
    public TipoElemento Elemento
    {
        get { return elemento; }
    }

    public string NombreJugador
    {
        get { return nombreJugador; }
    }

    public bool EstaVivo
    {
        get { return estaVivo; }
    }

    public int Corazones
    {
        get { return corazones; }
    }

    public int CorazonesMaximos
    {
        get { return corazonesMaximos; }
    }

    public bool EstaInvulnerable
    {
        get { return Time.time < invulnerableHasta; }
    }

    // Recupera un corazón (premio por juntar gemas). Devuelve si hacía falta.
    public bool RecuperarCorazon()
    {
        if (estaVivo == false || corazones >= corazonesMaximos)
        {
            return false;
        }
        corazones = corazones + 1;
        return true;
    }

    // Las trampas usan estos datos para saber dónde está y si va saltando.
    public Bounds LimitesCuerpo
    {
        get { return colisionador.bounds; }
    }

    public float DireccionHorizontal
    {
        get { return direccionHorizontal; }
    }

    public float VelocidadVertical
    {
        get { return cuerpoFisico.linearVelocity.y; }
    }

    private void Awake()
    {
        cuerpoFisico = GetComponent<Rigidbody2D>();
        colisionador = GetComponent<BoxCollider2D>();
        dibujo = GetComponent<SpriteRenderer>();

        // El personaje no debe girar como una pelota al chocar.
        cuerpoFisico.freezeRotation = true;
    }

    private void Start()
    {
        elementoInicial = elemento;
        ActualizarColorSegunElemento();
        AtravesarAlCompanero();
    }

    // Los personajes se atraviesan: así uno no empuja al otro ni lo saca de su lugar.
    private void AtravesarAlCompanero()
    {
        ControladorJugador[] jugadores = FindObjectsByType<ControladorJugador>();
        foreach (ControladorJugador otroJugador in jugadores)
        {
            if (otroJugador != this)
            {
                Physics2D.IgnoreCollision(colisionador, otroJugador.colisionador, true);
            }
        }
    }

    // Lo llama el generador de escenas cuando el personaje tiene imagen propia.
    public void ConfigurarColoresDeLaImagen(bool nuevoValor)
    {
        usarColoresDeLaImagen = nuevoValor;
    }

    // Permite configurar al personaje desde el generador de escenas.
    public void ConfigurarJugador(string nuevoNombre, TipoElemento nuevoElemento, Key nuevaIzquierda, Key nuevaDerecha, Key nuevoSalto, Key nuevaHabilidad)
    {
        nombreJugador = nuevoNombre;
        elemento = nuevoElemento;
        teclaIzquierda = nuevaIzquierda;
        teclaDerecha = nuevaDerecha;
        teclaSaltar = nuevoSalto;
        teclaHabilidad = nuevaHabilidad;
    }

    private void Update()
    {
        if (estaVivo == false || puedeMoverse == false)
        {
            direccionHorizontal = 0f;
            return;
        }

        LeerTeclado();
        esperaParaAgarrarLiana = esperaParaAgarrarLiana - Time.deltaTime;

        // Colgado de una liana no se camina: solo se puede soltar con el salto.
        if (lianaActual != null)
        {
            if (contadorBufferSalto > 0f)
            {
                SoltarLiana();
            }
            contadorBufferSalto = contadorBufferSalto - Time.deltaTime;
            return;
        }

        ActualizarContadoresDeSalto();
        IntentarSaltar();
        RevisarCaidaAlVacio();
    }

    private void FixedUpdate()
    {
        // Colgado, la liana manda: el personaje sigue el punto donde se agarró.
        if (lianaActual != null)
        {
            cuerpoFisico.position = lianaActual.ObtenerPunto(distanciaEnLiana);
            cuerpoFisico.linearVelocity = Vector2.zero;
            return;
        }

        // La física se aplica en FixedUpdate para que el movimiento sea estable.
        Vector2 velocidadActual = cuerpoFisico.linearVelocity;
        Vector2 velocidadNueva = new Vector2(direccionHorizontal * velocidadMovimiento + empujeExterno, velocidadActual.y);
        cuerpoFisico.linearVelocity = velocidadNueva;

        // El empuje dura un solo paso: quien empuja lo vuelve a pedir mientras siga adentro.
        empujeExterno = 0f;
    }

    // Lo usan los enemigos cuando alguien los pisa.
    public void Rebotar(float fuerza)
    {
        cuerpoFisico.linearVelocity = new Vector2(cuerpoFisico.linearVelocity.x, fuerza);
    }

    // Las lianas preguntan esto antes de agarrar a alguien: solo en el aire, y no
    // justo después de soltarse (si no, volvería a agarrarse de inmediato).
    public bool PuedeAgarrarLiana()
    {
        return estaVivo == true && puedeMoverse == true && lianaActual == null && esperaParaAgarrarLiana <= 0f && EstaEnElSuelo() == false;
    }

    public void AgarrarLiana(Liana liana, float distancia)
    {
        lianaActual = liana;
        distanciaEnLiana = distancia;
        contadorBufferSalto = 0f;
    }

    private void SoltarLiana()
    {
        lianaActual = null;
        esperaParaAgarrarLiana = segundosSinAgarrarLiana;
        contadorBufferSalto = 0f;
        contadorCoyote = 0f;
        cuerpoFisico.linearVelocity = new Vector2(0f, fuerzaSalto * fuerzaAlSoltarLiana);
    }

    // Lo usa la ZonaControlesInvertidos al entrar y al salir.
    public void InvertirControles(bool nuevoValor)
    {
        controlesInvertidos = nuevoValor;
    }

    // Lo usan el viento y las vagonetas: se suma a la velocidad al caminar.
    public void AplicarEmpuje(float velocidadX)
    {
        empujeExterno = velocidadX;
    }

    private void LeerTeclado()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        direccionHorizontal = 0f;

        if (teclado[teclaIzquierda].isPressed == true)
        {
            direccionHorizontal = direccionHorizontal - 1f;
        }

        if (teclado[teclaDerecha].isPressed == true)
        {
            direccionHorizontal = direccionHorizontal + 1f;
        }

        // Dentro de la neblina engañosa las flechas funcionan al revés.
        if (controlesInvertidos == true)
        {
            direccionHorizontal = -direccionHorizontal;
        }

        // Voltea el dibujo para que mire hacia donde camina.
        if (dibujo != null)
        {
            if (direccionHorizontal < 0f)
            {
                dibujo.flipX = true;
            }
            else if (direccionHorizontal > 0f)
            {
                dibujo.flipX = false;
            }
        }

        if (teclado[teclaSaltar].wasPressedThisFrame == true)
        {
            contadorBufferSalto = tiempoBufferSalto;
        }
    }

    // Las palancas preguntan esto para saber si el jugador quiere usarlas.
    public bool PresionoHabilidadEsteFrame()
    {
        if (estaVivo == false || puedeMoverse == false)
        {
            return false;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return false;
        }

        return teclado[teclaHabilidad].wasPressedThisFrame;
    }

    // La luz de Inti pregunta esto: mientras se mantiene la tecla, ilumina más lejos.
    public bool MantieneHabilidadPresionada()
    {
        if (estaVivo == false || puedeMoverse == false)
        {
            return false;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return false;
        }

        return teclado[teclaHabilidad].isPressed;
    }

    private void ActualizarContadoresDeSalto()
    {
        if (EstaEnElSuelo() == true)
        {
            contadorCoyote = tiempoCoyote;
        }
        else
        {
            contadorCoyote = contadorCoyote - Time.deltaTime;
        }

        contadorBufferSalto = contadorBufferSalto - Time.deltaTime;
    }

    private void IntentarSaltar()
    {
        bool quiereSaltar = contadorBufferSalto > 0f;
        bool puedeSaltar = contadorCoyote > 0f;

        if (quiereSaltar == true && puedeSaltar == true)
        {
            Vector2 velocidadActual = cuerpoFisico.linearVelocity;
            cuerpoFisico.linearVelocity = new Vector2(velocidadActual.x, fuerzaSalto);
            GestorSonido.Reproducir(Sonido.Salto, 0.6f);

            // Se gastan las ayudas para no saltar dos veces seguidas.
            contadorBufferSalto = 0f;
            contadorCoyote = 0f;
        }
    }

    // Revisa si hay algo sólido justo debajo de los pies.
    public bool EstaEnElSuelo()
    {
        Bounds limites = colisionador.bounds;
        Vector2 centroCaja = new Vector2(limites.center.x, limites.min.y - 0.05f);
        Vector2 tamanoCaja = new Vector2(limites.size.x * 0.9f, 0.1f);

        Collider2D[] objetosDebajo = Physics2D.OverlapBoxAll(centroCaja, tamanoCaja, 0f);

        foreach (Collider2D objeto in objetosDebajo)
        {
            // El compañero tampoco cuenta como suelo: se atraviesan.
            bool esUnJugador = objeto.GetComponent<ControladorJugador>() != null;
            bool esZonaInvisible = objeto.isTrigger;

            if (esUnJugador == false && esZonaInvisible == false)
            {
                return true;
            }
        }

        return false;
    }

    private void RevisarCaidaAlVacio()
    {
        if (transform.position.y < alturaLimiteCaida)
        {
            // Caer al vacío no se puede "aguantar": se pierde la vida enseguida.
            corazones = 1;
            invulnerableHasta = -10f;
            Morir(MensajesDeMuerte.DeVacio(nombreJugador));
        }
    }

    // Lo usa el altar de eclipse para intercambiar poderes.
    public void CambiarElemento(TipoElemento nuevoElemento)
    {
        elemento = nuevoElemento;
        ActualizarColorSegunElemento();
    }

    // Lo usa la lluvia: se pone azul a medida que se apaga (0 = bien, 1 = apagado).
    public void MostrarApagandose(float fraccion)
    {
        if (dibujo == null || estaVivo == false)
        {
            return;
        }

        ActualizarColorSegunElemento();
        if (fraccion > 0f)
        {
            dibujo.color = Color.Lerp(dibujo.color, new Color(0.25f, 0.40f, 0.85f), fraccion);
        }
    }

    private void ActualizarColorSegunElemento()
    {
        if (dibujo == null || estaVivo == false)
        {
            return;
        }

        Color colorElemento = ColoresElemento.ObtenerColor(elemento);

        if (usarColoresDeLaImagen == false)
        {
            // Forma de respaldo: todo el cuerpo del color del elemento.
            dibujo.color = colorElemento;
        }
        else if (elemento == elementoInicial)
        {
            // Imagen con su elemento de siempre: colores originales (blanco = sin teñir).
            dibujo.color = Color.white;
        }
        else
        {
            // Después de un eclipse: la imagen se tiñe un poco con el nuevo
            // elemento para que los jugadores noten que cambiaron de poderes.
            dibujo.color = Color.Lerp(Color.white, colorElemento, intensidadTinteEclipse);
        }
    }

    // Lo llaman las zonas peligrosas (lava, agua, veneno) o la caída.
    public void Morir(string mensajeDeMuerte)
    {
        if (estaVivo == false || EstaInvulnerable == true)
        {
            return;
        }

        // Primer toque: pierde un corazón pero sigue jugando.
        corazones = corazones - 1;
        if (corazones > 0)
        {
            RecibirGolpe();
            return;
        }

        // Si cayó por culpa de una trampa, el mensaje debe culpar a la trampa,
        // no a lo último que tocó (el agua, el vacío...).
        if (mensajeDeTrampa != "" && Time.time - momentoDeLaTrampa <= tiempoQueRecuerdaLaTrampa)
        {
            mensajeDeMuerte = mensajeDeTrampa;
        }

        estaVivo = false;
        lianaActual = null;
        direccionHorizontal = 0f;
        cuerpoFisico.linearVelocity = Vector2.zero;

        // Se oscurece para que se note que murió.
        if (dibujo != null)
        {
            dibujo.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
        }

        if (GestorNivel.Instancia != null)
        {
            GestorNivel.Instancia.JugadorMurio(mensajeDeMuerte);
        }
    }

    private void RecibirGolpe()
    {
        invulnerableHasta = Time.time + segundosInvulnerable;
        lianaActual = null;
        // Salta hacia arriba: así sale de la lava, del agua o del veneno.
        cuerpoFisico.linearVelocity = new Vector2(cuerpoFisico.linearVelocity.x * 0.3f, fuerzaDelGolpe);
        GestorSonido.Reproducir(Sonido.Golpe);
        if (GestorNivel.Instancia != null)
        {
            GestorNivel.Instancia.MostrarAviso("¡Ay! " + nombreJugador + " perdió un corazón. Le queda " + corazones + ".", 2f);
        }
    }

    // Mientras es invulnerable, el dibujo parpadea.
    private void LateUpdate()
    {
        if (dibujo == null)
        {
            return;
        }
        if (estaVivo == true && EstaInvulnerable == true)
        {
            dibujo.enabled = Mathf.Repeat(Time.time * 10f, 1f) > 0.35f;
        }
        else if (dibujo.enabled == false)
        {
            dibujo.enabled = true;
        }
    }

    // Una trampa avisa que acaba de engañar a este jugador.
    public void RecordarTrampa(string mensaje)
    {
        mensajeDeTrampa = mensaje;
        momentoDeLaTrampa = Time.time;
    }

    // Lo usa el GestorNivel al ganar, para que los personajes se queden quietos.
    public void DetenerMovimiento()
    {
        puedeMoverse = false;
        lianaActual = null;
        direccionHorizontal = 0f;
    }

    // Dibuja la caja de "pies" en la vista Scene para poder revisarla.
    private void OnDrawGizmosSelected()
    {
        BoxCollider2D colisionadorDeDibujo = GetComponent<BoxCollider2D>();
        if (colisionadorDeDibujo == null)
        {
            return;
        }

        Bounds limites = colisionadorDeDibujo.bounds;
        Vector3 centroCaja = new Vector3(limites.center.x, limites.min.y - 0.05f, 0f);
        Vector3 tamanoCaja = new Vector3(limites.size.x * 0.9f, 0.1f, 0f);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(centroCaja, tamanoCaja);
    }
}
