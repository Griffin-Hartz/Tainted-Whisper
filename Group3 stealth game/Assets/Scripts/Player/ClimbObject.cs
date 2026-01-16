using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClimbObject : MonoBehaviour
{
    public Animator anim;
    public GameObject player,bottom,top, noise;
    bool aboveBottom, climbing;
    AudioSource footNoise;

    private void Start()
    {
        climbing = false;
        footNoise = noise.GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            anim.SetBool("Climb", true);
        }
    }
    private void FixedUpdate()
    {
        //0.6 looks more precise but does not fully climb
        //need to fix sound

        if (climbing)
        {
            noise.SetActive(false);
        }
        else
        {
            noise.SetActive(true);
        }


        //jump off
        if (Input.GetKeyDown(KeyCode.Space) && climbing)
        {
            anim.SetBool("ClimbDown", true);
            anim.SetBool("Climb", false);
            //need to fix landing
        }

        //climbing
        if(player.transform.position.y > bottom.transform.position.y)
        {
            aboveBottom = true;
            climbing = true;
        }
        //reach the top
        if (anim.GetBool("Climb") && player.transform.position.y > top.transform.position.y)
        {
            anim.SetBool("ClimbDown", false);
            anim.SetBool("Climb", false);
            climbing = false;
        }
        //finish climbing down
        else if (aboveBottom && anim.GetBool("Climb") && player.transform.position.y < bottom.transform.position.y)
        {
            anim.SetBool("ClimbDown", true);
            anim.SetBool("Climb", false);
            aboveBottom = false;
            climbing = false;
        }
    }
}
