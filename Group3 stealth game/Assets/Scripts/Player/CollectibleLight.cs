using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleLight : MonoBehaviour
{
    public GameObject[] lights;
    public bool on;
    float switched;

    void Start()
    {
        on = false;
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            LightsOn();
            switched = Time.time;
        }
        if (Time.time - switched > 10)
        {
            LightsOff();
        }
    }

    void LightsOn()
    {
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].SetActive(true);
        }
    }

    void LightsOff()
    {
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].SetActive(false);
        }
    }
}
