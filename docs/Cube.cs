using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;

    // Settings for the modified cube (they can be changed in the Inspector)
    public float minScale = 1.5f;
    public float maxScale = 3.0f;
    public float colorCycleSeconds = 4.0f;   // seconds to go through every color
    public float opacity = 0.75f;            // 0 = invisible, 1 = solid

    private Vector3 rotationSpeed;           // degrees per second on each axis
    private Material material;

    void Start()
    {
        // Change 1: location - centered in front of the camera
        transform.position = new Vector3(0, 1.5f, 0);

        // Change 2: random size every time the scene is played
        transform.localScale = Vector3.one * Random.Range(minScale, maxScale);

        // Change 3: random starting angle
        transform.rotation = Random.rotation;

        // Change 4: random rotation speed on all three axes
        rotationSpeed = new Vector3(Random.Range(20.0f, 90.0f), Random.Range(20.0f, 90.0f), Random.Range(20.0f, 90.0f));

        material = Renderer.material;
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        // Changes 5 and 6: the color goes around the color wheel over time, with a fixed opacity
        float hue = (Time.time / colorCycleSeconds) % 1.0f;
        Color color = Color.HSVToRGB(hue, 0.8f, 1.0f);
        color.a = opacity;
        material.color = color;
    }
}
