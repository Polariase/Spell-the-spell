using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollBackground : MonoBehaviour
{
    public GameObject cam;
    public float parallaxEffect = 0.9f;
    public float width = 36f;
    public float startX;


    void Awake()
    {
        cam = Camera.main.gameObject;
        startX = transform.position.x;
    }

    void FixedUpdate()
    {
        float dist = (cam.transform.position.x * parallaxEffect);
        float temp = (cam.transform.position.x * (1 - parallaxEffect));
        transform.position = new Vector3(startX + dist, cam.transform.position.y);
        if (temp > startX + width)
        {
            startX += width;
        }
        else if (temp < startX - width)
        {
            startX -= width;
        }
    }
}
