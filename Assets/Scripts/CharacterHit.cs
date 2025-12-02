using UnityEngine;
using UnityEngine.SceneManagement;


public class CharacterHit : MonoBehaviour
{

    public Vector3 firstSpawn;
    private Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
        firstSpawn = transform.position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
            GetComponent<CharacterSoundManager>().PlayHit();
        }
    }

    public void Die()
    {
        GameManager.instance.StopGame();

        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        _animator.SetTrigger("die");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RespawnPlayer()
    {
        transform.position = firstSpawn;
        _animator.SetInteger("state", 0);
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        GetComponent<SpriteRenderer>().enabled = true;

         _animator.ResetTrigger("die");  
        _animator.SetInteger("state", 0);  
        _animator.Play("CharacterIdle");

        GravityManager.instance.ResetGravity(gameObject);

        FinalBossTrigger boss = FindFirstObjectByType <FinalBossTrigger>();
        if (boss != null)
        {
            boss.ResetRoom();
        }
        GameManager.instance.StartGame();
    }

    void Update()
    {

    }
}
