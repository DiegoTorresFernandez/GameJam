using UnityEditor.Scripting;
using UnityEngine;
using UnityEngine.XR;

public class Draggable : MonoBehaviour
{
    bool dragging = false;
    public bool spawner = false;
    public int type;
    public Handler handler;
    public BoxCollider2D man;
    public BoxCollider2D bet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!spawner) dragging = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<BoxCollider2D>().bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            if (Input.GetMouseButtonDown(0))
            {
                if(bet.bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
                    handler.betItems[type]--;
                if (spawner && handler.inventory[type] > 0)
                {
                    GameObject boy = Instantiate(gameObject, transform);
                    boy.GetComponent<Draggable>().spawner = false;
                    boy.transform.parent = null;
                    boy.transform.localScale = transform.localScale;
                    handler.inventory[type]--;
                }
                dragging = true;
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if(!spawner && man.bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)))
            {
                handler.inventory[type]++;
                Destroy(gameObject);
            }
            if(bet.bounds.Contains((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)) && dragging)
            {
                handler.betItems[type]++;
            }
            dragging = false;
        }
        if (dragging && !spawner)
            transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
}
