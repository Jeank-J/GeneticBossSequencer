using UnityEngine;
using UnityEngine.EventSystems;

public class NodeInteractor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public BossData misDatos;

    public void OnPointerEnter(PointerEventData datosEvento)
    {
        if (misDatos != null && SimulationController.Instancia != null)
        {
            SimulationController.Instancia.MostrarInfoTooltip(misDatos);
        }
    }

    public void OnPointerExit(PointerEventData datosEvento)
    {
        if (SimulationController.Instancia != null)
        {
            SimulationController.Instancia.OcultarInfoTooltip();
        }
    }
}
