using UnityEngine;
using TMPro;


public class FakeFlagScript : MonoBehaviour
{

    private AudioSource _audioSource;
    public TextMeshPro textObject; 
    public GameObject invisibleBarrier; 
    public TextMeshPro textObjectTitle; 

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        textObject.gameObject.SetActive(false);
        textObjectTitle.gameObject.SetActive(true);
    }

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            _audioSource.Play();

            textObjectTitle.gameObject.SetActive(false);
            textObject.gameObject.SetActive(true); 
            Invoke("HideMessage", 3f);

            invisibleBarrier.SetActive(false);
            
        }
    }
}
