using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator patrollerAnim, playerAnim;
    public Transform[] waypoints;
    public int destPoint = 0;
    public float rangeKill, rangeTrack, playerSaw, eyes;
    public GameObject player, playerNoise;

    public Ray ray;
    public bool playerSeen, playerRecentlySeen, playerHeard, wentToLast, canSee, weaponDrawn;
    public float timeSaw;

    public Vector3 lastPosition, guess, lastKnownPlayerPosition;
    public RaycastHit hit;

    public AudioSource enemyNoise;
    public AudioClip steps, fastSteps, attackNoise, deathNoise, drawWeapon;

    float playerDist;

    public virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        patrollerAnim = GetComponent<Animator>();
        playerSeen = false;
        playerHeard = false;
        weaponDrawn = false;
        eyes = gameObject.transform.position.y + 1;
        enemyNoise = GetComponent<AudioSource>();
        GotoNextPoint();
    }

    public virtual void FixedUpdate()
    {
        eyes = gameObject.transform.position.y + 1;
        if (playerSeen && !((playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Death") || playerAnim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath"))))
        {
            Chase();
            //print("chase");
        }
        else if (!playerSeen && playerRecentlySeen && !((playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Death") || playerAnim.GetCurrentAnimatorStateInfo(0).IsName("FallDeath"))))
        {
            Look();
            //print("look");
        }
        else
        {
            Patrol();
            //print("patrol");
        }
    }


    public virtual void Chase()
    {
        if (!weaponDrawn)
        {
            enemyNoise.clip = drawWeapon;
            if (enemyNoise.isPlaying == false)
            {
                enemyNoise.Play();
                weaponDrawn = true;
            }
        }
        agent.destination = player.transform.position;
        transform.LookAt(player.transform);
        lastKnownPlayerPosition = player.transform.position;
        lastPosition = transform.position;
        wentToLast = false;
        ray = new Ray(lastPosition + new Vector3(0f, eyes, 0f), transform.forward);

        if (Physics.Raycast(ray.origin, ray.direction, out hit))
        {
            if (hit.transform.gameObject.tag == "Player")
            {
                playerSeen = true;
                timeSaw = Time.time;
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

    public void Kill()
    {
        patrollerAnim.SetTrigger("Kill");
        playerAnim.SetBool("Alive", false);
        playerAnim.SetTrigger("RegDeath");

        enemyNoise.clip = attackNoise;
        if (enemyNoise.isPlaying == false)
        {
            enemyNoise.Play();
        }
    }

    public virtual void Look()
    {
        weaponDrawn = false;
        patrollerAnim.SetFloat("Speed", 1);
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

        if (playerHeard || (Time.time - playerSaw > 10))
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

    public void Patrol()
    {
        wentToLast = false;
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GotoNextPoint();
        }
        patrollerAnim.SetFloat("Speed", 1f);
        enemyNoise.clip = steps;
        if (enemyNoise.isPlaying == false)
        {
            enemyNoise.Play();
        }
    }

    public Vector3 GuessDirection()
    {
        float x = player.transform.position.x - transform.position.x - Random.Range(-0.5f, 0.5f);
        float y = player.transform.position.y - transform.position.y - Random.Range(-0.5f, 0.5f);
        float z = player.transform.position.z - transform.position.z - Random.Range(-0.5f, 0.5f);
        Vector3 final = new Vector3(x, y, z);
        return final;
    }

    public virtual void GotoNextPoint()
    {
        if (waypoints.Length == 0)
            return;
        agent.destination = waypoints[destPoint].position;
        destPoint = (destPoint + 1) % waypoints.Length;
    }

    public void OnTriggerEnter(Collider other)
    {
        //make sure to have the player's noise component tagged as player as well
        if (other.gameObject.tag == "Noise")
        {
            Chase();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Noise")
        {
            playerRecentlySeen = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Noise")
        {
            playerHeard = false;
        }
    }
}
