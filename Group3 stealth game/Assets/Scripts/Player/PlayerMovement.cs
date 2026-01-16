using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public GameObject startPoint, noise, body;
    public Animator anim;
    SphereCollider noiseCol;
    CapsuleCollider bodyCol;
    float noiseScale;
    float bigScale;
    Vector2 rotation = new Vector2(0, 0);
    public float lookSpeed = 10f;
    bool isDead;
    public bool climbing;
    float died, bodyRad;
    AudioSource footSteps, playerVoice;
    public AudioClip steps, fastSteps, deathNoise, jumpNoise;
    public AudioClip[] whispers;
    public float horizontalSpeed = 2.0F;
    int whispClip;

    public void Start()
    {
        anim = GetComponent<Animator>();
        noiseCol = noise.GetComponent<SphereCollider>();
        bodyCol = GetComponent<CapsuleCollider>();
        bodyRad = bodyCol.radius;
        noiseScale = noiseCol.radius;
        anim.SetBool("RegDeath", false);
        anim.SetBool("FallDeath", false);
        footSteps = noise.GetComponent<AudioSource>();
        playerVoice = GetComponent<AudioSource>();
        footSteps.volume = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        //for invisiblilty power
        if(body.activeSelf == false)
        {
            bodyCol.radius = 0;
        }
        else
        {
            bodyCol.radius = bodyRad;
        }

        if(anim.GetCurrentAnimatorStateInfo(0).IsName("Idle") || anim.GetCurrentAnimatorStateInfo(0).IsName("Walk"))
        {
            whispClip = Random.Range(0, 3);
            playerVoice.clip = whispers[whispClip];
        }

        if ((anim.GetCurrentAnimatorStateInfo(0).IsName("Death") || anim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath")) && !isDead)
        {
            isDead = true;
            died = Time.time;
            playerVoice.clip = deathNoise;
            if(playerVoice.isPlaying == false)
            {
                playerVoice.Play();
            }
        }
        if(isDead && Time.time - died > 10)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        //add check for is falling
        if (Input.GetMouseButton(0) && !((anim.GetCurrentAnimatorStateInfo(0).IsName("Death") || anim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath"))))
        {
            rotation.y += Input.GetAxis("Mouse X") * lookSpeed;
            transform.eulerAngles = rotation;
        }
        //running
        if (Input.GetKey(KeyCode.LeftShift))
        {
            anim.SetFloat("Speed", Input.GetAxis("Vertical") * 2);
            
            //jumping
            if (Input.GetKeyDown(KeyCode.Space))
            {
                footSteps.clip = jumpNoise;
                if(footSteps.isPlaying == false)
                {
                    footSteps.Play();
                }
                //could add landing noise
                anim.SetTrigger("Jump");
            }
            else
            {
                anim.SetBool("Jump", false);
                footSteps.clip = fastSteps;
                footSteps.volume = 1;
                if(Input.GetAxis("Vertical") > 0)
                {
                    bigScale = noiseScale * 2;
                    noiseCol.radius = bigScale;
                    if (footSteps.isPlaying == false && !anim.GetCurrentAnimatorStateInfo(0).IsName("Jump"))
                    {
                        footSteps.Play();
                    }
                }
            }
        }
        //walking
        else if(Input.GetAxis("Vertical") != 0)
        {
            anim.SetFloat("Speed", Input.GetAxis("Vertical"));
            noiseCol.radius = noiseScale;
            footSteps.volume = 0.5f;
            footSteps.clip = steps;
            if(footSteps.isPlaying == false && noise != null)
            {
                footSteps.Play();
            }
        }
        else
        {
            anim.SetFloat("Speed", 0);
            footSteps.Stop();
            noiseCol.radius = noiseScale / 2;
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            noiseCol.radius = noiseScale / 2;
        }

    }
}
