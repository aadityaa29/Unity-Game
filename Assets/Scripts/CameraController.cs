using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 5, -10);
    
    [Header("Camera Settings")]
    public float smoothSpeed = 0.125f;
    public float mouseSensitivity = 2f;
    public float minYAngle = -80f;
    public float maxYAngle = 80f;
    
    private float mouseX = 0f;
    private float mouseY = 0f;
    
    void Start()
    {
        // Lock cursor to center of screen
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    void LateUpdate()
    {
        if (target == null)
            return;
            
        // Mouse input for camera rotation
        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        mouseY = Mathf.Clamp(mouseY, minYAngle, maxYAngle);
        
        // Calculate desired position
        Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);
        Vector3 desiredPosition = target.position + rotation * offset;
        
        // Smooth camera movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
        
        // Look at target
        transform.LookAt(target);
        
        // Rotate player to match camera's horizontal rotation
        if (target != null)
        {
            Vector3 playerRotation = target.eulerAngles;
            playerRotation.y = mouseX;
            target.eulerAngles = playerRotation;
        }
        
        // Toggle cursor lock with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
}
