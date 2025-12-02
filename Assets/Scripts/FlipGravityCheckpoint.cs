using UnityEngine;

public class FlipGravityCheckpoint : MonoBehaviour
{
   private bool canFlip = true;
    public float cooldown = 2f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (canFlip && other.CompareTag("Player"))
        {
            GravityManager.instance.FlipGravity(other.gameObject);

            canFlip = false;
            Invoke(nameof(ResetFlip), cooldown);
        }
    }

    void ResetFlip()
    {
        canFlip = true;
    }
}
