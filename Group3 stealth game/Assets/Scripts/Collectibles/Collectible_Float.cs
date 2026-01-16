using UnityEngine;
using System;
using System.Collections;

public class Collectible_Float : MonoBehaviour
{
	//basic animation that makes an object bob up and down. it looks pretty.
    float originalY;

    public float floatStrength = 1; 
                                    

    void Start()
    {
        this.originalY = this.transform.position.y;
    }

    void Update()
    {
        transform.position = new Vector3(transform.position.x,
            originalY + ((float)Math.Sin(Time.time) * floatStrength),
            transform.position.z);
    }
}
