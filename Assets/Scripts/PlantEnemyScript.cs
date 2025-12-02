using UnityEngine;

public class PlantEnemyScript : MonoBehaviour
{
    public GameObject bulletPrefab;           
    public Transform shootPoint;
        public float shootInterval = 2f;          
    public Vector2 shootDirection = Vector2.left; 
    public float bulletSpeed = 5f;

    private Animator animator;
    private float shootTimer;    
    
    void Start()
    {
        animator = GetComponent<Animator>();
        shootTimer = shootInterval;
    }

    void Update()
    {
          shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootInterval; 
        }
    }

    
    void Shoot()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        shootDirection = spriteRenderer.flipX ? Vector2.right : Vector2.left;


        animator.SetTrigger("Attack"); 
    }

    public void FireBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);

        BulletScript bulletScript = bullet.GetComponent<BulletScript>();
        if (bulletScript != null)
        {
            bulletScript.direction = shootDirection;
            bulletScript.speed = bulletSpeed;
        }
    }


}
