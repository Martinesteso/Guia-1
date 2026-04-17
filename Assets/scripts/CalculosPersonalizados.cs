using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float num11;
    public float num22;
    public float resultado1;
    public float resultado2;
    public float resultado3;
    public float resultado4;
    
    // Start is called before the first frame update
    void Start()
    {
        resultado1 = num11 + num22;
        resultado2 = num11 - num22;
        resultado3 = num11*num22;
        resultado4 = num11/num22;
        Debug.Log("El resultado de la suma entre " + num11 + "y" + num22 + "es" + resultado1);
        Debug.Log("El resultado de la resta entre " + num11 + "y" + num22 + "es" + resultado2);
         Debug.Log("El resultado de la multiplicacion entre " + num11 + "y" + num22 + "es" + resultado3);
          Debug.Log("El resultado de la divicion entre " + num11 + "y" + num22 + "es" + resultado4);
    }

  
        
    

}
