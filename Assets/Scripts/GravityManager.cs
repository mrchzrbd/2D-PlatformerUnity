using UnityEngine;

public class GravityManager : MonoBehaviour
{
      public static GravityManager instance;

    public bool gravityFlipped = false;
    private PlatformEffector2D[] effectors;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

    effectors = Object.FindObjectsByType<PlatformEffector2D>(FindObjectsSortMode.None);
    }

    public void FlipGravity(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        rb.gravityScale *= -1;

        Vector3 scale = player.transform.localScale;
        scale.y *= -1;
        player.transform.localScale = scale;

        gravityFlipped = !gravityFlipped;
        float offset = gravityFlipped ? 180f : 0f;

        foreach (var effector in effectors)
        {
            effector.rotationalOffset = offset;
        }
    }

    public void ResetGravity(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        rb.gravityScale = Mathf.Abs(rb.gravityScale);

        Vector3 scale = player.transform.localScale;
        scale.y = Mathf.Abs(scale.y);
        player.transform.localScale = scale;

        gravityFlipped = false;
        foreach (var effector in effectors)
        {
            effector.rotationalOffset = 0f;
        }
    }
}
