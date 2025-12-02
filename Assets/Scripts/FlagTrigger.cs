using UnityEngine;

public class FlagTrigger : MonoBehaviour
{
    private Animator _animator;
    private AudioSource _audioSource;


    void Start()
    {
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            _animator.SetTrigger("waveFlag");
             _audioSource.Play();
        }
    }
}
