using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invisibility : MonoBehaviour
{
    SphereCollider space, parent;
    float revertTime, timeUsed;
    bool small, volAdjust;
    public GameObject trueNoise, playerBody, player;
    AudioSource stepSound;
    Vector3 pos;
    bool invisible;

    // Start is called before the first frame update
    void Start()
    {
        revertTime = 0;
        timeUsed = -15;
        stepSound = GetComponent<AudioSource>();
        volAdjust = false;
        invisible = false;
    }

    void Update()
    {
        if (player.transform.position == pos)
        {
            print("still");

        }
        if (Input.GetKeyDown(KeyCode.Q) && (Time.time - timeUsed > 15))
        {
            trueNoise.SetActive(false);
            playerBody.SetActive(false);
            player.tag = "Enemy";
            pos = playerBody.transform.position;
            invisible = true;
        }
        if (invisible)
        {
            //if used and stand still, will last forever. Otherwise, ten seconds
            if (Time.time - revertTime > 5)
            {
                if (playerBody.transform.position != pos)
                {
                    trueNoise.SetActive(true);
                    playerBody.SetActive(true);
                    player.tag = "Player";
                }
                else
                {
                    pos = playerBody.transform.position;
                }
            }
        }
    }
}







/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invisibility : MonoBehaviour
{
    public float revertTime, timeUsed;
    public GameObject trueNoise, playerBody, player, invisibleBox;
    AudioSource stepSound;
    public Vector3 pos;
    public bool invisible;
    //BoxCollider invisibleCollider;

    // Start is called before the first frame update
    void Start()
    {
        revertTime = 0;
        timeUsed = -15;
        stepSound = GetComponent<AudioSource>();
        invisible = false;
        //invisibleCollider = invisibleBox.GetComponent<BoxCollider>();
    }

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Q) && (Time.time - timeUsed > 15))
        if (Input.GetKeyDown(KeyCode.Q))
        {
            revertTime = Time.time;
            timeUsed = Time.time;
            trueNoise.SetActive(false);
            playerBody.SetActive(false);
            player.tag = "Enemy";
            //could make a box trigger to make this more forgiving
            pos = player.gameObject.transform.position;

            //invisible = true;
            //invisibleBox.transform.position = gameObject.transform.position;
        }
        if (invisible)
        {
            //corrects issue of player falling through the map for some reason
            //player.gameObject.transform.position = new Vector3(player.gameObject.transform.position.x, 0f, player.gameObject.transform.position.z);
            //if used and stand still, will last forever. Otherwise, ten seconds
            player.gameObject.transform.position = pos;
            if (Time.time - revertTime > 10)
            {
                if (playerBody.transform.position != pos)
                {
                    trueNoise.SetActive(true);
                    playerBody.SetActive(true);
                    player.tag = "Player";
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))
        {
            invisible = false;
        }
    }
}
*/