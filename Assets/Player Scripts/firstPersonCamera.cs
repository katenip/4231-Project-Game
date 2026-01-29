using UnityEngine;
using UnityEngine.InputSystem;

public class firstPersonCamera : MonoBehaviour
{
    [Header("Sensitivity")]
    public float mouseSensitivity = 200f;

    [Header("Vertical Clamp")]
    [SerializeField] private float minY = -80f;
    [SerializeField] private float maxY = 80f;

     private float xRotation = 0f;
    private Vector2 lookInput;

    [SerializeField] private Transform playerBody; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}
