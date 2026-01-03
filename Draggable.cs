using UnityEngine;

public class Draggable : MonoBehaviour
{
    bool dragging = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<BoxCollider2D>().bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            if(Input.GetMouseButton(0))
                dragging = true;
        }
        if(!Input.GetMouseButton(0))
        {
            dragging = false;
        }
        if (dragging)
            transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
}
