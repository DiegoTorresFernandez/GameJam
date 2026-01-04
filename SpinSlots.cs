using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class SpinSlots : MonoBehaviour
{
    bool dragging = false;
    public Handler handler;
    public SpriteRenderer darken;
    public GameObject betText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    IEnumerator ErrorText()
    {
        RectTransform rect = betText.GetComponent<RectTransform>();
        Vector2 originalPos = rect.anchoredPosition;

        betText.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.maroon;

        for (int i = 0; i < 200; i++)
        {
            rect.anchoredPosition = originalPos +
                new Vector2(
                    UnityEngine.Random.Range(-5f, 5f),
                    UnityEngine.Random.Range(-5f, 5f)
                );

            yield return null;
        }

        rect.anchoredPosition = originalPos;

        betText.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.black;

    }

    // Update is called once per frame
    void Update()
    {
        int totalBet = 0;
        for (int i = 0; i < handler.betItems.Count; i++)
        {
            int itemCount = handler.betItems[i];
            int itemValue = 0;
            switch (i)
            {
                case 0:
                    itemValue = 15;
                    break;
                case 1:
                    itemValue = 25;
                    break;
                case 2:
                    itemValue = 40;
                    break;
                case 3:
                    itemValue = 60;
                    break;
                case 4:
                    itemValue = 100;
                    break;
            }
            totalBet += itemCount * itemValue;
        }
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
            if (totalBet > 0)
            {
                handler.Roll();
                transform.GetChild(0).GetComponent<AudioSource>().Play();
            }
            else
            {
                StartCoroutine(ErrorText());
                transform.GetChild(1).GetComponent<AudioSource>().Play();
            }
            dragging = false;
        }
        if (!dragging)
        {
            transform.position = Vector2.Lerp(transform.position, new Vector2(7.95f, 3.55f), .05f);
        }
        if (!handler.rolling && totalBet > 0)
        {
            float newAlpha = Mathf.Lerp(1, 0, Mathf.InverseLerp(-.26f, 3.55f, transform.position.y));
            darken.color = new Color(1, 1, 1, Mathf.Lerp(darken.color.a, newAlpha, .05f));
        }
    }
}
