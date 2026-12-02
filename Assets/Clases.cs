using JetBrains.Annotations;
using UnityEngine;

public class Clases : MonoBehaviour
{
    public float campo1;
    private bool campo2;
    protected float campo3 = 5;
    public float campo4 = 4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        campo1 = SumaFlotantes(campo3, campo4);
        VuelveCeroAlNumero(out campo1);
        ClaseNormal miClase = new ClaseNormal(campo3, campo4);
        campo1 = miClase.SumarFlotantes(campo3, campo4);
        Debug.Log(campo1);
        campo1 = ClaseNormal.MultiplicarFlotantes(campo3, campo4);
        Debug.Log(campo1);



    }

    // Update is called once per frame
    void Update()
    {

    }
    public float SumaFlotantes(float a, float b)
    {
        return a + b;

    }

    public void VuelveCeroAlNumero(out float numero)
    {
        numero = 0;
    }

    public int propiedad1 { get; set; }
    public bool propoiedad2 { get; set; }
    public float propoiedadsololectura { get; }
}
