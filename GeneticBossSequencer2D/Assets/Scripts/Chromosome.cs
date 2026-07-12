using System.Collections.Generic;
using UnityEngine;

public class Chromosome
{
    public int[] genes;
    public float fitness;
    public float totalRecompensa;
    public float totalTiempo;
    public float totalDano;
    public float totalDistancia;
    public int bossesVencidos;

    public Chromosome(int tamano, bool inicializar = true)
    {
        genes   = new int[tamano];
        fitness = 0f;

        if (inicializar)
        {
            List<int> disponibles = new List<int>();
            for (int i = 0; i < tamano; i++)
                disponibles.Add(i);

            for (int i = 0; i < tamano; i++)
            {
                int indiceAleatorio = Random.Range(0, disponibles.Count);
                genes[i] = disponibles[indiceAleatorio];
                disponibles.RemoveAt(indiceAleatorio);
            }
        }
        else
        {
            for (int i = 0; i < tamano; i++)
                genes[i] = -1;
        }
    }
}
