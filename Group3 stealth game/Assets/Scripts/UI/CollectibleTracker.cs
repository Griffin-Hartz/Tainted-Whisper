using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollectibleTracker : MonoBehaviour
{
	//this simply displays the collectibles you've accumulated throughout the game
	public Text collectibleDisplay;
	private static int collectibleCount;
	void Start(){
		
	}
	
    // Update is called once per frame
    void Update()
    {
        collectibleCount = Collectible_Pickup.collectibles_held;
	collectibleDisplay.text = collectibleCount.ToString();
    }
}
