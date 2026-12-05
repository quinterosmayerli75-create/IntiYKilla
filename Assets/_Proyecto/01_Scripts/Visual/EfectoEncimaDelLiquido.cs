// =====================================================================
// EfectoEncimaDelLiquido.cs
// Proyecto: Inti y Killa
// Descripción: Lo que sale POR ENCIMA de cada charco, para que se distinga
//              de lejos qué es cada uno:
//              - Lava:   llamitas que bailan y chispas que suben.
//              - Agua:   gotitas que saltan y caen, y destellos blancos.
//              - Veneno: humo verde que sube y se agranda (tóxico).
//              Es solo visual: no cambia quién muere ni cómo.
// Uso: se pone en el mismo objeto que el charco (lo hace el generador).
//      Las piezas se crean fuera del charco, que está estirado.
// =====================================================================

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EfectoEncimaDelLiquido : MonoBehaviour
{
    [SerializeField] private TipoZona tipoLiquido = TipoZona.Lava;
    [SerializeField] private Sprite spriteCirculo;
    // Sin luces: las llamas y el humo se ven aunque el nivel esté a oscuras.
    [SerializeField] private Material materialSinLuces;
    // Cuántas piezas por cada unidad de ancho del charco.
    [SerializeField] private float piezasPorUnidad = 2.2f;

    // Una pieza viva: su dibujo, su edad, cuánto vive y cómo se mueve.
    private class Pieza
    {
        public SpriteRenderer dibujo;
        public float edad;
        public float vida;
        public Vector2 posicion;
        public Vector2 velocidad;
        public float tamano;
        public float fase;
    }

    private SpriteRenderer dibujoLiquido;
    private AguaCongelable aguaCongelable;
    private Transform raiz;
    private List<Pieza> piezas = new List<Pieza>();
    private float tiempoParaLaSiguiente = 0f;

    public void Configurar(TipoZona nuevoTipo, Sprite nuevoCirculo, Material nuevoMaterial)
    {
        tipoLiquido = nuevoTipo;
        spriteCirculo = nuevoCirculo;
        materialSinLuces = nuevoMaterial;
    }

    private void Start()
    {
        dibujoLiquido = GetComponent<SpriteRenderer>();
        aguaCongelable = GetComponent<AguaCongelable>();

        GameObject objetoRaiz = new GameObject("Efecto encima de " + name);
        raiz = objetoRaiz.transform;
        raiz.SetParent(transform.parent);

        // El humo es más grande que las llamas o las gotas: va más espaciado.
        float densidad = piezasPorUnidad;
        if (tipoLiquido == TipoZona.Veneno)
        {
            densidad = piezasPorUnidad * 0.45f;
        }
        int cantidad = Mathf.Clamp(Mathf.CeilToInt(dibujoLiquido.bounds.size.x * densidad), 3, 40);
        for (int indice = 0; indice < cantidad; indice++)
        {
            GameObject objeto = new GameObject("Pieza " + (indice + 1));
            objeto.transform.SetParent(raiz);
            SpriteRenderer dibujo = objeto.AddComponent<SpriteRenderer>();
            dibujo.sprite = spriteCirculo;
            dibujo.sortingOrder = dibujoLiquido.sortingOrder + 4;
            if (materialSinLuces != null && tipoLiquido != TipoZona.Agua)
            {
                dibujo.sharedMaterial = materialSinLuces;
            }
            dibujo.enabled = false;

            Pieza pieza = new Pieza();
            pieza.dibujo = dibujo;
            pieza.edad = -1f;
            piezas.Add(pieza);
        }
    }

    private void Update()
    {
        if (raiz == null)
        {
            return;
        }

        Bounds limites = dibujoLiquido.bounds;
        bool estaCongelada = aguaCongelable != null && aguaCongelable.EstaCongelada == true;
        bool seVe = dibujoLiquido.enabled == true && estaCongelada == false;

        // Nacen piezas nuevas de a poco, repartidas por todo el ancho.
        tiempoParaLaSiguiente = tiempoParaLaSiguiente - Time.deltaTime;
        if (seVe == true && tiempoParaLaSiguiente <= 0f)
        {
            Pieza libre = BuscarPiezaLibre();
            if (libre != null)
            {
                HacerNacer(libre, limites);
            }
            float vidaPromedio = 1.2f;
            tiempoParaLaSiguiente = vidaPromedio / piezas.Count;
        }

        foreach (Pieza pieza in piezas)
        {
            if (pieza.edad < 0f)
            {
                continue;
            }
            if (seVe == false)
            {
                pieza.edad = -1f;
                pieza.dibujo.enabled = false;
                continue;
            }
            pieza.edad = pieza.edad + Time.deltaTime;
            if (pieza.edad >= pieza.vida)
            {
                pieza.edad = -1f;
                pieza.dibujo.enabled = false;
                continue;
            }
            Mover(pieza, limites);
        }
    }

    private Pieza BuscarPiezaLibre()
    {
        foreach (Pieza pieza in piezas)
        {
            if (pieza.edad < 0f)
            {
                return pieza;
            }
        }
        return null;
    }

    private void HacerNacer(Pieza pieza, Bounds limites)
    {
        float x = Random.Range(limites.min.x + 0.1f, limites.max.x - 0.1f);
        pieza.posicion = new Vector2(x, limites.max.y);
        pieza.edad = 0f;
        pieza.fase = Random.Range(0f, 6.28f);
        pieza.dibujo.enabled = true;

        if (tipoLiquido == TipoZona.Lava)
        {
            // Llamita: sube poco y rápido; a veces es una chispa que sube más.
            bool esChispa = Random.value < 0.3f;
            pieza.vida = Random.Range(0.5f, 0.85f);
            pieza.velocidad = new Vector2(0f, Random.Range(0.6f, 1.1f));
            pieza.tamano = Random.Range(0.16f, 0.26f);
            if (esChispa == true)
            {
                pieza.vida = Random.Range(0.9f, 1.3f);
                pieza.velocidad = new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(1.4f, 2.1f));
                pieza.tamano = -Random.Range(0.05f, 0.08f); // negativo = chispa
            }
        }
        else if (tipoLiquido == TipoZona.Agua)
        {
            // Gotita que salta en arco y vuelve a caer al agua.
            pieza.vida = Random.Range(0.5f, 0.7f);
            pieza.velocidad = new Vector2(Random.Range(-0.7f, 0.7f), Random.Range(2.2f, 3.2f));
            pieza.tamano = Random.Range(0.07f, 0.11f);
        }
        else
        {
            // Humo tóxico: volutas chicas que suben poco y se desvanecen.
            pieza.vida = Random.Range(1.1f, 1.5f);
            pieza.velocidad = new Vector2(Random.Range(-0.1f, 0.1f), Random.Range(0.35f, 0.55f));
            pieza.tamano = Random.Range(0.12f, 0.2f);
        }
    }

    private void Mover(Pieza pieza, Bounds limites)
    {
        float progreso = pieza.edad / pieza.vida;
        Transform forma = pieza.dibujo.transform;

        if (tipoLiquido == TipoZona.Lava)
        {
            pieza.posicion = pieza.posicion + pieza.velocidad * Time.deltaTime;
            float vaiven = Mathf.Sin(Time.time * 9f + pieza.fase) * 0.04f;
            forma.position = new Vector3(pieza.posicion.x + vaiven, pieza.posicion.y, 0f);
            if (pieza.tamano < 0f)
            {
                // Chispa: un puntito amarillo que se apaga.
                float tamanoChispa = -pieza.tamano;
                forma.localScale = new Vector3(tamanoChispa, tamanoChispa, 1f);
                pieza.dibujo.color = new Color(1f, 0.9f, 0.4f, 1f - progreso);
            }
            else
            {
                // Llama: alta y angosta, de amarillo a rojo, y se achica al subir.
                float encogimiento = 1f - progreso * 0.7f;
                forma.localScale = new Vector3(pieza.tamano * 0.6f * encogimiento, pieza.tamano * 1.6f * encogimiento, 1f);
                Color colorLlama = Color.Lerp(new Color(1f, 0.92f, 0.3f), new Color(1f, 0.25f, 0.05f), progreso);
                colorLlama.a = 1f - progreso * progreso;
                pieza.dibujo.color = colorLlama;
            }
        }
        else if (tipoLiquido == TipoZona.Agua)
        {
            // Gravedad: la gota sube, frena y cae.
            pieza.velocidad = pieza.velocidad + new Vector2(0f, -9f) * Time.deltaTime;
            pieza.posicion = pieza.posicion + pieza.velocidad * Time.deltaTime;
            if (pieza.posicion.y < limites.max.y)
            {
                pieza.edad = pieza.vida;
            }
            forma.position = new Vector3(pieza.posicion.x, pieza.posicion.y, 0f);
            forma.localScale = new Vector3(pieza.tamano, pieza.tamano * 1.3f, 1f);
            float brillo = 0.5f + 0.5f * Mathf.Sin(Time.time * 20f + pieza.fase);
            pieza.dibujo.color = Color.Lerp(new Color(0.55f, 0.8f, 1f, 0.95f), new Color(1f, 1f, 1f, 0.95f), brillo);
        }
        else
        {
            pieza.posicion = pieza.posicion + pieza.velocidad * Time.deltaTime;
            float vaiven = Mathf.Sin(Time.time * 2f + pieza.fase) * 0.1f;
            forma.position = new Vector3(pieza.posicion.x + vaiven, pieza.posicion.y, 0f);
            float tamanoHumo = pieza.tamano * (1f + progreso * 0.9f);
            forma.localScale = new Vector3(tamanoHumo, tamanoHumo * 0.8f, 1f);
            Color colorHumo = Color.Lerp(new Color(0.55f, 0.95f, 0.25f), new Color(0.3f, 0.45f, 0.1f), progreso);
            colorHumo.a = 0.4f * Mathf.Sin(progreso * Mathf.PI);
            pieza.dibujo.color = colorHumo;
        }
    }
}
