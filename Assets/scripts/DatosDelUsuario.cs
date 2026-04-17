using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
public int numero = 10;
string palabra = "messi";
float numeroconcoma = 3.2f;
bool verdaderoofalso = true;

void Start()
{
    Debug.Log("Numero: " + numero);
    Debug.Log("Palabra: " + palabra);
    Debug.Log("Numero con coma: " + numeroconcoma);
    Debug.Log("Verdadero o falso: " + verdaderoofalso);
}