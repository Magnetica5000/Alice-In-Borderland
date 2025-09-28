using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Mișcare")] public float moveSpeed = 5f;

    [Header("Mouse Look")] public float lookSpeed = 2f;
    private float xRotation = 0f;
    public Transform playerCamera;

    void Start()
    {
        // Blochează cursorul pentru FPS
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 forward = transform.forward;
        forward.y = 0f; // ignora componenta verticală
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = right * moveX + forward * moveZ;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}
   