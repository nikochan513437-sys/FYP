using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiggerDetect : MonoBehaviour
{
    public bool playerDetact;

    private void Start()
    {
        playerDetact = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            playerDetact = true;
            Debug.Log("is Tigger");
        }
    }
}
