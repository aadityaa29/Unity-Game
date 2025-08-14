using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTime = 1f;
    
    [Header("Platform Settings")]
    public bool cycleWaypoints = true;
    public bool moveOnStart = true;
    
    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool movingForward = true;
    
    void Start()
    {
        // Create default waypoints if none are assigned
        if (waypoints == null || waypoints.Length == 0)
        {
            CreateDefaultWaypoints();
        }
        
        // Start at the first waypoint
        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }
    }
    
    void Update()
    {
        if (!moveOnStart || waypoints.Length < 2)
            return;
            
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                NextWaypoint();
            }
        }
        else
        {
            MovePlatform();
        }
    }
    
    void MovePlatform()
    {
        Vector3 targetPosition = waypoints[currentWaypointIndex].position;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        
        // Check if we've reached the waypoint
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            if (waitTime > 0)
            {
                isWaiting = true;
                waitTimer = waitTime;
            }
            else
            {
                NextWaypoint();
            }
        }
    }
    
    void NextWaypoint()
    {
        if (cycleWaypoints)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
        else
        {
            if (movingForward)
            {
                currentWaypointIndex++;
                if (currentWaypointIndex >= waypoints.Length)
                {
                    currentWaypointIndex = waypoints.Length - 2;
                    movingForward = false;
                }
            }
            else
            {
                currentWaypointIndex--;
                if (currentWaypointIndex < 0)
                {
                    currentWaypointIndex = 1;
                    movingForward = true;
                }
            }
        }
    }
    
    void CreateDefaultWaypoints()
    {
        // Create two waypoints: current position and 5 units to the right
        GameObject waypoint1 = new GameObject("Waypoint1");
        GameObject waypoint2 = new GameObject("Waypoint2");
        
        waypoint1.transform.SetParent(transform);
        waypoint2.transform.SetParent(transform);
        
        waypoint1.transform.position = transform.position;
        waypoint2.transform.position = transform.position + Vector3.right * 5f;
        
        waypoints = new Transform[] { waypoint1.transform, waypoint2.transform };
    }
    
    // Make player follow the platform
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
    
    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;
            
        // Draw lines between waypoints
        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] != null)
            {
                Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
                
                if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                }
                else if (cycleWaypoints && waypoints[0] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[0].position);
                }
            }
        }
    }
}
