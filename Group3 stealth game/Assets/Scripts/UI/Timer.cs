using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
	//basic timer for the UI to follow up on. Resets the level if time runs out completely
private float timeLeftUpdates = 1000;
public Text UITime;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timeLeftUpdates > (0-1)){
		timeLeftUpdates -=Time.deltaTime;
		timeCalc(timeLeftUpdates);
	}
	else{
		timeLeftUpdates = 100;
		Application.LoadLevel(Application.loadedLevel);
	}
    }
	void timeCalc(float inputTime){
		float convertedMinutes = Mathf.FloorToInt(inputTime/ 60);
		float convertedSeconds = Mathf.FloorToInt(inputTime % 60);
		UITime.text = string.Format("{0:00}:{1:00}", convertedMinutes, convertedSeconds);
	}
}
