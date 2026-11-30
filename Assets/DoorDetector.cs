using UnityEngine;

public class DoorDetector : MonoBehaviour
{
    public DoorAction associatedDoor;
    public string location;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            associatedDoor.PlayerDirection(location);
        }
    }


}
