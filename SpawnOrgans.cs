using UnityEngine;

public class SpawnOrgans : MonoBehaviour
{
    public GameObject intestine;
    public GameObject liver;
    public GameObject lung;
    public GameObject heart;
    public GameObject brain;
    public Handler handler;

    void Start()
    {
        // Spawn(2, 2, 2, 2, 2);
    }

    public void Spawn(int intenstines, int livers, int lungs, int hearts, int brains)
    {
        for (int i = 0; i < intenstines; i++)
        {
            Bounds bounds = GetComponent<BoxCollider2D>().bounds;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);

            Vector2 randPos = new Vector2(randomX, randomY);

            GameObject boi = Instantiate(intestine, randPos, Quaternion.identity);
            Draggable drag = boi.GetComponent<Draggable>();
            drag.handler = handler;
            drag.bet = GetComponent<BoxCollider2D>();
            drag.beingBet = true;
            drag.man = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxCollider2D>();
            handler.betItems[0]++;
        }
        for (int i = 0; i < livers; i++)
        {
            Bounds bounds = GetComponent<BoxCollider2D>().bounds;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);

            Vector2 randPos = new Vector2(randomX, randomY);

            GameObject boi = Instantiate(liver, randPos, Quaternion.identity);
            Draggable drag = boi.GetComponent<Draggable>();
            drag.handler = handler;
            drag.bet = GetComponent<BoxCollider2D>();
            drag.man = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxCollider2D>();
            drag.beingBet = true;
            handler.betItems[1]++;
        }
        for (int i = 0; i < lungs; i++)
        {
            Bounds bounds = GetComponent<BoxCollider2D>().bounds;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);

            Vector2 randPos = new Vector2(randomX, randomY);

            GameObject boi = Instantiate(lung, randPos, Quaternion.identity);
            Draggable drag = boi.GetComponent<Draggable>();
            drag.handler = handler;
            drag.bet = GetComponent<BoxCollider2D>();
            drag.man = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxCollider2D>();
            drag.beingBet = true;
            handler.betItems[2]++;
        }
        for (int i = 0; i < hearts; i++)
        {
            Bounds bounds = GetComponent<BoxCollider2D>().bounds;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);

            Vector2 randPos = new Vector2(randomX, randomY);

            GameObject boi = Instantiate(heart, randPos, Quaternion.identity);
            Draggable drag = boi.GetComponent<Draggable>();
            drag.handler = handler;
            drag.bet = GetComponent<BoxCollider2D>();
            drag.man = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxCollider2D>();
            drag.beingBet = true;
            handler.betItems[3]++;
        }
        for (int i = 0; i < brains; i++)
        {
            Bounds bounds = GetComponent<BoxCollider2D>().bounds;

            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomY = Random.Range(bounds.min.y, bounds.max.y);

            Vector2 randPos = new Vector2(randomX, randomY);

            GameObject boi = Instantiate(brain, randPos, Quaternion.identity);
            Draggable drag = boi.GetComponent<Draggable>();
            drag.handler = handler;
            drag.bet = GetComponent<BoxCollider2D>();
            drag.man = GameObject.FindGameObjectWithTag("Player").GetComponent<BoxCollider2D>();
            drag.beingBet = true;
            handler.betItems[4]++;
        }
    }
}
