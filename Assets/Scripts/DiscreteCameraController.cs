using UnityEngine;

public class DiscreteCameraController : MonoBehaviour
{

    [Header("Player Reference")]
    [Tooltip("Drag the Player GameObject or its transform here.")]
    public Transform player;

    [Header("Room Size (in world units)")]
    [Tooltip("Width and height of each 'room' that the camera covers.")]
    public float roomWidth = 26f;
    public float roomHeight = 16f;

    private Camera cam;
    private Vector3 camPos;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        camPos = transform.position;
    }

     private void LateUpdate()
    {
        if (player == null) return;  

        float leftEdge   = camPos.x - (roomWidth  / 2f);
        float rightEdge  = camPos.x + (roomWidth  / 2f);
        float bottomEdge = camPos.y - (roomHeight / 2f);
        float topEdge    = camPos.y + (roomHeight / 2f);

        if (player.position.x > rightEdge)
        {
            camPos.x += roomWidth;
            transform.position = camPos;
        }
        else if (player.position.x < leftEdge)
        {
            camPos.x -= roomWidth;
            transform.position = camPos;
        }

        if (player.position.y > topEdge)
        {
            camPos.y += roomHeight;
            transform.position = camPos;
        }
        else if (player.position.y < bottomEdge)
        {
            camPos.y -= roomHeight;
            transform.position = camPos;
        }
    }
}
