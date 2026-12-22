using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EstructurasdeDatos : MonoBehaviour
{
    List<int> listanumeros = new List<int>();
    List<string> listastrings = new List<string>();
    HashSet<int> hashsetsint = new HashSet<int>();
    Queue<string> colastring = new Queue<string>();
    Stack<string> pilastring = new Stack<string>();
    Dictionary<string, float> poderArmas = new Dictionary<string, float>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Demodictionary("escopeta");
        Demodictionary("espada");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Demolistas()
    {
        for (int i = 0; i < 20; i++)
        {
            listanumeros.Add(Random.Range(0, 20));
        }
        foreach (var numero in listanumeros)
        {
            Debug.Log(numero);
        }
        //listanumeros.Sort();
        var listaOrdenada = listanumeros.OrderBy(p => p).ToList();
        var listacongrandesvalores = listanumeros.Where(p => p > 10).ToList();
        Debug.Log("Lista Base");
        foreach (var numero in listanumeros)
        {
            Debug.Log(numero);
        }
        Debug.Log("Lista de numeros Ordenada");
        foreach (var numero in listaOrdenada)
        {
            Debug.Log(numero);
        }
        listastrings.Add("Diego");
        listastrings.Add("Sofia");
        listastrings.Add("Daniel");
        listastrings.Add("Javier");
        listastrings.Add("Diana");
        foreach (var nombre in listastrings)
        {
            Debug.Log(nombre);

        }
        listastrings.RemoveAt(2);

        foreach (var nombre in listastrings)
        {
            Debug.Log(nombre);
        }
    }
    void DemoHashset()
    {
        for (int i = 0; 0 < 20; i++)
        {
            hashsetsint.Add(i);

        }
        if (hashsetsint.Contains(5))
        {
            hashsetsint.Remove(5);
        }
        else
        {
            Debug.Log("El hashset no contiene este elemento");
        }
    }
    void Democolas()
    {
        colastring.Enqueue("Proyectil1");
        colastring.Enqueue("Proyectil2");
        colastring.Enqueue("Proyectil3");
        colastring.Enqueue("Proyectil4");
        colastring.Enqueue("Proyectil5");
        Debug.Log(colastring.Peek());
        colastring.Dequeue();
    }
    void Demopilas()
    {
        pilastring.Push("As");
        pilastring.Push("cincoespadas");
        pilastring.Push("trescorazones");
        pilastring.Push("cuatrotrebol");
        pilastring.Push("reyespadas");
        Debug.Log(pilastring.Peek());
        pilastring.Pop();
    }
    void Demodictionary(string arma)
    {
        float temporal = 0;
        if (!poderArmas.ContainsKey("rifle"))
        {
            poderArmas.Add("rifle", 7.0f);
        }
        if (!poderArmas.ContainsKey("pistola"))
        {
            poderArmas.Add("pistola", 3.0f);
        }
        if (!poderArmas.ContainsKey("escopeta"))
        {
            poderArmas.Add("escopeta", 5.0f);
        }
        if (!poderArmas.ContainsKey("riflefrancotirador"))
        {
            poderArmas.Add("riflefrancotirador", 10.0f);
        }
        if (!poderArmas.ContainsKey("cuchillo"))
        {
            poderArmas.Add("cuchillo", 2.0f);
        }
        
        Debug.Log(poderArmas["escopeta"]);
        if (poderArmas.TryGetValue("escopeta", out temporal))
        {
            Debug.Log(temporal);
        }
        else
        {
            Debug.Log("Esa arma no existe");

        }
    }
}

