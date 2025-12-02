using UnityEngine;

public class FlipControlCheckpoint : MonoBehaviour
{
    
    private bool canFlip = true;
    public float cooldown = 2f; 

     void OnTriggerEnter2D(Collider2D other)
    {
        if (canFlip && other.CompareTag("Player"))
        {
            TrippyCharacterMovment.ToggleControls(); 
            canFlip = false;
            Invoke("ResetFlip", cooldown);
        }
    }

    void ResetFlip()
    {
        canFlip = true;
    }
}
