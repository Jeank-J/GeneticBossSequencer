using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text;

public class SimulationController : MonoBehaviour
{
    public static SimulationController Instancia;

    [Header("Configuración Dinámica")]
    public int cantidadJefes = 15;
    public GameObject prefabNodo;
    public Vector2 limitesMapa = new Vector2(8f, 4f);
    public float distanciaMinima = 1.5f;

    [Header("Arte Dinámico")]
    public Sprite[] bancoDeImagenes;

    [Header("Arquitectura de Líneas (Pool)")]
    [Tooltip("Arrastra aquí el PREFAB TrazadoRuta")]
    public GameObject prefabLineaRuta;

    [Header("Textos UI (Estadísticas)")]
    public TextMeshProUGUI textoGeneracionFitness;
    public TextMeshProUGUI textoDatosMejorRuta;
    public TextMeshProUGUI textoPermutacionRuta;

    [Header("Interactividad UI (Panel Hover)")]
    public GameObject panelInfoBoss;
    public TextMeshProUGUI textoInfoBoss;

    [Header("Animación Final del Héroe")]
    [Tooltip("Arrastra aquí el GameObject del héroe con el script HeroAgent.")]
    public HeroAgent agenteHeroe;

    [Header("Parámetros Genéticos")]
    public int tamañoPoblacion = 50;
    public int totalGeneraciones = 100;
    [Range(0f, 1f)] public float tasaMutacion = 0.15f;
    [Range(0f, 1f)] public float tasaCruzamiento = 0.85f;
    [Tooltip("Tamaño del torneo. Valor bajo (2) mantiene diversidad más tiempo.")]
    [Range(2, 8)] public int tamañoTorneo = 2;
    [Tooltip("Generaciones consecutivas sin mejora para detener el algoritmo.")]
    public int sinMejoraMax = 25;
    [Tooltip("Cada N generaciones se reemplazan individuos malos con rutas nuevas aleatorias.")]
    public int periodoInmigracion = 8;
    [Tooltip("Porcentaje de la población que se renueva en cada inmigración.")]
    [Range(0.05f, 0.40f)] public float tasaInmigracion = 0.20f;
    public float velocidadSimulacion = 0.1f;

    [Header("Pesos de Evaluación")]
    public float pesoRecompensa = 10f;
    [Tooltip("Peso negativo: penaliza rutas que toman más tiempo.")]
    public float pesoTiempo = -2f;
    [Tooltip("Peso negativo: penaliza rutas que acumulan más daño.")]
    public float pesoDano = -5f;

    [Header("Restricciones del Héroe")]
    [Tooltip("HP con el que el héroe inicia.")]
    public float HPinicial = 200f;

    private BossData[] baseDeDatosBosses;
    private Transform[] posicionesNodos;
    private List<Chromosome> poblacion;
    private List<LineRenderer> poolLineas;
    private Chromosome mejorCromosomaGlobal;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        OcultarInfoTooltip();

        poolLineas = new List<LineRenderer>();
        for (int i = 0; i < tamañoPoblacion; i++)
        {
            GameObject nuevaLineaObj = Instantiate(prefabLineaRuta, Vector3.zero, Quaternion.identity);
            nuevaLineaObj.name = "Ruta_Individuo_" + i;
            nuevaLineaObj.transform.SetParent(this.transform);

            LineRenderer lr = nuevaLineaObj.GetComponent<LineRenderer>();
            lr.positionCount = cantidadJefes;
            poolLineas.Add(lr);
        }

        baseDeDatosBosses = new BossData[cantidadJefes];
        posicionesNodos   = new Transform[cantidadJefes];

