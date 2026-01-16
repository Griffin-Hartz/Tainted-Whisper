using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoiseReduce : MonoBehaviour
{
    SphereCollider space, parent;
    float revertTime, parentSize, timeUsed, stepVol;
    bool small, volAdjust;
    public GameObject noiseParent, playerBody, player;
    AudioSource stepSound;
    Vector3 pos;

    // Start is called before the first frame update
    void Start()
    {
        space = GetComponent<SphereCollider>();
        parent = noiseParent.GetComponent<SphereCollider>();
        revertTime = 0;
        timeUsed = -15;
        stepSound = GetComponent<AudioSource>();
        stepVol = stepSound.volume;
        volAdjust = false;
    }

    void Update()
    {
        if(player.transform.position == pos)
        {
            print("still");

        }
        Debug.Log("Time.time " + Time.time);
        Debug.Log("revertTime " + revertTime);
        //parentSize = parent.radius;
        //space.radius = quietSize;
        if (Input.GetKeyDown(KeyCode.Q) && (Time.time - timeUsed > 15))
        {
            
            small = true;
            revertTime = Time.time;
            timeUsed = Time.time;
            gameObject.SetActive(false);
            playerBody.SetActive(false);
            player.tag = "Enemy";
            pos = player.transform.position;
            //print("powUsed");
        }
        if (Time.time - revertTime > 5 || player.transform.position != pos)
        {
            small = false;
            gameObject.SetActive(true);
            playerBody.SetActive(true);
            player.tag = "Player";
            //print("powOff");
        }
        /*if (small)
        {
            space.radius = parentSize / 2;
            if (!volAdjust)
            {
                stepSound.volume = stepSound.volume / 2;
                volAdjust = true;
            }
        }
        else
        {
            space.radius = parentSize;
            if (volAdjust)
            {
                stepSound.volume = stepSound.volume * 2;
                volAdjust = false;
            }
        }
        if (volAdjust)
        {
            stepSound.volume = stepVol / 2;
        }*/
    }
}
