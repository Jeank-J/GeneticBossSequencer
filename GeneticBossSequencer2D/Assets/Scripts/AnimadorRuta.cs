using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class AnimadorRuta : MonoBehaviour
{
    private LineRenderer linea;

    [Header("Dinámica de Flujo")]
    [Tooltip("Velocidad de la animación. Negativo fluye hacia adelante, positivo hacia atrás.")]
    public float velocidadFlujo = -2f;

    [Tooltip("Controla qué tan juntos están los cortes de la línea.")]
    public float densidadTrazos = 5f;

    void Start()
    {
        linea = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (linea != null && linea.material != null)
        {
            float longitudTotal = CalcularLongitudLinea();
            linea.material.mainTextureScale = new Vector2(longitudTotal * densidadTrazos, 1f);

            float offset = Time.time * velocidadFlujo;
            linea.material.mainTextureOffset = new Vector2(offset, 0);
        }
    }

    float CalcularLongitudLinea()
    {
        float longitud = 0f;
        if (linea.positionCount > 1)
        {
            for (int i = 0; i < linea.positionCount - 1; i++)
            {
                longitud += Vector3.Distance(linea.GetPosition(i), linea.GetPosition(i + 1));
            }
        }
        return longitud;
    }
}
