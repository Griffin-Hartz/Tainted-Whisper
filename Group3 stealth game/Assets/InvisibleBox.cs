using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvisibleBox : MonoBehaviour
{
    public Invisibility invis;
    BoxCollider box;
    // Start is called before the first frame update
    /*void Start()
    {
        box = GetComponent<BoxCollider>();
    }

    private void Update()
    {
        if(invis.invisible == true && invis.revertTime == Time.time)
        {
            gameObject.transform.position = invis.gameObject.transform.position;
        }
    }

    // Update is called once per frame
    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            invis.invisible = false;
        }
    }*/
}