        for (int i = 0; i < cantidadJefes; i++)
        {
            BossData nuevoBoss   = ScriptableObject.CreateInstance<BossData>();
            nuevoBoss.idBoss     = i;
            nuevoBoss.nombreBoss = "Boss_" + i;
            nuevoBoss.vida       = Random.Range(100f, 500f);

            float rand = Random.value;
            if (rand < 0.40f)
            {
                nuevoBoss.dano       = Random.Range(8f,   25f);
                nuevoBoss.tiempo     = Random.Range(10f,  40f);
                nuevoBoss.recompensa = Random.Range(20f,  80f);
            }
            else if (rand < 0.80f)
            {
                nuevoBoss.dano       = Random.Range(30f,  55f);
                nuevoBoss.tiempo     = Random.Range(40f,  90f);
                nuevoBoss.recompensa = Random.Range(100f, 220f);
            }
            else
            {
                nuevoBoss.dano       = Random.Range(70f,  110f);
                nuevoBoss.tiempo     = Random.Range(80f,  150f);
                nuevoBoss.recompensa = Random.Range(280f, 450f);
            }

            baseDeDatosBosses[i] = nuevoBoss;

            Vector3 posValida          = Vector3.zero;
            bool    posicionEncontrada = false;
            int     intentos           = 0;
            int     maxIntentos        = 100;

            while (!posicionEncontrada && intentos < maxIntentos)
            {
                posValida = new Vector3(
                    Random.Range(-limitesMapa.x, limitesMapa.x),
                    Random.Range(-limitesMapa.y, limitesMapa.y),
                    0f
                );

                posicionEncontrada = true;

                for (int j = 0; j < i; j++)
                {
                    if (Vector3.Distance(posValida, posicionesNodos[j].position) < distanciaMinima)
                    {
                        posicionEncontrada = false;
                        break;
                    }
                }
                intentos++;
            }

            GameObject nodoInstanciado = Instantiate(prefabNodo, posValida, Quaternion.identity);
            nodoInstanciado.name = "Nodo_" + i;

            Transform hijoArte = nodoInstanciado.transform.Find("ArteMonstruo");
            if (hijoArte != null)
            {
                SpriteRenderer renderizador = hijoArte.GetComponent<SpriteRenderer>();
                if (renderizador != null && bancoDeImagenes != null && bancoDeImagenes.Length > 0)
                    renderizador.sprite = bancoDeImagenes[Random.Range(0, bancoDeImagenes.Length)];
            }

            TextMeshProUGUI textoNodo = nodoInstanciado.GetComponentInChildren<TextMeshProUGUI>();
            if (textoNodo != null)
                textoNodo.text = i.ToString();

            posicionesNodos[i] = nodoInstanciado.transform;

            NodeInteractor interactor = nodoInstanciado.GetComponent<NodeInteractor>();
            if (interactor != null)
                interactor.misDatos = baseDeDatosBosses[i];
        }

