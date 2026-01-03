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
    }
}
