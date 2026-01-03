using System;
using System.Collections.Generic;
using UnityEngine;

public class Handler : MonoBehaviour
{
    public List<RollWheel> wheels;
    public float balance = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Roll();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown("r"))
        {
            Roll();
        }
    }

    void Roll()
    {
        balance -= 10f;
        transform.GetChild(0).GetComponent<AudioSource>().Play();
        List<int> results = new List<int>();
        foreach (RollWheel wheel in wheels)
        {
            results.Add(wheel.Roll());
        }

        if(results[0] == results[1] && results[1] == results[2])
        {
            balance += Mathf.Pow(2, results[0]+1) * 10;
        }
        if(results[0] == results[1] && results[1] != results[2])
        {
            balance += results[0] * 10;
        }
        if(results[0] != results[1] && results[1] == results[2])
        {
            balance += results[1] * 10;
        }
        if(results[0] == results[2] && results[0] != results[1])
        {
            balance += results[0] * 10;
        }
    }
}
