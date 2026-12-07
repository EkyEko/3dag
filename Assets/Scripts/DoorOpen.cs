using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorOpen : MonoBehaviour
{
    private Animator anim;
    private bool hasPlayed = false; // Guard variable


    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Replace 'ScoreManager.myStaticInt' with your actual class and variable name
        if (!hasPlayed && PickupCollect.pickupAmount == 4)
        {
            hasPlayed = true;
            anim.SetTrigger("PlayOnce");

            // Alternative if you don't want to set up Animator transitions:
            // anim.Play("YourAnimationClipName");
        }
    }
}
