using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleportation : MonoBehaviour
{
    public GameObject player,forward,backward,rotate,left,right;
    public Animator anim;

    private Ray rayForward,rayBackward,rayLeft,rayRight;
    private RaycastHit hit;
    public float rayDistance = 10f;
    private float eyes;

    private bool canForward,canBackward,canLeft,canRight;

    private float lastUsed;

    private AudioSource noiseSource;
    public AudioClip teleNoise;

    private void Start()
    {
        eyes = gameObject.transform.position.y + 1;
        lastUsed = -10;
        noiseSource = GetComponent<AudioSource>();
        noiseSource.clip = teleNoise;
    }

    // Update is called once per frame
    void Update()
    {
        rayForward = new Ray(transform.position + new Vector3(0f, eyes, 0f), transform.forward);
        rayBackward = new Ray(transform.position + new Vector3(0f, eyes, 0f), transform.TransformDirection(Vector3.back));
        rayLeft = new Ray(rotate.transform.position + new Vector3(0f, eyes, 0f), transform.TransformDirection(Vector3.left));
        rayRight = new Ray(rotate.transform.position + new Vector3(0f, eyes, 0f), transform.TransformDirection(Vector3.right));

        //may need to rework hitdistances with Vector3.distance

        //Debug.DrawRay(rayForward.origin, rayForward.direction * rayDistance, Color.red);
        if (Physics.Raycast(rayForward, out hit))
        {
            if (hit.distance < rayDistance)
            {
                canForward = false;
            }
            else
            {
                //print("canforward");
                canForward = true;
            }
        }

        //Debug.DrawRay(rayBackward.origin, rayBackward.direction * rayDistance, Color.blue);
        if (Physics.Raycast(rayBackward, out hit))
        {
            if (hit.distance < rayDistance)
            {
                canBackward = false;
            }
            else
            {
                //print("canbackward");
                canBackward = true;
            }
        }

        //Debug.DrawRay(rayLeft.origin, rayLeft.direction * rayDistance, Color.green);
        if (Physics.Raycast(rayLeft, out hit))
        {
            if (hit.distance < rayDistance)
            {
                canLeft = false;
            }
            else
            {
                //print("canleft");
                canLeft = true;
            }
        }

        //Debug.DrawRay(rayRight.origin, rayRight.direction * rayDistance, Color.yellow);
        if (Physics.Raycast(rayRight, out hit))
        {
            if (hit.distance < rayDistance)
            {
                canRight = false;
            }
            else
            {
                //print("canright");
                canRight = true;
            }
        }


        if (Input.GetKey(KeyCode.Tab) && Time.time - lastUsed > 10)
        {
            if (Input.GetKeyDown(KeyCode.W) && canForward)
            {
                player.transform.position = forward.GetComponent<Transform>().position;
                lastUsed = Time.time;
                anim.SetTrigger("Jump");
                noiseSource.Play();
            }
            if (Input.GetKeyDown(KeyCode.A) && canLeft)
            {
                player.transform.position = left.GetComponent<Transform>().position;
                lastUsed = Time.time;
                noiseSource.Play();
            }
            if (Input.GetKeyDown(KeyCode.S) && canBackward)
            {
                player.transform.position = backward.GetComponent<Transform>().position;
                lastUsed = Time.time;
                noiseSource.Play();
            }
            if (Input.GetKeyDown(KeyCode.D) && canRight)
            {
                player.transform.position = right.GetComponent<Transform>().position;
                lastUsed = Time.time;
                noiseSource.Play();
            }
        }
    }
}