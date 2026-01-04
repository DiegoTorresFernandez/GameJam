using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Handler : MonoBehaviour
{
    public List<int> inventory;
    public List<RollWheel> wheels;
    public float balance = 260;
    bool rolling = false;
    float rolltime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(rolltime <= 0f) rolling = false;
        if(rolling) rolltime-=Time.deltaTime;
    }

    public void Roll()
    {
        if(rolling) return;
        rolling = true;
        rolltime = 4.5f;
        balance -= 10f;
        transform.GetChild(0).GetComponent<AudioSource>().Play();
        List<int> results = new List<int>();
        foreach (RollWheel wheel in wheels)
        {
            results.Add(wheel.Roll());
        }

        if(results[0] == results[1] && results[1] == results[2])
        {
            balance += Mathf.Pow(2, results[0]+2) * 10;
        }
        if(results[0] == results[1] && results[1] != results[2])
        {
            balance += (results[0]+0) * 10;
        }
        if(results[0] != results[1] && results[1] == results[2])
        {
            balance += (results[1]+0) * 10;
        }
        if(results[0] == results[2] && results[0] != results[1])
        {
            balance += (results[0]+0) * 10;
        }
    }
}
