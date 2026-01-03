using System;
using UnityEngine;
using UnityEngine.XR;

public class SpinSlots : MonoBehaviour
{
    bool dragging = false;
    public Handler handler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<BoxCollider2D>().bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            if(Input.GetMouseButtonDown(0))
                dragging = true;
        }
        if(!Input.GetMouseButton(0))
        {
            dragging = false;
        }
        if (dragging)
            transform.position = Vector2.Lerp(transform.position, new Vector2(7.95f, Math.Clamp(Camera.main.ScreenToWorldPoint(Input.mousePosition).y, -1.75f, 2.08f)), .05f);
        if(transform.position.y < -1.06f)
        {
            handler.Roll();
            dragging = false;
        }
        if(!dragging)
        {
            transform.position = Vector2.Lerp(transform.position, new Vector2(7.95f, 2.08f), .05f);
        }
    }
}
