using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Troll : Enemy
{
    bool hasRoared, roaring;
    public AudioClip growl;
    float timeRoared;
    Vector3 posRoared;

    //could add chain sounds and such
    public override void Start()
    {
        base.Start();
        hasRoared = false;
    }

    public override void FixedUpdate()
    {
        eyes = gameObject.transform.position.y + 1;
        print(enemyNoise.isPlaying);
        if (playerSeen && !((playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Death") || playerAnim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath"))))
        {
            if (!hasRoared)
            {
                agent.isStopped = true;
                posRoared = gameObject.transform.position;
                Roar();
                //print("roar");
            }
            else
            {
                agent.isStopped = false;
                Chase();
            }
        }
        else if (!playerSeen && playerRecentlySeen && !((playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Death") || playerAnim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath"))))
        {
            Look();
            hasRoared = false;
        }
        else
        {
            Patrol();
            hasRoared = false;
        }
    }

    private void Update()
    {
        if (patrollerAnim.GetCurrentAnimatorStateInfo(0).IsName("Shout"))
        {
            roaring = true;
            gameObject.transform.position = posRoared;
            if (!enemyNoise.isPlaying)
            {
                enemyNoise.clip = growl;
                enemyNoise.volume = 3;
                enemyNoise.Play();
            }
        }
        else
        {
            roaring = false;
        }
    }

    void Roar()
    {
        patrollerAnim.SetTrigger("Roar");
        if (roaring)
        {
            timeRoared = Time.time;
            agent.speed = 0;
            print(enemyNoise.isActiveAndEnabled);
            if (!enemyNoise.isPlaying)
            {
                enemyNoise.clip = growl;
                enemyNoise.volume = 3;
                enemyNoise.Play();
            }
        }
        else
        {
            hasRoared = true;
            enemyNoise.volume = 1;
        }
        /*if (Time.time - timeRoared > 2)//4
        {
            hasRoared = true;
            print("exit");
        }*/
    }

    public override void Chase()
    {
        //Debug.Log("run");
        patrollerAnim.SetFloat("Speed", 2);
        agent.speed = 3.5f;
        agent.destination = player.transform.position;
        transform.LookAt(player.transform);
        lastKnownPlayerPosition = player.transform.position;
        lastPosition = transform.position;
        wentToLast = false;
        ray = new Ray(lastPosition + new Vector3(0f, eyes, 0f), transform.forward);

        if (Physics.Raycast(ray.origin, ray.direction, out hit))
        {
            //Debug.Log("distance: " + hit.distance);
            if (hit.transform.gameObject == player)
            {
                playerSeen = true;
                //playerHeard = true;
                playerSaw = Time.time;
                Debug.DrawRay(ray.origin, ray.direction * 10, Color.green);
                playerRecentlySeen = true;
                patrollerAnim.SetFloat("Speed", 2f);
                if (Vector3.Distance(player.transform.position, transform.position) < rangeKill)
                {
                    //print("kill");
                    patrollerAnim.SetTrigger("Kill");
                    playerAnim.SetBool("Alive", false);
                    playerAnim.SetTrigger("FallDeath");
                    enemyNoise.clip = attackNoise;
                    if (enemyNoise.isPlaying == false)
                    {
                        enemyNoise.Play();
                    }
                }
            }
            else
            {
                playerSeen = false;
            }
        }
        else
        {
            playerSeen = false;
        }
    }
}
