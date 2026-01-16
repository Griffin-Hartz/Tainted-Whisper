using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeleportIconController: MonoBehaviour
{
	//changes the silence icon to be empty temporarily until the power comes back when the button triggering it is pressed
	public GameObject start_Icon;
	public Texture empty_Icon;
	public Texture teleportIcon;
	private RawImage img;
	private float trackTime;
	private bool isLocked;

	void Start(){
		img = (RawImage)start_Icon.GetComponent<RawImage>();
		trackTime = 0;
		isLocked = false;
	}
	void Update(){
		if((Input.GetKeyDown(KeyCode.Tab)) && (isLocked == false)){
			img.texture = (Texture)empty_Icon;
			trackTime = Time.time;
			isLocked = true;
		}
		if((isLocked == true) && ((Time.time - trackTime) > 10)){
			img.texture =(Texture)teleportIcon;
			isLocked = false;
		}
	}
}
