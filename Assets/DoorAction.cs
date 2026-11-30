using System.Threading;
using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DoorAction : MonoBehaviour
{
    public float rotationSpeed = 90.0f;
    public float timeToClose = 3.0f;
    private float directionMultiplier = 1.0f;

    private quaternion startQuaternion;

    private bool isPushing;
    private float timeOut;
    
    
    public void PlayerDirection(string direction) {
        if (direction == "Front")
        {
            directionMultiplier = -1.0f;
        }

        if (direction == "Back")
        {
            directionMultiplier = 1.0f;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startQuaternion = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {

        if (isPushing)
        {
            transform.Rotate(0,rotationSpeed*directionMultiplier*Time.deltaTime,0);
        }

        if (!isPushing && timeOut<Time.time)
        {
            transform.rotation = startQuaternion;
        }


    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isPushing = true;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isPushing = false;
            //start timer
            timeOut = Time.time + timeToClose;

        }
    }
}
