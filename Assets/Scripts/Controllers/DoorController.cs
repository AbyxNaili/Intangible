using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private bool canBeOpened = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    //When player gets close
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && canBeOpened)
        {
            anim.SetBool("IsOpen", true);
        }
    }

    // When the player walks away
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            anim.SetBool("IsOpen", false);
        }
    }

    public void UnlockDoor()
    {
        anim.SetBool("IsOpen", true);
        //canBeOpened = true;
        this.enabled = false;
        GetComponent<Collider>().enabled = false;
    }
}
