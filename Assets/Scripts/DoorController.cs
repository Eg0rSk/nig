using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator doorAnimator; 
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            doorAnimator.SetTrigger("OpenDoor");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            doorAnimator.SetTrigger("CloseDoor");
        }
    }
}
