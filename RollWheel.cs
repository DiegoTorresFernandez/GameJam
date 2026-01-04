using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class RollWheel : MonoBehaviour
{
    public List<float> rots;
    public List<float> chances;
    public float rollTime;
    public TextMeshProUGUI baltext;
    public Handler handler;
    public SpriteRenderer darken;
    float initbal;

    private IEnumerator RollAnim(int final)
    {
        float startTime = Time.time;
        while (Time.time - startTime < rollTime)
        {
            transform.Rotate(new Vector3(0, 0, Time.deltaTime * 3000));
            yield return null;
        }
        transform.GetChild(0).GetComponent<AudioSource>().Play();
        transform.rotation = Quaternion.Euler(new Vector3(0f, -90f, rots[final]));
        if (rollTime == 4)
        {
            handler.updateWorth();
            baltext.text = "YOUR WORTH: $" + handler.balance.ToString();
            if (handler.current_winnings > 0)
            {
                transform.GetChild(1).GetComponent<AudioSource>().Play();
            }
            else
            {
                transform.GetChild(2).GetComponent<AudioSource>().Play();
            }
            yield return new WaitForSeconds(0.5f);
            while (darken.color.a > .01f)
            {
                darken.color = new Color(1, 1, 1, Mathf.Lerp(darken.color.a, 0, .002f));
                yield return null;
            }
        }
    }

    public int Roll()
    {

        float choice = UnityEngine.Random.Range(0f, 1f);
        int final = 0;
        for (int i = 0; i < chances.Count; i++)
        {
            if (chances[i] / 100f > choice)
            {
                final = i;
            }
        }
        StartCoroutine(RollAnim(final));
        return final;
    }
}
