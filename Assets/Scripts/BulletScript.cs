using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed = 5f;
    public Vector2 direction = Vector2.left;    

    void Start()
    {
        Destroy(gameObject, 2f); 
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

     private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
