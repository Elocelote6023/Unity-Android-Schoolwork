using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapDetection : MonoBehaviour
{
    public GameObject objetoA;
    public GameObject objetoB;

    private float lastTapTime;
    private const float doubleTapTimeThreshold = 0.3f;

    void Update()
    {
        // Detectar un toque en la pantalla o un clic del ratón
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            // Calcular el tiempo transcurrido desde el último toque
            float timeSinceLastTap = Time.time - lastTapTime;

            // Si el tiempo es menor que el umbral, considerarlo como un doble toque o doble clic
            if (timeSinceLastTap <= doubleTapTimeThreshold)
            {
                Debug.Log("Doble Tap/Clic Detectado");

                objetoB.SetActive(!objetoB.activeSelf);
            }
            else
            {
                Debug.Log("Tap/Clic Detectado");

                objetoA.SetActive(!objetoA.activeSelf);
            }

            // Actualizar el tiempo del último toque
            lastTapTime = Time.time;
        }
    }
}
