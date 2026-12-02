using UnityEngine;

public class ClaseNormal
{
    int numero1;
    int numero2;

    public ClaseNormal(int p1, int p2)
    {
        numero1 = p1;
        numero2 = p2;
    }
    public ClaseNormal(float p1, float p2)
    {
        numero1 = (int)p1;
        numero2 = (int)p2;
    }
    public int SumarEnteros(int a, int b)
    {
        return a + b;

    }
    public float SumarFlotantes(float a, float b)
        {
            return a + b;

        }

    public static float MultiplicarFlotantes(float a, float b)
    {
        return a * b;
    }

}
