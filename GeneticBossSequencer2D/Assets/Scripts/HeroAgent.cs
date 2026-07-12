using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeroAgent : MonoBehaviour
{
    [Header("Movimiento")]
    [Tooltip("Velocidad de desplazamiento entre nodos (unidades/segundo).")]
    public float velocidad = 4f;

    [Tooltip("Segundos que el héroe espera al llegar a un nodo (simula el combate).")]
    public float tiempoEnNodo = 0.5f;

    [Tooltip("Si está activo, el héroe repite el recorrido indefinidamente.")]
    public bool repetirRecorrido = true;

    [Header("UI del Héroe")]
    [Tooltip("Texto TMP opcional que muestra el paso actual (ej. '4 / 15').")]
    public TextMeshProUGUI textoOrdenVisita;

    [Header("Control de Pausa")]
    [Tooltip("Botón que llama a TogglePausa(). Arrastrarlo aquí para actualizar su texto automáticamente.")]
    public Button botonPausa;
    [Tooltip("Texto del botón de pausa (se actualiza solo si está asignado).")]
    public TextMeshProUGUI textoBotonPausa;

    private bool enRecorrido = false;
    private bool pausado     = false;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    public void IniciarRecorrido(Transform[] posicionesNodos, int[] genes)
    {
        if (enRecorrido) return;

        pausado = false;
        gameObject.SetActive(true);
        ActualizarTextoBoton();

        transform.position = posicionesNodos[genes[0]].position;

        StartCoroutine(RecorrerRuta(posicionesNodos, genes));
    }

    public void TogglePausa()
    {
        if (!enRecorrido) return;
        pausado = !pausado;
        ActualizarTextoBoton();
    }

    IEnumerator RecorrerRuta(Transform[] posicionesNodos, int[] genes)
    {
        enRecorrido = true;

        do
        {
            for (int paso = 0; paso < genes.Length; paso++)
            {
                Transform destino = posicionesNodos[genes[paso]];

                if (textoOrdenVisita != null)
                    textoOrdenVisita.text = $"{paso + 1} / {genes.Length}";

                while (Vector3.Distance(transform.position, destino.position) > 0.05f)
                {
                    if (!pausado)
                    {
                        transform.position = Vector3.MoveTowards(
                            transform.position,
                            destino.position,
                            velocidad * Time.deltaTime
                        );
                    }
                    yield return null;
                }

                transform.position = destino.position;

                yield return StartCoroutine(PulsarEscala());

                float tiempoTranscurrido = 0f;
                while (tiempoTranscurrido < tiempoEnNodo)
                {
                    if (!pausado) tiempoTranscurrido += Time.deltaTime;
                    yield return null;
                }
            }

        } while (repetirRecorrido);

        enRecorrido = false;
    }

    void ActualizarTextoBoton()
    {
        if (textoBotonPausa != null)
            textoBotonPausa.text = pausado ? "▶  Reanudar" : "⏸  Pausar";
    }

    IEnumerator PulsarEscala()
    {
        Vector3 escalaBase   = transform.localScale;
        Vector3 escalaGrande = escalaBase * 1.45f;
        const float duracion = 0.12f;
        float t = 0f;

        while (t < duracion)
        {
            if (!pausado) t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaBase, escalaGrande, t / duracion);
            yield return null;
        }
        t = 0f;
        while (t < duracion)
        {
            if (!pausado) t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaGrande, escalaBase, t / duracion);
            yield return null;
        }

        transform.localScale = escalaBase;
    }
}
