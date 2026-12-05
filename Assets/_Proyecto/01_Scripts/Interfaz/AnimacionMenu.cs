// =====================================================================
// AnimacionMenu.cs
// Proyecto: Inti y Killa
// Descripción: Le da vida a la pantalla de inicio para que no parezca una
//              página quieta:
//              - El título flota suave y el botón JUGAR "respira".
//              - El sol brilla y late; la luna pasa despacio por delante.
//              - Inti y Killa se mecen sobre el salar.
//              - Chispas de luz suben desde el horizonte.
//              Todo se mueve con funciones seno (sin librerías externas).
// Uso: lo pone el generador del menú y le pasa las piezas.
// =====================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimacionMenu : MonoBehaviour
{
    [SerializeField] private RectTransform titulo;
    [SerializeField] private RectTransform botonJugar;
    [SerializeField] private RectTransform corona;
    [SerializeField] private RectTransform luna;
    [SerializeField] private Transform[] personajes;
    [SerializeField] private RectTransform capaChispas;
    [SerializeField] private Sprite spriteChispa;
    [SerializeField] private int cantidadChispas = 28;

    private Vector2 posicionTitulo;
    private Vector2 posicionLuna;
    private Vector3[] posicionesPersonajes;
    private List<RectTransform> chispas = new List<RectTransform>();
    private List<Image> dibujosChispas = new List<Image>();
    private List<float> velocidadesChispas = new List<float>();
    private float tiempoInicio;

    public void Configurar(RectTransform nuevoTitulo, RectTransform nuevoBotonJugar, RectTransform nuevaCorona, RectTransform nuevaLuna, Transform[] nuevosPersonajes, RectTransform nuevaCapaChispas, Sprite nuevaChispa)
    {
        titulo = nuevoTitulo;
        botonJugar = nuevoBotonJugar;
        corona = nuevaCorona;
        luna = nuevaLuna;
        personajes = nuevosPersonajes;
        capaChispas = nuevaCapaChispas;
        spriteChispa = nuevaChispa;
    }

    private void Start()
    {
        tiempoInicio = Time.time;
        if (titulo != null)
        {
            posicionTitulo = titulo.anchoredPosition;
        }
        if (luna != null)
        {
            posicionLuna = luna.anchoredPosition;
        }
        posicionesPersonajes = new Vector3[personajes.Length];
        for (int indice = 0; indice < personajes.Length; indice++)
        {
            posicionesPersonajes[indice] = personajes[indice].position;
        }
        CrearChispas();
    }

    private void CrearChispas()
    {
        if (capaChispas == null || spriteChispa == null)
        {
            return;
        }
        for (int indice = 0; indice < cantidadChispas; indice++)
        {
            GameObject objeto = new GameObject("Chispa " + (indice + 1), typeof(RectTransform));
            objeto.transform.SetParent(capaChispas, false);
            Image dibujo = objeto.AddComponent<Image>();
            dibujo.sprite = spriteChispa;
            dibujo.raycastTarget = false;
            RectTransform rectangulo = objeto.GetComponent<RectTransform>();
            float tamano = Random.Range(6f, 16f);
            rectangulo.sizeDelta = new Vector2(tamano, tamano);
            rectangulo.anchoredPosition = new Vector2(Random.Range(-960f, 960f), Random.Range(-540f, 300f));
            chispas.Add(rectangulo);
            dibujosChispas.Add(dibujo);
            velocidadesChispas.Add(Random.Range(25f, 70f));
        }
    }

    private void Update()
    {
        float t = Time.time - tiempoInicio;

        // El título entra desde arriba y después flota.
        if (titulo != null)
        {
            float entrada = Mathf.Clamp01(t / 0.8f);
            float suavizado = 1f - (1f - entrada) * (1f - entrada) * (1f - entrada);
            float caida = (1f - suavizado) * 220f;
            titulo.anchoredPosition = posicionTitulo + new Vector2(0f, caida + Mathf.Sin(t * 1.6f) * 8f);
            titulo.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.9f) * 1.2f);
        }

        // JUGAR "respira" para invitar a hacer clic.
        if (botonJugar != null)
        {
            float pulso = 1f + Mathf.Sin(t * 3f) * 0.035f;
            botonJugar.localScale = new Vector3(pulso, pulso, 1f);
        }

        if (corona != null)
        {
            float brillo = 1f + Mathf.Sin(t * 1.2f) * 0.06f;
            corona.localScale = new Vector3(brillo, brillo, 1f);
            corona.localRotation = Quaternion.Euler(0f, 0f, t * 6f);
        }

        // La luna va y viene despacio delante del sol: el eclipse de la historia.
        if (luna != null)
        {
            luna.anchoredPosition = posicionLuna + new Vector2(Mathf.Sin(t * 0.35f) * 70f, 0f);
        }

        for (int indice = 0; indice < personajes.Length; indice++)
        {
            if (personajes[indice] == null)
            {
                continue;
            }
            float salto = Mathf.Abs(Mathf.Sin(t * 2.2f + indice * 1.4f)) * 0.12f;
            personajes[indice].position = posicionesPersonajes[indice] + new Vector3(0f, salto, 0f);
        }

        MoverChispas(t);
    }

    // Las chispas suben, titilan y, al salir por arriba, vuelven a empezar abajo.
    private void MoverChispas(float t)
    {
        for (int indice = 0; indice < chispas.Count; indice++)
        {
            RectTransform chispa = chispas[indice];
            Vector2 posicion = chispa.anchoredPosition;
            posicion.y = posicion.y + velocidadesChispas[indice] * Time.deltaTime;
            posicion.x = posicion.x + Mathf.Sin(t * 1.3f + indice) * 12f * Time.deltaTime;
            if (posicion.y > 560f)
            {
                posicion = new Vector2(Random.Range(-960f, 960f), -560f);
            }
            chispa.anchoredPosition = posicion;
            float alto = Mathf.InverseLerp(-560f, 560f, posicion.y);
            float titileo = 0.55f + 0.45f * Mathf.Sin(t * 4f + indice * 2.1f);
            dibujosChispas[indice].color = new Color(1f, 0.85f, 0.55f, (1f - alto) * titileo * 0.9f);
        }
    }
}
