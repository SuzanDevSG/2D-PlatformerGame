using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class MoveObject : MonoBehaviour
{
    [SerializeField] private Transform[] Points;
    private int currentPoint = 0;
    private float platformSpeed = 3f;


    void FixedUpdate()
    {
        Movement();

    }

    private void Movement(){
        // check if the points are assigned

        if(Points.Length == 0)
        Debug.Log("Please assign move points");

        // move platform to the next currentPoints.
        
        transform.position = Vector2.MoveTowards(transform.position, Points[currentPoint].position, platformSpeed * Time.deltaTime);

        // check the distance between the platform and 

        if(Vector2.Distance(transform.position,Points[currentPoint].position) < .1f){
            currentPoint = (currentPoint + 1 ) % Points.Length;
            
            
        }
    }


}
