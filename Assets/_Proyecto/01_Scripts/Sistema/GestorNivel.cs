// =====================================================================
// GestorNivel.cs
// Proyecto: Inti y Killa
// Descripción: El "árbitro" del nivel:
//              - Cuenta las gemas y mide el tiempo.
//              - Reinicia el nivel cuando alguien muere.
//              - Declara la victoria cuando los dos están en su puerta,
//                calcula las estrellas y guarda el progreso.
//              - Teclas: R reiniciar, H ver la pista (Esc pausa, en MenuPausa),
//                Enter pasar al siguiente nivel (después de ganar).
//              Muestra un HUD temporal (OnGUI) mientras se diseña la
//              interfaz definitiva.
// Uso: un solo objeto "GestorNivel" por escena.
// =====================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestorNivel : MonoBehaviour
{
    // Instancia única para que cualquier script lo encuentre fácilmente.
    private static GestorNivel instancia;

    public static GestorNivel Instancia
    {
        get { return instancia; }
    }

    // Reinicio casi instantáneo: morir es parte del juego y no debe aburrir.
    [SerializeField] private float tiempoEsperaReinicio = 0.7f;
    [SerializeField] private float duracionMensajeDeMuerte = 2.5f;

    [Header("Pista que aparece al empezar el nivel")]
    [TextArea]
    [SerializeField] private string pistaInicial = "";
    [SerializeField] private float duracionPista = 8f;

    // Datos del nivel actual (se leen de DatosJuego según el nombre de la escena).
    // Queda en null si la escena no está en el catálogo (por ejemplo, una de prueba).
    private DatosNivel datosNivel = null;
    private string tituloNivel = "Nivel de prueba";
    // El HUD muestra el mundo en una línea chica y el nombre del nivel en grande.
    private string lineaDelMundo = "";
    private string nombreCortoDelNivel = "Nivel de prueba";
    private int muertesPermitidas = 5;

    // Son estáticos porque la escena se recarga al morir y borraría lo demás:
    // las muertes y el último mensaje deben sobrevivir a ese reinicio.
    private static int muertesDelIntento = 0;

    // Tres vidas por nivel: al perder la tercera, el nivel empieza de cero
    // (con 3 vidas otra vez y, si es una sala que se repite, desde la vuelta 1).
    private const int vidasPorNivel = 3;
    // Juntando TODAS las gemas de un nivel se gana una vida extra, hasta este tope.
    private const int vidasMaximas = 5;
    // Cada tantas gemas, los dos recuperan un corazón.
    private const int gemasParaUnCorazon = 3;
    private static int vidasRestantes = vidasPorNivel;
    // Vidas perdidas desde que el nivel empezó de cero (para el "nivel perfecto").
    private static int vidasPerdidas = 0;
    private bool yaDioLaVidaExtra = false;

    // En el nivel final, al perder las 3 vidas se vuelve al comienzo del mundo.
    private static string escenaDelContador = "";
    private static string mensajeDeLaUltimaMuerte = "";

    // Gemas: totales del nivel y recogidas.
    private int totalGemasFuego = 0;
    private int totalGemasAgua = 0;
    private int gemasFuegoRecogidas = 0;
    private int gemasAguaRecogidas = 0;

    private float cronometro = 0f;
    private bool nivelTerminado = false;
    private bool nivelPerfecto = false;
    private List<string> logrosNuevos = new List<string>();
    private bool reinicioEnCurso = false;
    private int estrellasGanadas = 0;

    // True si se acaba de ganar el último nivel del mundo.
    private bool mundoCompletado = false;
    [SerializeField] private float segundosMensajeMundoCompletado = 4f;
    // Antes de mostrar la ventana de victoria se los ve entrar por sus puertas.
    [SerializeField] private float segundosEntrandoPorLasPuertas = 1.9f;
    private float tiempoDesdeLaVictoria = 0f;

    private string mensajeCentral = "";
    private string avisoTemporal = "";
    private float tiempoRestanteAviso = 0f;

    private List<PuertaSalida> listaPuertas = new List<PuertaSalida>();
    private List<ControladorJugador> listaJugadores = new List<ControladorJugador>();

    private void Awake()
    {
        instancia = this;
    }

    public void ConfigurarPista(string nuevaPista)
    {
        pistaInicial = nuevaPista;
    }

    private void Start()
    {
        CargarDatosDelNivel();
        BuscarObjetosDeLaEscena();

        // Si se entra al nivel desde afuera, el contador empieza de cero.
        string nombreEscena = SceneManager.GetActiveScene().name;
        if (nombreEscena != escenaDelContador)
        {
            escenaDelContador = nombreEscena;
            muertesDelIntento = 0;
            vidasRestantes = vidasPorNivel;
            vidasPerdidas = 0;
            mensajeDeLaUltimaMuerte = "";
        }

        // El reinicio es tan rápido que el mensaje se muestra ya en el nuevo intento.
        if (mensajeDeLaUltimaMuerte != "")
        {
            MostrarAviso(mensajeDeLaUltimaMuerte, duracionMensajeDeMuerte);
            mensajeDeLaUltimaMuerte = "";
        }
        else if (pistaInicial != "" && muertesDelIntento == 0)
        {
            MostrarAviso(pistaInicial, duracionPista);
        }
    }

    private void CargarDatosDelNivel()
    {
        string nombreEscena = SceneManager.GetActiveScene().name;
        datosNivel = DatosJuego.ObtenerNivelPorEscena(nombreEscena);

        if (datosNivel != null)
        {
            string nombreMundo = DatosJuego.ObtenerNombreMundo(datosNivel.numeroMundo);
            tituloNivel = "Mundo " + datosNivel.numeroMundo + " - Nivel " + datosNivel.numeroEnMundo + " (" + nombreMundo + "): " + datosNivel.titulo;
            muertesPermitidas = datosNivel.muertesPermitidas;
            lineaDelMundo = "Mundo " + datosNivel.numeroMundo + "  ·  " + nombreMundo;
            nombreCortoDelNivel = datosNivel.numeroMundo + "-" + datosNivel.numeroEnMundo + "  " + datosNivel.titulo;

            // Así, al volver al mapa se muestran los niveles de este mundo.
            GestorProgreso.MundoElegido = datosNivel.numeroMundo;
        }
    }

    private void BuscarObjetosDeLaEscena()
    {
        PuertaSalida[] puertasEncontradas = FindObjectsByType<PuertaSalida>(FindObjectsSortMode.None);
        foreach (PuertaSalida puerta in puertasEncontradas)
        {
            listaPuertas.Add(puerta);
        }

        ControladorJugador[] jugadoresEncontrados = FindObjectsByType<ControladorJugador>(FindObjectsSortMode.None);
        foreach (ControladorJugador jugador in jugadoresEncontrados)
        {
            listaJugadores.Add(jugador);
        }

        // Contamos las gemas al inicio para saber si se recogieron todas.
        Gema[] gemasEncontradas = FindObjectsByType<Gema>(FindObjectsSortMode.None);
        foreach (Gema gema in gemasEncontradas)
        {
            if (gema.Elemento == TipoElemento.Fuego)
            {
                totalGemasFuego = totalGemasFuego + 1;
            }
            else
            {
                totalGemasAgua = totalGemasAgua + 1;
            }
        }
    }

    private void Update()
    {
        if (nivelTerminado == false && reinicioEnCurso == false)
        {
            cronometro = cronometro + Time.deltaTime;
            RevisarVictoria();
        }

        if (nivelTerminado == true)
        {
            tiempoDesdeLaVictoria = tiempoDesdeLaVictoria + Time.deltaTime;
        }

        if (tiempoRestanteAviso > 0f)
        {
            tiempoRestanteAviso = tiempoRestanteAviso - Time.deltaTime;
        }

        LeerTeclasDelNivel();
    }

    private void LeerTeclasDelNivel()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        // La pista solo sale al empezar: con H se puede volver a leer.
        if (teclado.hKey.wasPressedThisFrame == true && pistaInicial != "")
        {
            MostrarAviso(pistaInicial, duracionPista);
        }

        if (MenuPausa.EstaPausado == true)
        {
            return;
        }

        if (teclado.rKey.wasPressedThisFrame == true)
        {
            ReiniciarNivel();
        }

        if (teclado.escapeKey.wasPressedThisFrame == true && nivelTerminado == true)
        {
            VolverAlMapa();
        }

        bool presionoEnter = teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame;
        if (nivelTerminado == true && presionoEnter == true)
        {
            IrAlSiguienteNivel();
        }
    }

    public void RegistrarGema(TipoElemento elemento)
    {
        if (elemento == TipoElemento.Fuego)
        {
            gemasFuegoRecogidas = gemasFuegoRecogidas + 1;
        }
        else
        {
            gemasAguaRecogidas = gemasAguaRecogidas + 1;
        }

        // Premios por juntar gemas: así se recuperan corazones y vidas.
        int gemasJuntas = gemasFuegoRecogidas + gemasAguaRecogidas;
        int gemasDelNivel = totalGemasFuego + totalGemasAgua;
        if (gemasJuntas % gemasParaUnCorazon == 0)
        {
            bool alguienSeCuro = false;
            foreach (ControladorJugador jugador in listaJugadores)
            {
                if (jugador != null && jugador.RecuperarCorazon() == true)
                {
                    alguienSeCuro = true;
                }
            }
            if (alguienSeCuro == true)
            {
                MostrarAviso("¡" + gemasParaUnCorazon + " gemas! Recuperan un corazón.", 2.5f);
            }
        }
        if (gemasJuntas == gemasDelNivel && yaDioLaVidaExtra == false)
        {
            yaDioLaVidaExtra = true;
            if (vidasRestantes < vidasMaximas)
            {
                vidasRestantes = vidasRestantes + 1;
                GestorSonido.Reproducir(Sonido.Logro);
                MostrarAviso("¡Todas las gemas! Ganaron una vida extra.", 3f);
            }
        }
    }

    // Muestra un mensaje corto en pantalla (por ejemplo, al activar un eclipse).
    public void MostrarAviso(string texto, float segundos)
    {
        avisoTemporal = texto;
        tiempoRestanteAviso = segundos;
    }

    public void JugadorMurio(string mensajeDeMuerte)
    {
        if (nivelTerminado == true || reinicioEnCurso == true)
        {
            return;
        }

        // Regla del GDD: si uno muere, el nivel se reinicia para los dos.
        reinicioEnCurso = true;
        muertesDelIntento = muertesDelIntento + 1;
        mensajeCentral = mensajeDeMuerte;
        mensajeDeLaUltimaMuerte = mensajeDeMuerte;
        vidasRestantes = vidasRestantes - 1;
        GestorSonido.Reproducir(Sonido.Muerte);

        vidasPerdidas = vidasPerdidas + 1;

        // La pantalla se oscurece mientras se espera: así se nota el reinicio.
        if (vidasRestantes <= 0)
        {
            // Sin vidas: el mismo nivel empieza de cero (también las vueltas de la sala).
            vidasRestantes = vidasPorNivel;
            vidasPerdidas = 0;
            SalaQueSeRepite.VolverALaPrimeraVuelta();
            TransicionReinicio.Oscurecer(tiempoEsperaReinicio, "¡Sin vidas! El nivel empieza de cero");
        }
        else
        {
            TransicionReinicio.Oscurecer(tiempoEsperaReinicio, "Te quedan " + vidasRestantes + " vidas");
        }
        Invoke(nameof(ReiniciarNivel), tiempoEsperaReinicio);
    }

    // Se gana cuando TODAS las puertas tienen a su personaje adentro.
    private void RevisarVictoria()
    {
        if (listaPuertas.Count == 0)
        {
            return;
        }

        foreach (PuertaSalida puerta in listaPuertas)
        {
            if (puerta.EstaOcupada == false)
            {
                return; // Todavía falta alguien.
            }
        }

        // Sala que se repite: si quedan vueltas, la sala vuelve a empezar
        // con una regla cambiada en vez de terminar el nivel.
        if (SalaQueSeRepite.Instancia != null && SalaQueSeRepite.Instancia.AtrapaLaVictoria() == true)
        {
            return;
        }

        TerminarNivel();
    }

    private void TerminarNivel()
    {
        nivelTerminado = true;
        estrellasGanadas = CalcularEstrellas();
        GestorSonido.Reproducir(Sonido.Victoria);

        // Si repiten el nivel después de ganarlo, las muertes empiezan de cero.
        escenaDelContador = "";

        if (datosNivel != null)
        {
            GestorProgreso.GuardarResultado(datosNivel.numeroMundo, datosNivel.numeroEnMundo, estrellasGanadas);
            GestorProgreso.GuardarRecordMuertes(datosNivel.numeroMundo, datosNivel.numeroEnMundo, muertesDelIntento);
            // Logros: el nivel cuenta como perfecto si no se perdió ninguna vida.
            nivelPerfecto = vidasPerdidas == 0;
            logrosNuevos = GestorLogros.RegistrarVictoria(datosNivel.numeroMundo, datosNivel.numeroEnMundo, nivelPerfecto);
            if (logrosNuevos.Count > 0)
            {
                GestorSonido.Reproducir(Sonido.Logro);
            }
            mundoCompletado = datosNivel.numeroEnMundo == DatosJuego.nivelesPorMundo;
        }

        foreach (ControladorJugador jugador in listaJugadores)
        {
            jugador.DetenerMovimiento();
        }

        if (mundoCompletado == true)
        {
            // Se deja ver el mensaje y las estrellas antes de volver a los mundos.
            mensajeCentral = "¡Mundo completado!";
            if (EsElUltimoNivelDelJuego() == true)
            {
                mensajeCentral = "¡Vencieron al eclipse!";
            }
            Invoke(nameof(VolverAMundos), segundosEntrandoPorLasPuertas + segundosMensajeMundoCompletado);
        }
        else
        {
            mensajeCentral = "¡Nivel completado!";
        }
    }

    // 1 estrella por terminar, +1 por todas las gemas, +1 por morir pocas veces.
    private int CalcularEstrellas()
    {
        int estrellas = 1;

        bool recogioTodasLasGemas = gemasFuegoRecogidas >= totalGemasFuego && gemasAguaRecogidas >= totalGemasAgua;
        if (recogioTodasLasGemas == true)
        {
            estrellas = estrellas + 1;
        }

        bool murioPocasVeces = muertesDelIntento <= muertesPermitidas;
        if (murioPocasVeces == true)
        {
            estrellas = estrellas + 1;
        }

        return estrellas;
    }

    public bool NivelTerminado
    {
        get { return nivelTerminado; }
    }

    public void ReiniciarNivel()
    {
        Scene escenaActual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(escenaActual.name);
    }

    public void VolverAlMapa()
    {
        escenaDelContador = "";

        if (Application.CanStreamedLevelBeLoaded(DatosJuego.escenaSeleccionNivel) == true)
        {
            SceneManager.LoadScene(DatosJuego.escenaSeleccionNivel);
        }
    }

    private bool EsElUltimoNivelDelJuego()
    {
        return datosNivel != null && datosNivel.numeroMundo == DatosJuego.CantidadDeMundos() && datosNivel.numeroEnMundo == DatosJuego.nivelesPorMundo;
    }

    public void VolverAMundos()
    {
        escenaDelContador = "";
        // Después del último nivel del juego viene la escena final.
        if (EsElUltimoNivelDelJuego() == true && Application.CanStreamedLevelBeLoaded(DatosJuego.escenaFinal) == true)
        {
            SceneManager.LoadScene(DatosJuego.escenaFinal);
            return;
        }
        SceneManager.LoadScene(DatosJuego.escenaSeleccionMundo);
    }

    public void IrAlSiguienteNivel()
    {
        if (mundoCompletado == true)
        {
            VolverAMundos();
            return;
        }

        DatosNivel siguiente = null;
        if (datosNivel != null)
        {
            siguiente = DatosJuego.ObtenerNivel(datosNivel.numeroMundo, datosNivel.numeroEnMundo + 1);
        }

        if (siguiente != null && Application.CanStreamedLevelBeLoaded(siguiente.nombreEscena) == true)
        {
            SceneManager.LoadScene(siguiente.nombreEscena);
        }
        else
        {
            // Si el siguiente nivel todavía no existe, volvemos al mapa.
            VolverAlMapa();
        }
    }

    private string TextoEstrellas(int cantidad)
    {
        string texto = "";
        for (int indice = 1; indice <= 3; indice++)
        {
            if (indice <= cantidad)
            {
                texto = texto + "★";
            }
            else
            {
                texto = texto + "☆";
            }
        }
        return texto;
    }

    // Muertes de este intento, las permitidas para la estrella y el récord guardado.
    private string ObtenerTextoMuertes()
    {
        string texto = "Muertes: " + muertesDelIntento + "  (estrella con " + muertesPermitidas + " o menos)";

        if (datosNivel != null)
        {
            int record = GestorProgreso.ObtenerRecordMuertes(datosNivel.numeroMundo, datosNivel.numeroEnMundo);
            if (record >= 0)
            {
                texto = texto + "   Récord: " + record;
            }
        }

        return texto;
    }

    // Resolución para la que se diseñó el HUD. En otras pantallas todo se
    // escala en proporción, así el texto no se corta ni queda diminuto
    // (importante en WebGL, donde cada jugador tiene un tamaño de ventana distinto).
    private const float altoReferenciaHud = 1080f;
    private const float margenHud = 24f;

    // Avisos y pistas: un globo redondeado arriba, al centro.
    private void DibujarAviso(float anchoVirtual, float altoVirtual)
    {
        GUIStyle estiloAviso = EstiloVisual.CrearEstilo(false, 30, EstiloVisual.colorTextoClaro, TextAnchor.MiddleCenter);
        estiloAviso.wordWrap = true;

        float anchoAviso = Mathf.Min(anchoVirtual - 120f, 1100f);
        float altoTexto = estiloAviso.CalcHeight(new GUIContent(avisoTemporal), anchoAviso);
        float relleno = 18f;
        float posicionX = (anchoVirtual - anchoAviso) / 2f;
        float posicionY = altoVirtual * 0.2f;
        Rect fondo = new Rect(posicionX - relleno, posicionY - relleno, anchoAviso + relleno * 2f, altoTexto + relleno * 2f);
        EstiloVisual.DibujarPanel(fondo, EstiloVisual.colorPanel, EstiloVisual.colorBordePanel, 18f);
        GUI.Label(new Rect(posicionX, posicionY, anchoAviso, altoTexto), avisoTemporal, estiloAviso);
    }

    // Si una puerta o un personaje queda detrás de un panel del HUD, el panel se
    // vuelve casi transparente para no taparlo.
    private bool HayAlgoDetras(Rect zona, float escala)
    {
        Camera camara = Camera.main;
        if (camara == null)
        {
            return false;
        }
        List<Vector3> puntos = new List<Vector3>();
        foreach (PuertaSalida puerta in listaPuertas)
        {
            if (puerta != null)
            {
                puntos.Add(puerta.transform.position + new Vector3(0f, 1f, 0f));
            }
        }
        foreach (ControladorJugador jugador in listaJugadores)
        {
            if (jugador != null)
            {
                puntos.Add(jugador.LimitesCuerpo.center);
            }
        }
        foreach (Vector3 punto in puntos)
        {
            Vector3 enPantalla = camara.WorldToScreenPoint(punto);
            Vector2 enHud = new Vector2(enPantalla.x / escala, altoReferenciaHud - enPantalla.y / escala);
            Rect zonaAmpliada = new Rect(zona.x - 40f, zona.y - 40f, zona.width + 80f, zona.height + 80f);
            if (zonaAmpliada.Contains(enHud) == true)
            {
                return true;
            }
        }
        return false;
    }

    private void AplicarTransparencia(Rect zona, float escala)
    {
        float transparencia = 1f;
        if (HayAlgoDetras(zona, escala) == true)
        {
            transparencia = 0.3f;
        }
        GUI.color = new Color(1f, 1f, 1f, transparencia);
    }

    // Arriba a la izquierda: el mundo, el nombre del nivel, las gemas y las vidas.
    private void DibujarPanelDelNivel(float escala)
    {
        GUIStyle estiloMundo = EstiloVisual.CrearEstilo(false, 22, EstiloVisual.colorDorado, TextAnchor.MiddleLeft);
        GUIStyle estiloNombre = EstiloVisual.CrearEstilo(true, 40, Color.white, TextAnchor.MiddleLeft);
        GUIStyle estiloCuenta = EstiloVisual.CrearEstilo(true, 30, Color.white, TextAnchor.MiddleLeft);
        GUIStyle estiloChico = EstiloVisual.CrearEstilo(false, 20, new Color(1f, 1f, 1f, 0.75f), TextAnchor.MiddleLeft);

        float anchoNombre = estiloNombre.CalcSize(new GUIContent(nombreCortoDelNivel)).x;
        float ancho = Mathf.Max(430f, anchoNombre + 48f);
        Rect panel = new Rect(margenHud, margenHud, ancho, 168f);
        AplicarTransparencia(panel, escala);
        EstiloVisual.DibujarPanel(panel, EstiloVisual.colorPanel, EstiloVisual.colorBordePanel, 20f);

        float x = panel.x + 24f;
        GUI.Label(new Rect(x, panel.y + 12f, ancho, 30f), lineaDelMundo, estiloMundo);
        EstiloVisual.DibujarTextoConBorde(new Rect(x, panel.y + 40f, ancho, 50f), nombreCortoDelNivel, estiloNombre, new Color(0.15f, 0.05f, 0.2f));

        // Gemas de fuego y de agua, con la gema teñida de cada color.
        float filaY = panel.y + 100f;
        EstiloVisual.DibujarSprite(new Rect(x, filaY, 34f, 34f), EstiloVisual.Gema, EstiloVisual.colorInti);
        GUI.Label(new Rect(x + 40f, filaY - 2f, 90f, 40f), gemasFuegoRecogidas + "/" + totalGemasFuego, estiloCuenta);
        EstiloVisual.DibujarSprite(new Rect(x + 120f, filaY, 34f, 34f), EstiloVisual.Gema, EstiloVisual.colorKilla);
        GUI.Label(new Rect(x + 160f, filaY - 2f, 90f, 40f), gemasAguaRecogidas + "/" + totalGemasAgua, estiloCuenta);

        // Vidas: un corazón con el número.
        EstiloVisual.DibujarCorazon(new Rect(x + 245f, filaY, 36f, 34f), true);
        GUI.Label(new Rect(x + 287f, filaY - 2f, 80f, 40f), "x" + vidasRestantes, estiloCuenta);
        GUI.Label(new Rect(x, panel.y + 138f, ancho, 26f), ObtenerTextoMuertes(), estiloChico);
        GUI.color = Color.white;
    }

    // Arriba a la derecha: una tarjeta por personaje con su carita y sus corazones.
    private void DibujarPanelDeJugadores(float anchoVirtual, float escala)
    {
        float anchoTarjeta = 250f;
        float x = anchoVirtual - margenHud - anchoTarjeta;
        float y = margenHud;
        AplicarTransparencia(new Rect(x, y, anchoTarjeta, 162f), escala);
        string[] nombres = new string[] { "Inti", "Killa" };
        foreach (string nombre in nombres)
        {
            ControladorJugador jugador = null;
            foreach (ControladorJugador candidato in listaJugadores)
            {
                if (candidato != null && candidato.NombreJugador == nombre)
                {
                    jugador = candidato;
                }
            }
            if (jugador == null)
            {
                continue;
            }

            Color colorDelPersonaje = EstiloVisual.colorInti;
            if (nombre == "Killa")
            {
                colorDelPersonaje = EstiloVisual.colorKilla;
            }
            Rect tarjeta = new Rect(x, y, anchoTarjeta, 76f);
            EstiloVisual.DibujarPanel(tarjeta, EstiloVisual.colorPanel, colorDelPersonaje, 18f);
            EstiloVisual.DibujarSprite(new Rect(tarjeta.x + 10f, tarjeta.y + 6f, 64f, 64f), EstiloVisual.CaraDe(nombre), Color.white);
            GUIStyle estiloNombre = EstiloVisual.CrearEstilo(true, 28, colorDelPersonaje, TextAnchor.MiddleLeft);
            GUI.Label(new Rect(tarjeta.x + 82f, tarjeta.y + 4f, 150f, 34f), nombre, estiloNombre);

            // Corazones: en blanco los perdidos; parpadean mientras es invulnerable.
            bool mostrar = jugador.EstaInvulnerable == false || Mathf.Repeat(Time.time * 6f, 1f) > 0.4f;
            for (int indice = 0; indice < jugador.CorazonesMaximos; indice++)
            {
                if (mostrar == true)
                {
                    EstiloVisual.DibujarCorazon(new Rect(tarjeta.x + 82f + indice * 38f, tarjeta.y + 38f, 32f, 30f), indice < jugador.Corazones);
                }
            }
            y = y + 86f;
        }
        GUI.color = Color.white;
    }

    // Ventana de victoria: estrellas, gemas, muertes y tiempo, y qué teclas usar.
    private void DibujarVentanaVictoria(float anchoVirtual, float altoVirtual, GUIStyle estiloCentral, GUIStyle estiloAyuda)
    {
        float anchoVentana = 900f;
        // La ventana crece si hay que mostrar el premio de las vidas o logros nuevos.
        float altoExtra = 0f;
        if (nivelPerfecto == true)
        {
            altoExtra = 50f + logrosNuevos.Count * 45f;
        }
        float altoVentana = 340f + altoExtra;
        Rect ventana = new Rect((anchoVirtual - anchoVentana) / 2f, altoVirtual / 2f - 130f, anchoVentana, altoVentana);
        EstiloVisual.DibujarPanel(ventana, EstiloVisual.colorPanel, EstiloVisual.colorBordePanel, 28f);

        EstiloVisual.DibujarTextoConBorde(new Rect(ventana.x, ventana.y + 14f, anchoVentana, 80f), mensajeCentral, estiloCentral, new Color(0.25f, 0.08f, 0.1f));

        GUIStyle estiloEstrellas = new GUIStyle(estiloCentral);
        estiloEstrellas.font = null;
        estiloEstrellas.fontSize = 80;
        GUI.Label(new Rect(ventana.x, ventana.y + 90f, anchoVentana, 100f), TextoEstrellas(estrellasGanadas), estiloEstrellas);

        GUIStyle estiloDatos = EstiloVisual.CrearEstilo(false, 28, EstiloVisual.colorTextoClaro, TextAnchor.MiddleCenter);
        int gemasRecogidas = gemasFuegoRecogidas + gemasAguaRecogidas;
        int gemasTotales = totalGemasFuego + totalGemasAgua;
        string textoDatos = "Gemas: " + gemasRecogidas + "/" + gemasTotales + "     Muertes: " + muertesDelIntento + "     Tiempo: " + cronometro.ToString("0") + " s";
        GUI.Label(new Rect(ventana.x, ventana.y + 200f, anchoVentana, 50f), textoDatos, estiloDatos);

        if (nivelPerfecto == true)
        {
            GUIStyle estiloLogro = EstiloVisual.CrearEstilo(true, 30, EstiloVisual.colorDorado, TextAnchor.MiddleCenter);
            GUI.Label(new Rect(ventana.x, ventana.y + 250f, anchoVentana, 45f), "¡Nivel perfecto: no perdieron ninguna vida!", estiloLogro);
            for (int indice = 0; indice < logrosNuevos.Count; indice++)
            {
                GUI.Label(new Rect(ventana.x, ventana.y + 295f + indice * 45f, anchoVentana, 45f), "Logro desbloqueado: " + logrosNuevos[indice], estiloLogro);
            }
        }

        string textoOpciones = "Enter: siguiente nivel     R: repetir     Esc: mapa";
        if (mundoCompletado == true)
        {
            textoOpciones = "Enter: continuar";
        }
        GUIStyle estiloOpciones = EstiloVisual.CrearEstilo(false, 24, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleCenter);
        GUI.Label(new Rect(ventana.x, ventana.y + 265f + altoExtra, anchoVentana, 50f), textoOpciones, estiloOpciones);
    }

    private void OnGUI()
    {
        // Todo lo que se dibuja abajo usa coordenadas "virtuales" de 1080 de alto;
        // la matriz de GUI las convierte al tamaño real de la pantalla.
        EstiloVisual.AplicarFuenteAlSkin();
        float escala = Screen.height / altoReferenciaHud;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(escala, escala, 1f));
        float anchoVirtual = Screen.width / escala;
        float altoVirtual = altoReferenciaHud;

        DibujarPanelDelNivel(escala);
        DibujarPanelDeJugadores(anchoVirtual, escala);

        // La ayuda de controles va centrada abajo, sobre una franja oscura.
        GUIStyle estiloAyuda = EstiloVisual.CrearEstilo(false, 22, Color.white, TextAnchor.MiddleCenter);
        string textoAyuda = "Inti: A/D mover, W saltar, S usar     Killa: Flechas mover, Arriba saltar, Abajo usar     H: ver pista     R: reiniciar     Esc: pausa";
        float altoFranja = 42f;
        Rect franja = new Rect(0f, altoVirtual - altoFranja, anchoVirtual, altoFranja);
        Color colorAnterior = GUI.color;
        GUI.color = new Color(0.1f, 0.05f, 0.15f, 0.85f);
        GUI.DrawTexture(franja, Texture2D.whiteTexture);
        GUI.color = colorAnterior;
        GUI.Label(franja, textoAyuda, estiloAyuda);

        GUIStyle estiloCentral = EstiloVisual.CrearEstilo(true, 52, EstiloVisual.colorDorado, TextAnchor.MiddleCenter);
        estiloCentral.wordWrap = true;

        if (tiempoRestanteAviso > 0f && avisoTemporal != "")
        {
            DibujarAviso(anchoVirtual, altoVirtual);
        }

        // Al ganar, el mensaje va dentro de la ventana de victoria.
        if (mensajeCentral != "" && nivelTerminado == false)
        {
            EstiloVisual.DibujarTextoConBorde(new Rect(80f, altoVirtual / 2f - 80f, anchoVirtual - 160f, 120f), mensajeCentral, estiloCentral, new Color(0.25f, 0.08f, 0.1f));
        }

        if (nivelTerminado == true && tiempoDesdeLaVictoria >= segundosEntrandoPorLasPuertas)
        {
            DibujarVentanaVictoria(anchoVirtual, altoVirtual, estiloCentral, estiloAyuda);
        }
    }
}
