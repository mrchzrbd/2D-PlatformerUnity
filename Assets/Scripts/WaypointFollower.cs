using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    public Transform[] targets;

    public int currentTarget = 0;    
    
    void Update()
    {
        Vector3 distance = targets[currentTarget].position - transform.position;
        if (distance.magnitude < 0.1f)
        {
            currentTarget++;
            if (currentTarget >= targets.Length)
            {
                currentTarget = 0;
            }
        }
        distance.Normalize();
        transform.position += distance * 5 * Time.deltaTime;

    }
}
