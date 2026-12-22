using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EjerciciosEstructuras : MonoBehaviour
{
    public List<int> MiFuncion(int tamaño, int RangoInferior, int RangoSuperior)
    {
        List<int> MiLista = new List<int>();
        for (int i = 0; i < tamaño; i++)
        {
            MiLista.Add(Random.Range(RangoInferior, RangoSuperior + 1));
        }
        return MiLista;
    }
    int[] miarreglo = new int[4] { 5, 3, 9, 8, };
    public int[] arreglodescendente(int[] arreglo)
    {
        return arreglo.OrderByDescending(x => x).ToArray();
    }
    public HashSet<int> MiHashSet(List<int> listahash)
    {
        HashSet<int> lista = new HashSet<int>();
        foreach (int i in listahash)
        {
            if (!lista.Contains(i))
            {
                lista.Add(i);
            }
        }

       return lista;
    }
    Stack<string> pilastring = new Stack<string>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List<int> nuevalista = MiFuncion(10, 1, 20);
        foreach (int numero in nuevalista)
        {
            Debug.Log(numero);

        }
        int[] arr1 = arreglodescendente(miarreglo);
        foreach (int numero in arr1)
        {
            Debug.Log(numero);
        }
        List<int> listarepetidos = new List<int> { 1, 2, 2, 3, 3, 3 };
        HashSet<int> sinRepetidos = MiHashSet(listarepetidos);
        foreach (int numero in sinRepetidos)
        {
            Debug.Log(numero);
        }
        Stack<string> pilaejercicio = new Stack<string>();
        pilaejercicio.Push("Facundo");
        pilaejercicio.Push("Matias");
        pilaejercicio.Push("Martin");
        MiPila(pilaejercicio);
    }   
    // Update is called once per frame
    void Update()
    {
        
    }
    void MiPila(Stack<string> pilastring)
    {
        Queue<string> micolastring = new Queue<string>();
        
        while (pilastring.Count > 0)
        {
             
            string nombre = pilastring.Peek();
            Debug.Log(nombre);
            micolastring.Enqueue(nombre);
            
            pilastring.Pop();

        }
        while (micolastring.Count > 0)
        {
           
            string nombre = micolastring.Dequeue();
            Debug.Log(nombre);
        }
    }

}
