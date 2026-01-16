using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SilenceIconController: MonoBehaviour
{
	//changes the silence icon to be empty temporarily until the power comes back when the button triggering it is pressed
	public GameObject startIcon;
	public Texture emptyIcon;
	public Texture silenceIcon;
	private RawImage img;
	private float trackTime;
	private bool isLocked;

	void Start(){
		img = (RawImage)startIcon.GetComponent<RawImage>();
		trackTime = 0;
		isLocked = false;
	}
	void Update(){
		if((Input.GetKeyDown("q")) && (isLocked == false)){
			img.texture = (Texture)emptyIcon;
			trackTime = Time.time;
			isLocked = true;
		}
		if((isLocked == true) && ((Time.time - trackTime) > 10)){
			img.texture =(Texture)silenceIcon;
			isLocked = false;
		}
	}
}
