using Unity.VectorGraphics;
using UnityEngine;

public class Draggable : MonoBehaviour
{
    public bool dragging = false;
    public bool spawner = false;
    public int type;
    public Handler handler;
    public BoxCollider2D man;
    public BoxCollider2D bet;
    public bool beingBet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        if (handler.killAllBets && beingBet)
        {
            handler.betItems[type]--;
            Destroy(gameObject);
        }
        Vector2 mousePos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (GetComponent<BoxCollider2D>().bounds.Contains(mousePos))
        {
            if (Input.GetMouseButtonDown(0) && !handler.rolling)
            {
                if (bet.bounds.Contains(mousePos))
                    handler.betItems[type]--;
                if (spawner && handler.inventory[type] > 0)
                {
                    GameObject boy = Instantiate(gameObject, transform.position, Quaternion.identity);
                    boy.GetComponent<Draggable>().dragging = true;
                    boy.GetComponent<Draggable>().spawner = false;
                    boy.transform.localScale = transform.localScale;
                    handler.inventory[type]--;
                    handler.transform.GetChild(1).GetComponent<AudioSource>().Play();
                }
                if (!spawner)
                {
                    dragging = true;
                    handler.transform.GetChild(1).GetComponent<AudioSource>().Play();
                }
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (dragging)
            {
                dragging = false;
                if (!spawner && man.bounds.Contains(mousePos))
                {
                    handler.inventory[type]++;
                    Destroy(gameObject);
                }
                if (bet.bounds.Contains(mousePos))
                {
                    beingBet = true;
                    handler.betItems[type]++;
                }
                if (!spawner)
                {
                    handler.transform.GetChild(2).GetComponent<AudioSource>().Play();
                }
            }
        }
        if (dragging && !spawner)
            transform.position = mousePos;
    }
}
