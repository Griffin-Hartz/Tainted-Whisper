using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible_Pickup : MonoBehaviour
{
	// to be attached to the player character - keeps track of the collectibles they've kept throughout the game. Objects only need to be tagged as 'Collectible' to be picked up and accounted for
    public static int collectibles_held;
    // Start is called before the first frame update
    void Start()
    {
        collectibles_held = 0;
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Collectible")
        {
            collectibles_held++;
            other.gameObject.SetActive(false);
        }
    }
}
