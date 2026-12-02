// =====================================================================
// GestorSonido.cs
// Proyecto: Inti y Killa
// Descripción: Toca la música y los efectos de sonido de todo el juego.
//              - Hay uno en cada escena (lo pone el generador), pero solo el
//                primero sobrevive entre escenas: así la música no se corta
//                al pasar de un nivel a otro del mismo mundo.
//              - La música cambia sola según la escena: menús e historia
//                usan la del menú; cada mundo tiene la suya.
//              - Cualquier script pide un efecto con una sola línea:
//                GestorSonido.Reproducir(Sonido.Salto);
//              - Música y efectos tienen volúmenes separados (Opciones).
// =====================================================================

using UnityEngine;
using UnityEngine.SceneManagement;

// Lista de efectos. El orden debe coincidir con el arreglo "efectos".
public enum Sonido
{
    Salto,
    Gema,
    Boton,
    Palanca,
    Compuerta,
    EntrarPuerta,
    Muerte,
    Eclipse,
    Victoria,
    Logro,
    NotaEquivocada,
    Temblor,
    Golpe,
    BloqueSorpresa,
    Burbujas,
    Chapuzon,
    Rayo,
    Trampa,
    Clic
}

public class GestorSonido : MonoBehaviour
{
    [SerializeField] private AudioClip[] efectos;
    [SerializeField] private AudioClip[] notasCharango;
    [SerializeField] private AudioClip musicaMenu;
    // Una canción por mundo: el índice 0 es el Mundo 1.
    [SerializeField] private AudioClip[] musicaMundos;

    // Un mismo efecto no se repite más seguido que esto (evita ruido feo).
    private const float separacionMinima = 0.06f;

    private static GestorSonido instancia;

    private AudioSource fuenteMusica;
    private AudioSource fuenteEfectos;
    private float[] ultimoMomento;

    public void Configurar(AudioClip[] nuevosEfectos, AudioClip[] nuevasNotas, AudioClip nuevaMusicaMenu, AudioClip[] nuevaMusicaMundos)
    {
        efectos = nuevosEfectos;
        notasCharango = nuevasNotas;
        musicaMenu = nuevaMusicaMenu;
        musicaMundos = nuevaMusicaMundos;
    }

    private void Awake()
    {
        // Si ya hay uno vivo (vino de la escena anterior), este sobra.
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false;

        int cantidad = System.Enum.GetValues(typeof(Sonido)).Length;
        ultimoMomento = new float[cantidad];
        for (int indice = 0; indice < cantidad; indice++)
        {
            ultimoMomento[indice] = -10f;
        }

        SceneManager.sceneLoaded += AlCargarEscena;
        ElegirMusica(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ElegirMusica(escena.name);
    }

    // "Mundo3_Nivel2" usa la música del mundo 3; lo demás, la del menú.
    private void ElegirMusica(string nombreEscena)
    {
        AudioClip elegida = musicaMenu;
        if (nombreEscena.StartsWith("Mundo") == true && nombreEscena.Length > 5)
        {
            int numeroMundo = 0;
            bool esNumero = int.TryParse(nombreEscena.Substring(5, 1), out numeroMundo);
            if (esNumero == true && musicaMundos != null && numeroMundo >= 1 && numeroMundo <= musicaMundos.Length)
            {
                elegida = musicaMundos[numeroMundo - 1];
            }
        }

        // Si ya suena esa canción, no se reinicia (pasar de nivel no la corta).
        if (elegida == null || (fuenteMusica.clip == elegida && fuenteMusica.isPlaying == true))
        {
            return;
        }
        fuenteMusica.clip = elegida;
        fuenteMusica.Play();
    }

    private void Update()
    {
        fuenteMusica.volume = Opciones.VolumenMusica;
    }

    // Nombre de la canción que suena (lo usa el bot de pruebas).
    public static string MusicaActual
    {
        get
        {
            if (instancia == null || instancia.fuenteMusica == null || instancia.fuenteMusica.clip == null)
            {
                return "";
            }
            return instancia.fuenteMusica.clip.name;
        }
    }

    // ----- Lo que usan los demás scripts -----

    public static void Reproducir(Sonido sonido)
    {
        Reproducir(sonido, 1f);
    }

    public static void Reproducir(Sonido sonido, float volumen)
    {
        if (instancia == null)
        {
            return;
        }
        instancia.TocarEfecto(sonido, volumen);
    }

    // Las cinco notas del charango: 0 rojo, 1 naranja, 2 amarillo, 3 verde, 4 celeste.
    public static void ReproducirNota(int nota)
    {
        if (instancia == null || instancia.notasCharango == null)
        {
            return;
        }
        if (nota < 0 || nota >= instancia.notasCharango.Length || instancia.notasCharango[nota] == null)
        {
            return;
        }
        instancia.fuenteEfectos.PlayOneShot(instancia.notasCharango[nota], Opciones.VolumenEfectos);
    }

    private void TocarEfecto(Sonido sonido, float volumen)
    {
        int indice = (int)sonido;
        if (efectos == null || indice >= efectos.Length || efectos[indice] == null)
        {
            return;
        }
        if (Time.unscaledTime - ultimoMomento[indice] < separacionMinima)
        {
            return;
        }
        ultimoMomento[indice] = Time.unscaledTime;
        fuenteEfectos.PlayOneShot(efectos[indice], Opciones.VolumenEfectos * volumen);
    }
}
