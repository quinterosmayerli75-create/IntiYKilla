// =====================================================================
// TutorialDelNivel.cs
// Proyecto: Inti y Killa
// Descripción: Al empezar un nivel que trae una mecánica nueva, Inti y Killa
//              la explican con globos de diálogo, uno detrás del otro.
//              Se muestra una sola vez por partida: si el nivel se reinicia
//              después de perder una vida, ya no se repite.
//              Cada globo queda varios segundos; Enter pasa al siguiente y la
//              tecla H vuelve a mostrar todas las explicaciones.
// Uso: lo pone el generador en los niveles, con la lista de quién habla y
//      qué dice.
// =====================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(GloboDeDialogo))]
public class TutorialDelNivel : MonoBehaviour
{
    // "Inti" o "Killa" para cada globo, en orden.
    [SerializeField] private string[] quienes;
    [SerializeField] private string[] textos;
    [SerializeField] private float esperaInicial = 1f;
    [SerializeField] private float segundosPorPalabra = 0.6f;
    [SerializeField] private float segundosMinimos = 6f;

    // Escenas cuyo tutorial ya se vio en esta partida.
    private static HashSet<string> tutorialesVistos = new HashSet<string>();

    private GloboDeDialogo globo;
    private bool pasarAlSiguiente = false;

    public void Configurar(string[] nuevosQuienes, string[] nuevosTextos)
    {
        quienes = nuevosQuienes;
        textos = nuevosTextos;
    }

    private void Start()
    {
        globo = GetComponent<GloboDeDialogo>();
        string escena = SceneManager.GetActiveScene().name;
        if (tutorialesVistos.Contains(escena) == true || quienes == null || textos == null)
        {
            return;
        }
        tutorialesVistos.Add(escena);
        StartCoroutine(Contar(esperaInicial));
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null || quienes == null)
        {
            return;
        }
        // Enter: ya lo leí, el siguiente globo.
        bool presionoEnter = teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame;
        if (presionoEnter == true && globo.EstaMostrando == true)
        {
            pasarAlSiguiente = true;
        }
        // H: repetir todas las explicaciones del nivel.
        if (teclado.hKey.wasPressedThisFrame == true)
        {
            StopAllCoroutines();
            StartCoroutine(Contar(0.1f));
        }
    }

    private IEnumerator Contar(float espera)
    {
        yield return new WaitForSeconds(espera);
        int cantidad = Mathf.Min(quienes.Length, textos.Length);
        for (int indice = 0; indice < cantidad; indice++)
        {
            ControladorJugador quien = BuscarPersonaje(quienes[indice]);
            if (quien == null)
            {
                continue;
            }
            // Cuanto más largo el texto, más tiempo queda en pantalla.
            int palabras = textos[indice].Split(' ').Length;
            float segundos = Mathf.Max(segundosMinimos, palabras * segundosPorPalabra);
            globo.Mostrar(quien, textos[indice], segundos);
            pasarAlSiguiente = false;
            float tiempo = 0f;
            while (tiempo < segundos && pasarAlSiguiente == false)
            {
                tiempo = tiempo + Time.deltaTime;
                yield return null;
            }
            globo.Ocultar();
            yield return new WaitForSeconds(0.3f);
        }
    }

    private ControladorJugador BuscarPersonaje(string nombre)
    {
        ControladorJugador[] todos = FindObjectsByType<ControladorJugador>();
        foreach (ControladorJugador jugador in todos)
        {
            if (jugador.NombreJugador == nombre)
            {
                return jugador;
            }
        }
        return null;
    }
}
