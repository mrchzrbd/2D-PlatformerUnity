using UnityEngine;

public class CharacterSoundManager : MonoBehaviour
{

    [SerializeField] AudioClip jumpSound, hitSound, collectSound;
    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();

    }

    public void PlayJump()
    {
        _audioSource.PlayOneShot(jumpSound);
    }

    public void PlayHit()
    {
        _audioSource.PlayOneShot(hitSound, 0.3f);
    }
}
