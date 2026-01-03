using System.Collections.Generic;
using UnityEngine;

public class Handler : MonoBehaviour
{
    public List<RollWheel> wheels;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Roll()
    {
        List<int> results = new List<int>();
        foreach (RollWheel wheel in wheels)
        {
            results.Add(wheel.Roll());
        }
    }
}
