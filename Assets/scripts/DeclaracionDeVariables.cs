using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{

    public float variableFloat = 1;
    public int numero = 2;
    public string palabra = "aura";
    public bool negativo_o_positivo = true;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(numero);
        Debug.Log(variableFloat);
        Debug.Log(palabra);
        Debug.Log(negativo_o_positivo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
