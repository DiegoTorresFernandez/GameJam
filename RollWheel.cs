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
    float initbal;

    private IEnumerator RollAnim(int final)
    {
        if(rollTime == 4)
        {
            handler.updateWorth();
            initbal = handler.balance;
            baltext.text = "YOUR WORTH: $" + initbal.ToString();
        }
        float startTime = Time.time;
        while (Time.time - startTime < rollTime)
        {
            transform.Rotate(new Vector3(0, 0, Time.deltaTime * 3000));        
            yield return null;
        }
        transform.GetChild(0).GetComponent<AudioSource>().Play();
        transform.rotation = Quaternion.Euler(new Vector3(0f, -90f, rots[final]));
        if(rollTime == 4)
        {
            handler.updateWorth();
            baltext.text = "YOUR WORTH: $" + handler.balance.ToString();
            if(initbal >= handler.balance)
            {
                transform.GetChild(1).GetComponent<AudioSource>().Play();
            } else
            {
                transform.GetChild(2).GetComponent<AudioSource>().Play();
            }
        }
    }

    public int Roll()
    {

        float choice = UnityEngine.Random.Range(0f, 1f);
        int final = 0;
        for (int i = 0; i < chances.Count; i++)
        {
            if(chances[i]/100f > choice)
            {
                final = i;
            }
        }
        StartCoroutine(RollAnim(final));
        return final;
    }
}
