using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Script Counter del curso (Counter.unitypackage), usado en la canasta del prototipo "Atrapa la fruta".
// Cambios respecto al original: solo cuenta los objetos con la etiqueta "Fruta" mientras dura la partida, el texto está en español
// y el total se puede leer desde ControlJuego (propiedad Total).
public class Counter : MonoBehaviour
{
    public Text CounterText;

    private int Count = 0;

    public int Total => Count;

    private void Start()
    {
        Count = 0;
        CounterText.text = "Frutas atrapadas: " + Count;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Fruta") || !ControlJuego.EnJuego) return;

        Count += 1;
        CounterText.text = "Frutas atrapadas: " + Count;
    }
}
