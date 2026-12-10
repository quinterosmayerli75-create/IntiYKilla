// =====================================================================
// PolvoDelPiso.cs
// Proyecto: Inti y Killa
// Descripción: Una nubecita de polvo que sale de los pies al caminar o al
//              aterrizar: sube un poco, crece, se borra y desaparece sola.
// Uso: la crea AnimacionPersonaje.
// =====================================================================

using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PolvoDelPiso : MonoBehaviour
{
    private const float duracion = 0.45f;

    private SpriteRenderer dibujo;
    private Vector2 velocidad;
    private float edad = 0f;

    public void Iniciar(Vector2 nuevaVelocidad)
    {
        velocidad = nuevaVelocidad;
        dibujo = GetComponent<SpriteRenderer>();
        transform.localScale = new Vector3(0.18f, 0.18f, 1f);
    }

    private void Update()
    {
        edad = edad + Time.deltaTime;
        if (edad >= duracion)
        {
            Destroy(gameObject);
            return;
        }
        float progreso = edad / duracion;
        velocidad = velocidad * Mathf.Exp(-4f * Time.deltaTime);
        transform.position = transform.position + new Vector3(velocidad.x, velocidad.y, 0f) * Time.deltaTime;
        float tamano = Mathf.Lerp(0.18f, 0.42f, progreso);
        transform.localScale = new Vector3(tamano, tamano, 1f);
        dibujo.color = new Color(1f, 0.96f, 0.88f, 0.55f * (1f - progreso));
    }
}
