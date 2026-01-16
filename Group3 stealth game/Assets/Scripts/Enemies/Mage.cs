using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mage : Enemy
{

    public override void Chase()
    {
        agent.destination = player.transform.position;
        transform.LookAt(player.transform);
        lastKnownPlayerPosition = player.transform.position;
        lastPosition = transform.position;
        wentToLast = false;
        agent.speed = 4;
        ray = new Ray(lastPosition + new Vector3(0f, eyes, 0f), transform.forward);

        if (Physics.Raycast(ray.origin, ray.direction, out hit))
        {
            //Debug.Log("distance: " + hit.distance);
            if (hit.transform.gameObject.tag == "Player")
            {
                playerSeen = true;
                timeSaw = Time.time;
                //playerHeard = true;
                playerSaw = Time.time;
                Debug.DrawRay(ray.origin, ray.direction * 10, Color.green);
                playerRecentlySeen = true;
                patrollerAnim.SetFloat("Speed", 2f);
                if (Vector3.Distance(player.transform.position, transform.position) < rangeKill)
                {
                    Kill();
                }
                else
                {
                    enemyNoise.clip = fastSteps;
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


    public override void Look()
    {
        patrollerAnim.SetFloat("Speed", 1);
        agent.speed = 2;
        enemyNoise.clip = steps;
        if (enemyNoise.isPlaying == false)
        {
            enemyNoise.Play();
        }

        ray = new Ray(transform.position + new Vector3(0f, eyes, 0f), transform.forward);
        if (Physics.Raycast(ray.origin, ray.direction, out hit))
        {
            if (hit.transform.gameObject.tag == "Player" && Vector3.Distance(player.transform.position, transform.position) < rangeTrack)
            {
                Debug.DrawRay(ray.origin, ray.direction * 10, Color.red);
                playerSeen = true;
            }
        }

        if (playerHeard && (Time.time - playerSaw < 10))
        {
            if (transform.position == lastKnownPlayerPosition)
            {
                wentToLast = true;
                patrollerAnim.SetFloat("Speed", 1);
            }
            if (!wentToLast)
            {
                agent.destination = lastKnownPlayerPosition;
            }
            else
            {
                //vaguely search
                patrollerAnim.SetFloat("Speed", 1f);
                lastPosition = transform.position;
                guess = GuessDirection();
                agent.destination = lastKnownPlayerPosition + guess;
            }
        }
        else
        {
            playerRecentlySeen = false;
        }
    }

    public override void GotoNextPoint()
    {
        //random destination
        if (waypoints.Length == 0)
            return;
        agent.destination = waypoints[destPoint].position;
        destPoint = Random.Range(0, waypoints.Length) % waypoints.Length;
    }
}
