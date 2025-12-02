using UnityEngine;

public class SawBlink : MonoBehaviour
{
    private Animator animator;
    private float timer = 0f;
    public float blinkInterval = 0.8f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= blinkInterval)
        {
            animator.SetTrigger("Blink");
            timer = 0f;
        }
    }
}