        StartCoroutine(RutinaEvolucion());
    }

    public void MostrarInfoTooltip(BossData datos)
    {
        if (panelInfoBoss != null && textoInfoBoss != null)
        {
            panelInfoBoss.SetActive(true);
            textoInfoBoss.text = $"<b>{datos.nombreBoss}</b>\n" +
                                 $"HP: {datos.vida:F0}\n" +
                                 $"Daño: {datos.dano:F0}\n" +
                                 $"Tiempo: {datos.tiempo:F0}s\n" +
                                 $"Recompensa: {datos.recompensa:F0}";
        }
    }

    public void OcultarInfoTooltip()
    {
        if (panelInfoBoss != null)
            panelInfoBoss.SetActive(false);
    }

    IEnumerator RutinaEvolucion()
    {
        poblacion = new List<Chromosome>();
        for (int i = 0; i < tamañoPoblacion; i++)
            poblacion.Add(new Chromosome(cantidadJefes, true));

        int   genActual             = 0;
        float mejorFitnessHistorico = float.MinValue;
        int   generacionesSinMejora = 0;
        mejorCromosomaGlobal        = null;

        while (genActual < totalGeneraciones)
        {
            foreach (Chromosome c in poblacion)
                EvaluarYGuardarEstadisticas(c);

            poblacion.Sort((a, b) => b.fitness.CompareTo(a.fitness));
            Chromosome mejorActual = poblacion[0];

            if (mejorActual.fitness > mejorFitnessHistorico)
            {
                mejorFitnessHistorico = mejorActual.fitness;
                mejorCromosomaGlobal  = mejorActual;
                generacionesSinMejora = 0;
            }
            else
            {
                generacionesSinMejora++;
            }

            bool   convergido   = generacionesSinMejora >= sinMejoraMax;
            int    ultimaMejora = genActual - generacionesSinMejora;
            string estado = convergido
                ? $"<color=yellow>¡Convergido en gen. {genActual}!</color>"
                : generacionesSinMejora == 0
                    ? $"<color=lime>¡Nueva mejor ruta! (gen {genActual})</color>"
                    : $"<color=orange>Sin mejora: {generacionesSinMejora}/{sinMejoraMax}  |  última: gen {ultimaMejora}</color>";

            for (int i = 0; i < poolLineas.Count; i++)
                poolLineas[i].enabled = false;
            poolLineas[0].enabled = true;
            DibujarRuta(mejorCromosomaGlobal, 0, 1);

            ActualizarUIDetallada(genActual, mejorCromosomaGlobal, estado);

            if (convergido)
            {
                FinalizarSimulacion(mejorCromosomaGlobal, genActual,
                    $"<color=yellow>¡Convergido en gen. {genActual}!</color>");
                yield break;
            }

            List<Chromosome> nuevaPoblacion = new List<Chromosome>();

            nuevaPoblacion.Add(poblacion[0]);
            nuevaPoblacion.Add(poblacion[1]);

            while (nuevaPoblacion.Count < tamañoPoblacion)
            {
                Chromosome padre1 = GeneticEngine.SeleccionTorneo(poblacion, tamañoTorneo);
                Chromosome padre2 = GeneticEngine.SeleccionTorneo(poblacion, tamañoTorneo);

                Chromosome hijo;
                if (Random.value < tasaCruzamiento)
                    hijo = GeneticEngine.CruceOX(padre1, padre2);
                else
                {
                    hijo = new Chromosome(cantidadJefes, false);
                    System.Array.Copy(padre1.genes, hijo.genes, cantidadJefes);
                }

                GeneticEngine.MutarIntercambio(hijo, tasaMutacion);
                nuevaPoblacion.Add(hijo);
            }

            if (periodoInmigracion > 0 && genActual % periodoInmigracion == 0)
            {
                int inmigrantes = Mathf.Max(1, Mathf.RoundToInt(tamañoPoblacion * tasaInmigracion));
                int inicio      = nuevaPoblacion.Count - inmigrantes;
                for (int im = inicio; im < nuevaPoblacion.Count; im++)
                    nuevaPoblacion[im] = new Chromosome(cantidadJefes, true);
            }

            poblacion = nuevaPoblacion;
            genActual++;
            yield return new WaitForSeconds(velocidadSimulacion);
        }

        foreach (Chromosome c in poblacion)
            EvaluarYGuardarEstadisticas(c);
        poblacion.Sort((a, b) => b.fitness.CompareTo(a.fitness));
        if (poblacion[0].fitness > mejorFitnessHistorico)
            mejorCromosomaGlobal = poblacion[0];

        FinalizarSimulacion(mejorCromosomaGlobal, totalGeneraciones,
            "<color=cyan>Simulación completada</color>");
    }

    void FinalizarSimulacion(Chromosome mejor, int gen, string estado)
    {
        for (int i = 0; i < poolLineas.Count; i++)
            poolLineas[i].enabled = false;
        poolLineas[0].enabled = true;
        DibujarRuta(mejor, 0, 1);
        ActualizarUIDetallada(gen, mejor, estado);

        agenteHeroe?.IniciarRecorrido(posicionesNodos, mejor.genes);
    }

    void EvaluarYGuardarEstadisticas(Chromosome c)
    {
        float hpActual            = HPinicial;
        float recompensaAcumulada = 0f;
        float tiempoAcumulado     = 0f;
        float danoAcumulado       = 0f;
        int   derrotados          = 0;

        for (int i = 0; i < c.genes.Length; i++)
        {
            BossData jefe = baseDeDatosBosses[c.genes[i]];

            hpActual -= jefe.dano;

            if (hpActual < 0) break;

            recompensaAcumulada += jefe.recompensa;
            tiempoAcumulado     += jefe.tiempo;
            danoAcumulado       += jefe.dano;
            derrotados++;
        }

        c.totalRecompensa = recompensaAcumulada;
        c.totalTiempo     = tiempoAcumulado;
        c.totalDano       = danoAcumulado;
        c.bossesVencidos  = derrotados;

        c.fitness = (recompensaAcumulada * pesoRecompensa)
                  + (tiempoAcumulado     * pesoTiempo)
                  + (danoAcumulado       * pesoDano);
    }

    void ActualizarUIDetallada(int gen, Chromosome mejor, string estado = "")
    {
        if (textoGeneracionFitness != null)
        {
            textoGeneracionFitness.text = $"Generación: {gen} / {totalGeneraciones}\n" +
                                          $"Mejor Fitness: <color=yellow>{mejor.fitness:F1}</color>\n" +
                                          $"{estado}";
        }

        if (textoDatosMejorRuta != null)
        {
            float  hpAlEntrarFatal = HPinicial - mejor.totalDano;
            bool   completoRuta   = mejor.bossesVencidos == cantidadJefes;
            string colorBosses    = completoRuta ? "lime" : "yellow";
            string etiquetaRuta   = completoRuta
                ? "<color=lime>¡Ruta completa!</color>"
                : $"<color=orange>Murió con {hpAlEntrarFatal:F0} HP al entrar al boss {mejor.bossesVencidos + 1}</color>";

            textoDatosMejorRuta.text =
                $"<b>Estadísticas de Combate:</b>\n" +
                $"<color={colorBosses}>Bosses: {mejor.bossesVencidos} / {cantidadJefes}</color>\n" +
                $"<color=green>Oro recolectado: +{mejor.totalRecompensa:F0}</color>\n" +
                $"<color=red>Daño encajado: {mejor.totalDano:F0}</color>\n" +
                $"<color=lightblue>Tiempo: {mejor.totalTiempo:F0}s</color>\n" +
                etiquetaRuta;
        }

        if (textoPermutacionRuta != null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<b>Orden de Permutación (Ruta):</b>\n[ ");

            for (int i = 0; i < mejor.genes.Length; i++)
            {
                sb.Append(baseDeDatosBosses[mejor.genes[i]].nombreBoss);
                if (i < mejor.genes.Length - 1)
                    sb.Append(" <color=orange>-></color> ");
            }

            sb.Append(" ]");
            textoPermutacionRuta.text = sb.ToString();
        }
    }

    void DibujarRuta(Chromosome c, int indice, int totalMostrar = 5)
    {
        LineRenderer linea   = poolLineas[indice];
        float        ranking = totalMostrar > 1 ? (float)indice / (totalMostrar - 1) : 0f;
        Color        color   = Color.Lerp(Color.green, Color.red, ranking);
        float        alpha   = Mathf.Lerp(1f, 0.05f, ranking);
        float        grosor  = Mathf.Lerp(0.2f, 0.03f, ranking);

        linea.startWidth  = grosor;
        linea.endWidth    = grosor;
        linea.sortingOrder = tamañoPoblacion - indice;

        Gradient gradiente = new Gradient();
        gradiente.SetKeys(
            new GradientColorKey[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(alpha, 0f), new GradientAlphaKey(alpha, 1f) }
        );
        linea.colorGradient = gradiente;

        int puntosRuta = Mathf.Clamp(c.bossesVencidos + 1, 2, c.genes.Length);
        linea.positionCount = puntosRuta;

        for (int i = 0; i < puntosRuta; i++)
        {
            Vector3 pos = posicionesNodos[c.genes[i]].position;
            pos.z = 0f;
            linea.SetPosition(i, pos);
        }
    }

    void DibujarRutaExploracion(Chromosome c)
    {
        LineRenderer linea = poolLineas[1];
        linea.startWidth   = 0.06f;
        linea.endWidth     = 0.06f;
        linea.sortingOrder = 1;

        Color    colorExp = new Color(0.4f, 0.8f, 1f);
        Gradient grad     = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(colorExp, 0f), new GradientColorKey(colorExp, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.4f,    0f), new GradientAlphaKey(0.4f,    1f) }
        );
        linea.colorGradient = grad;

        int puntos = Mathf.Clamp(c.bossesVencidos + 1, 2, c.genes.Length);
        linea.positionCount = puntos;

        for (int i = 0; i < puntos; i++)
        {
            Vector3 pos = posicionesNodos[c.genes[i]].position;
            pos.z = 0f;
            linea.SetPosition(i, pos);
        }
    }
}
