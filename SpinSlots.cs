using System;
using UnityEngine;
using UnityEngine.XR;

public class SpinSlots : MonoBehaviour
{
    bool dragging = false;
    public Handler handler;
    public SpriteRenderer darken;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<BoxCollider2D>().bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            if (Input.GetMouseButtonDown(0))
                dragging = true;
        }
        if (!Input.GetMouseButton(0))
        {
            dragging = false;
        }
        if (dragging)
        {
            transform.position = Vector2.Lerp(transform.position, new Vector2(7.95f, Math.Clamp(Camera.main.ScreenToWorldPoint(Input.mousePosition).y, -0.26f, 3.55f)), .05f);
        }
        if (transform.position.y < -0.2f)
        {
            handler.Roll();
            transform.GetChild(0).GetComponent<AudioSource>().Play();
            dragging = false;
        }
        if (!dragging)
        {
            transform.position = Vector2.Lerp(transform.position, new Vector2(7.95f, 3.55f), .05f);
        }
        if (!handler.rolling)
        {
            float newAlpha = Mathf.Lerp(1, 0, Mathf.InverseLerp(-.26f, 3.55f, transform.position.y));
            darken.color = new Color(1, 1, 1, Mathf.Lerp(darken.color.a, newAlpha, .05f));
        }
    }
}
