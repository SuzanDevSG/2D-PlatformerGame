using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickyPlatform1 : MonoBehaviour
{
    [SerializeField] private Transform player;

    private void OnTriggerEnter2D(Collider2D collider){
        

        if(collider.name == "Player"){
            collider.transform.SetParent(transform);
        }

    }

    private void OnTriggerExit2D(Collider2D collider){
        if(collider.name == "Player"){
            collider.transform.SetParent(null);
        }

    }
}
