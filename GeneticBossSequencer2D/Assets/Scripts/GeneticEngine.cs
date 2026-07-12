using System.Collections.Generic;
using UnityEngine;

public static class GeneticEngine
{
    public static Chromosome SeleccionTorneo(List<Chromosome> poblacion, int k = 3)
    {
        Chromosome mejor = null;
        for (int i = 0; i < k; i++)
        {
            Chromosome contendiente = poblacion[Random.Range(0, poblacion.Count)];
            if (mejor == null || contendiente.fitness > mejor.fitness)
                mejor = contendiente;
        }
        return mejor;
    }

    public static Chromosome CruceOX(Chromosome padre1, Chromosome padre2)
    {
        int tamano = padre1.genes.Length;
        Chromosome hijo = new Chromosome(tamano, false);

        int inicio = Random.Range(0, tamano - 2);
        int fin    = Random.Range(inicio + 1, tamano - 1);

        List<int> listaGenesHijo = new List<int>();

        for (int i = inicio; i <= fin; i++)
        {
            hijo.genes[i] = padre1.genes[i];
            listaGenesHijo.Add(padre1.genes[i]);
        }

        int indiceP2 = 0;
        for (int i = 0; i < tamano; i++)
        {
            if (hijo.genes[i] == -1)
            {
                while (listaGenesHijo.Contains(padre2.genes[indiceP2]))
                    indiceP2++;

                hijo.genes[i] = padre2.genes[indiceP2];
                listaGenesHijo.Add(padre2.genes[indiceP2]);
            }
        }
        return hijo;
    }

    public static void MutarIntercambio(Chromosome cromosoma, float tasaMutacion)
    {
        if (Random.value < tasaMutacion)
        {
            int indice1 = Random.Range(0, cromosoma.genes.Length);
            int indice2 = Random.Range(0, cromosoma.genes.Length);

            int temporal             = cromosoma.genes[indice1];
            cromosoma.genes[indice1] = cromosoma.genes[indice2];
            cromosoma.genes[indice2] = temporal;
        }
    }
}
