using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre = "Thiago";
    public int edad = 16;
    public float estatura = 1.89f;
    public bool esDonante = true;

    void Start()
    {
        Debug.Log("Mi nombre es " + nombre + ", tengo " + edad + 
        ", mido " + estatura + " metros y es " + esDonante + 
        " que soy donante de órganos.");
    }

    void Update()
    {
        
    }
}