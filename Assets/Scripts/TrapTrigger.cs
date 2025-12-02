using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
     [Header("Trap Settings")]
    public GameObject trapObject; 
    public float trapDuration = 3f;  
    private bool trapTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (trapTriggered) return;

        if (other.CompareTag("Player"))
        {
            trapTriggered = true;

            trapObject.SetActive(true);
            
            Invoke(nameof(DeactivateTraps), trapDuration);
        }
    }


    void DeactivateTraps()
    {
        trapObject.SetActive(true);

        trapTriggered = false;
    }
}
