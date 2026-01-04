using Drawing;
using UnityEngine;

public class ExampleDrawBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Draw.ingame.WireCylinder(transform.position, Vector3.up, 2f, 0.5f);
    }
}
