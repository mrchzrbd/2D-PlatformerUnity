using UnityEngine;
using TMPro;


public class TextTriggerWindow2Script : MonoBehaviour
{
    public TextMeshPro textObject; 
    void Start()
    {
        textObject.gameObject.SetActive(false); 

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            textObject.gameObject.SetActive(true); 
            Invoke("HideMessage", 4f); 
        }
    }

    void HideMessage()
    {
        textObject.gameObject.SetActive(false);
    }
}
