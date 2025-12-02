using UnityEngine;
using TMPro;

public class TextObjectTrigger : MonoBehaviour
{
    public TextMeshPro textObject;         
    public GameObject objectToToggle; 
    public float duration = 4f;

    void Start()
    {
        if (textObject != null)
            textObject.gameObject.SetActive(false);

        if (objectToToggle != null)
            objectToToggle.SetActive(false);
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (textObject != null)
                textObject.gameObject.SetActive(true);

            if (objectToToggle != null)
                objectToToggle.SetActive(true);

            Invoke(nameof(HideAll), duration);
        }
    }

    void HideAll()
    {
        if (textObject != null)
            textObject.gameObject.SetActive(false);

        if (objectToToggle != null)
            objectToToggle.SetActive(false);
    }
}
